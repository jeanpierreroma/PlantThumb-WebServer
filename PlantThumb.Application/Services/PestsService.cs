using FluentValidation;
using Microsoft.EntityFrameworkCore;
using PlantThumb.Application.Abstractions;
using PlantThumb.Application.Common.Exceptions;
using PlantThumb.Application.Common.Models;
using PlantThumb.Application.DTOs.Pests;
using PlantThumb.Application.Interfaces;
using PlantThumb.Application.Queries;
using PlantThumb.Domain.Entities;

namespace PlantThumb.Application.Services;

public class PestsService(
    IAppDbContext dbContext,
    IValidator<CreatePestDto> createValidator,
    IValidator<UpdatePestDto> updateValidator) : IPestsService
{
    public async Task<PagedResult<PestSummaryDto>> GetPestsAsync(PestListQuery query, CancellationToken cancellationToken = default)
    {
        var pestsQuery = dbContext.Pests
            .AsNoTracking()
            .Include(x => x.Vegetable)
            .AsQueryable();

        if (query.VegetableId.HasValue && query.VegetableId.Value != Guid.Empty)
        {
            pestsQuery = pestsQuery.Where(x => x.VegetableId == query.VegetableId.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.Filter))
        {
            var filter = query.Filter.Trim().ToLower();
            pestsQuery = pestsQuery.Where(x =>
                x.Name.ToLower().Contains(filter) ||
                x.Description.ToLower().Contains(filter) ||
                x.Symptoms.ToLower().Contains(filter) ||
                x.Vegetable.Name.ToLower().Contains(filter));
        }

        pestsQuery = ApplySorting(pestsQuery, query.Sort);

        var totalCount = await pestsQuery.CountAsync(cancellationToken);
        var items = await pestsQuery
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(x => new PestSummaryDto
            {
                Id = x.Id,
                VegetableId = x.VegetableId,
                VegetableName = x.Vegetable.Name,
                Name = x.Name,
                Description = x.Description,
                Photo = x.Photo,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt
            })
            .ToListAsync(cancellationToken);

        return PagedResult<PestSummaryDto>.Create(items, query.Page, query.PageSize, totalCount);
    }

    public async Task<PestDetailsDto> GetPestByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var pest = await dbContext.Pests
            .AsNoTracking()
            .Include(x => x.Vegetable)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (pest is null)
        {
            throw new EntityNotFoundException(nameof(Pest), id);
        }

        return MapDetails(pest);
    }

    public async Task<PestDetailsDto> CreatePestAsync(CreatePestDto request, CancellationToken cancellationToken = default)
    {
        await createValidator.ValidateAndThrowAsync(request, cancellationToken);
        await EnsureVegetableExistsAsync(request.VegetableId, cancellationToken);

        var now = DateTimeOffset.UtcNow;
        var pest = new Pest
        {
            Id = Guid.NewGuid(),
            VegetableId = request.VegetableId,
            Name = request.Name.Trim(),
            Description = request.Description.Trim(),
            Symptoms = request.Symptoms.Trim(),
            Treatment = request.Treatment.Trim(),
            Photo = request.Photo.Trim(),
            CreatedAt = now,
            UpdatedAt = now
        };

        dbContext.Pests.Add(pest);
        await dbContext.SaveChangesAsync(cancellationToken);

        return await GetPestByIdAsync(pest.Id, cancellationToken);
    }

    public async Task<PestDetailsDto> UpdatePestAsync(Guid id, UpdatePestDto request, CancellationToken cancellationToken = default)
    {
        await updateValidator.ValidateAndThrowAsync(request, cancellationToken);
        await EnsureVegetableExistsAsync(request.VegetableId, cancellationToken);

        var pest = await dbContext.Pests
            .Include(x => x.Vegetable)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (pest is null)
        {
            throw new EntityNotFoundException(nameof(Pest), id);
        }

        pest.VegetableId = request.VegetableId;
        pest.Name = request.Name.Trim();
        pest.Description = request.Description.Trim();
        pest.Symptoms = request.Symptoms.Trim();
        pest.Treatment = request.Treatment.Trim();
        pest.Photo = request.Photo.Trim();
        pest.UpdatedAt = DateTimeOffset.UtcNow;

        await dbContext.SaveChangesAsync(cancellationToken);

        return await GetPestByIdAsync(pest.Id, cancellationToken);
    }

    public async Task DeletePestAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var pest = await dbContext.Pests.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (pest is null)
        {
            throw new EntityNotFoundException(nameof(Pest), id);
        }

        dbContext.Pests.Remove(pest);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureVegetableExistsAsync(Guid vegetableId, CancellationToken cancellationToken)
    {
        var exists = await dbContext.Vegetables.AnyAsync(x => x.Id == vegetableId, cancellationToken);
        if (!exists)
        {
            throw new EntityNotFoundException(nameof(Vegetable), vegetableId);
        }
    }

    private static IQueryable<Pest> ApplySorting(IQueryable<Pest> query, string? sort)
    {
        var normalized = string.IsNullOrWhiteSpace(sort) ? "name" : sort.Trim().ToLower();
        var descending = normalized.StartsWith('-');
        var property = descending ? normalized[1..] : normalized;

        return (property, descending) switch
        {
            ("vegetablename", false) => query.OrderBy(x => x.Vegetable.Name).ThenBy(x => x.Name),
            ("vegetablename", true) => query.OrderByDescending(x => x.Vegetable.Name).ThenBy(x => x.Name),
            ("createdat", false) => query.OrderBy(x => x.CreatedAt).ThenBy(x => x.Name),
            ("createdat", true) => query.OrderByDescending(x => x.CreatedAt).ThenBy(x => x.Name),
            ("updatedat", false) => query.OrderBy(x => x.UpdatedAt).ThenBy(x => x.Name),
            ("updatedat", true) => query.OrderByDescending(x => x.UpdatedAt).ThenBy(x => x.Name),
            ("name", true) => query.OrderByDescending(x => x.Name),
            _ => query.OrderBy(x => x.Name)
        };
    }

    private static PestDetailsDto MapDetails(Pest pest)
    {
        return new PestDetailsDto
        {
            Id = pest.Id,
            VegetableId = pest.VegetableId,
            VegetableName = pest.Vegetable.Name,
            Name = pest.Name,
            Description = pest.Description,
            Symptoms = pest.Symptoms,
            Treatment = pest.Treatment,
            Photo = pest.Photo,
            CreatedAt = pest.CreatedAt,
            UpdatedAt = pest.UpdatedAt
        };
    }
}
