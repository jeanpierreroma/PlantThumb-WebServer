using FluentValidation;
using Microsoft.EntityFrameworkCore;
using PlantThumb.Application.Abstractions;
using PlantThumb.Application.Common.Exceptions;
using PlantThumb.Application.Common.Models;
using PlantThumb.Application.DTOs.Vegetables;
using PlantThumb.Application.Interfaces;
using PlantThumb.Application.Queries;
using PlantThumb.Domain.Entities;

namespace PlantThumb.Application.Services;

public class VegetablesService(
    IAppDbContext dbContext,
    IValidator<CreateVegetableDto> createValidator,
    IValidator<UpdateVegetableDto> updateValidator) : IVegetablesService
{
    public async Task<PagedResult<VegetableSummaryDto>> GetVegetablesAsync(VegetableListQuery query, CancellationToken cancellationToken = default)
    {
        var vegetablesQuery = dbContext.Vegetables
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Filter))
        {
            var filter = query.Filter.Trim().ToLower();
            vegetablesQuery = vegetablesQuery.Where(x =>
                x.Name.ToLower().Contains(filter) ||
                x.Description.ToLower().Contains(filter) ||
                x.VegetableCode.ToLower().Contains(filter) ||
                x.Season.ToLower().Contains(filter));
        }

        vegetablesQuery = ApplySorting(vegetablesQuery, query.Sort);

        var totalCount = await vegetablesQuery.CountAsync(cancellationToken);
        var items = await vegetablesQuery
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(x => new VegetableSummaryDto
            {
                Id = x.Id,
                SourceVegetableId = x.SourceVegetableId,
                VegetableCode = x.VegetableCode,
                CatalogId = x.CatalogId,
                Name = x.Name,
                Description = x.Description,
                ThumbnailImage = x.ThumbnailImage,
                Season = x.Season,
                DaysToGermination = x.DaysToGermination,
                DaysToHarvestSeeds = x.DaysToHarvestSeeds,
                DaysToHarvestSeedlings = x.DaysToHarvestSeedlings,
                PestCount = x.Pests.Count,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt
            })
            .ToListAsync(cancellationToken);

        return PagedResult<VegetableSummaryDto>.Create(items, query.Page, query.PageSize, totalCount);
    }

    public async Task<VegetableDetailsDto> GetVegetableByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var vegetable = await dbContext.Vegetables
            .AsNoTracking()
            .Include(x => x.Pests)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (vegetable is null)
        {
            throw new EntityNotFoundException(nameof(Vegetable), id);
        }

        return MapDetails(vegetable);
    }

    public async Task<VegetableDetailsDto> CreateVegetableAsync(CreateVegetableDto request, CancellationToken cancellationToken = default)
    {
        await createValidator.ValidateAndThrowAsync(request, cancellationToken);

        var now = DateTimeOffset.UtcNow;
        var vegetable = new Vegetable
        {
            Id = Guid.NewGuid(),
            CreatedAt = now,
            UpdatedAt = now
        };

        ApplyVegetableValues(vegetable, request, now);

        dbContext.Vegetables.Add(vegetable);
        await dbContext.SaveChangesAsync(cancellationToken);

        return MapDetails(vegetable);
    }

    public async Task<VegetableDetailsDto> UpdateVegetableAsync(Guid id, UpdateVegetableDto request, CancellationToken cancellationToken = default)
    {
        await updateValidator.ValidateAndThrowAsync(request, cancellationToken);

        var vegetable = await dbContext.Vegetables
            .Include(x => x.Pests)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (vegetable is null)
        {
            throw new EntityNotFoundException(nameof(Vegetable), id);
        }

        ApplyVegetableValues(vegetable, request, DateTimeOffset.UtcNow);

        await dbContext.SaveChangesAsync(cancellationToken);

        return MapDetails(vegetable);
    }

    public async Task DeleteVegetableAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var vegetable = await dbContext.Vegetables.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (vegetable is null)
        {
            throw new EntityNotFoundException(nameof(Vegetable), id);
        }

        dbContext.Vegetables.Remove(vegetable);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static IQueryable<Vegetable> ApplySorting(IQueryable<Vegetable> query, string? sort)
    {
        var normalized = string.IsNullOrWhiteSpace(sort) ? "name" : sort.Trim().ToLower();
        var descending = normalized.StartsWith('-');
        var property = descending ? normalized[1..] : normalized;

        return (property, descending) switch
        {
            ("vegetablecode", false) => query.OrderBy(x => x.VegetableCode),
            ("vegetablecode", true) => query.OrderByDescending(x => x.VegetableCode),
            ("catalogid", false) => query.OrderBy(x => x.CatalogId).ThenBy(x => x.Name),
            ("catalogid", true) => query.OrderByDescending(x => x.CatalogId).ThenBy(x => x.Name),
            ("daystogermination", false) => query.OrderBy(x => x.DaysToGermination).ThenBy(x => x.Name),
            ("daystogermination", true) => query.OrderByDescending(x => x.DaysToGermination).ThenBy(x => x.Name),
            ("daystoharvestseeds", false) => query.OrderBy(x => x.DaysToHarvestSeeds).ThenBy(x => x.Name),
            ("daystoharvestseeds", true) => query.OrderByDescending(x => x.DaysToHarvestSeeds).ThenBy(x => x.Name),
            ("daystoharvestseedlings", false) => query.OrderBy(x => x.DaysToHarvestSeedlings).ThenBy(x => x.Name),
            ("daystoharvestseedlings", true) => query.OrderByDescending(x => x.DaysToHarvestSeedlings).ThenBy(x => x.Name),
            ("createdat", false) => query.OrderBy(x => x.CreatedAt).ThenBy(x => x.Name),
            ("createdat", true) => query.OrderByDescending(x => x.CreatedAt).ThenBy(x => x.Name),
            ("updatedat", false) => query.OrderBy(x => x.UpdatedAt).ThenBy(x => x.Name),
            ("updatedat", true) => query.OrderByDescending(x => x.UpdatedAt).ThenBy(x => x.Name),
            ("name", true) => query.OrderByDescending(x => x.Name),
            _ => query.OrderBy(x => x.Name)
        };
    }

    private static VegetableDetailsDto MapDetails(Vegetable vegetable)
    {
        return new VegetableDetailsDto
        {
            Id = vegetable.Id,
            SourceVegetableId = vegetable.SourceVegetableId,
            VegetableCode = vegetable.VegetableCode,
            CatalogId = vegetable.CatalogId,
            Name = vegetable.Name,
            Description = vegetable.Description,
            ThumbnailImage = vegetable.ThumbnailImage,
            SeedDepth = vegetable.SeedDepth,
            GerminationSoilTemp = vegetable.GerminationSoilTemp,
            DaysToGermination = vegetable.DaysToGermination,
            SowIndoors = vegetable.SowIndoors,
            SowOutdoors = vegetable.SowOutdoors,
            PhRange = vegetable.PhRange,
            GrowingSoilTemp = vegetable.GrowingSoilTemp,
            SpacingBeds = vegetable.SpacingBeds,
            Watering = vegetable.Watering,
            Light = vegetable.Light,
            GoodCompanions = vegetable.GoodCompanions,
            BadCompanions = vegetable.BadCompanions,
            SowingDescription = vegetable.SowingDescription,
            GrowingDescription = vegetable.GrowingDescription,
            HarvestDescription = vegetable.HarvestDescription,
            Active = vegetable.Active,
            Season = vegetable.Season,
            DaysToHarvestSeeds = vegetable.DaysToHarvestSeeds,
            DaysToHarvestSeedlings = vegetable.DaysToHarvestSeedlings,
            HealthBenefits = vegetable.HealthBenefits,
            CreatedAt = vegetable.CreatedAt,
            UpdatedAt = vegetable.UpdatedAt,
            Pests = vegetable.Pests
                .OrderBy(x => x.Name)
                .Select(MapPest)
                .ToList()
        };
    }

    private static VegetablePestDto MapPest(Pest pest)
    {
        return new VegetablePestDto
        {
            Id = pest.Id,
            VegetableId = pest.VegetableId,
            Name = pest.Name,
            Description = pest.Description,
            Symptoms = pest.Symptoms,
            Treatment = pest.Treatment,
            Photo = pest.Photo,
            CreatedAt = pest.CreatedAt,
            UpdatedAt = pest.UpdatedAt
        };
    }

    private static void ApplyVegetableValues(Vegetable vegetable, CreateVegetableDto request, DateTimeOffset now)
    {
        vegetable.SourceVegetableId = request.SourceVegetableId;
        vegetable.VegetableCode = request.VegetableCode.Trim();
        vegetable.CatalogId = request.CatalogId;
        vegetable.Name = request.Name.Trim();
        vegetable.Description = request.Description.Trim();
        vegetable.ThumbnailImage = request.ThumbnailImage.Trim();
        vegetable.SeedDepth = request.SeedDepth.Trim();
        vegetable.GerminationSoilTemp = request.GerminationSoilTemp.Trim();
        vegetable.DaysToGermination = request.DaysToGermination;
        vegetable.SowIndoors = request.SowIndoors.Trim();
        vegetable.SowOutdoors = request.SowOutdoors.Trim();
        vegetable.PhRange = request.PhRange.Trim();
        vegetable.GrowingSoilTemp = request.GrowingSoilTemp.Trim();
        vegetable.SpacingBeds = request.SpacingBeds.Trim();
        vegetable.Watering = request.Watering.Trim();
        vegetable.Light = request.Light.Trim();
        vegetable.GoodCompanions = request.GoodCompanions.Trim();
        vegetable.BadCompanions = request.BadCompanions.Trim();
        vegetable.SowingDescription = string.IsNullOrWhiteSpace(request.SowingDescription) ? null : request.SowingDescription.Trim();
        vegetable.GrowingDescription = request.GrowingDescription.Trim();
        vegetable.HarvestDescription = request.HarvestDescription.Trim();
        vegetable.Active = request.Active;
        vegetable.Season = request.Season.Trim();
        vegetable.DaysToHarvestSeeds = request.DaysToHarvestSeeds;
        vegetable.DaysToHarvestSeedlings = request.DaysToHarvestSeedlings;
        vegetable.HealthBenefits = request.HealthBenefits.Trim();
        vegetable.UpdatedAt = now;

        SyncPests(vegetable, request.Pests, now);
    }

    private static void ApplyVegetableValues(Vegetable vegetable, UpdateVegetableDto request, DateTimeOffset now)
    {
        ApplyVegetableValues(vegetable, new CreateVegetableDto
        {
            SourceVegetableId = request.SourceVegetableId,
            VegetableCode = request.VegetableCode,
            CatalogId = request.CatalogId,
            Name = request.Name,
            Description = request.Description,
            ThumbnailImage = request.ThumbnailImage,
            SeedDepth = request.SeedDepth,
            GerminationSoilTemp = request.GerminationSoilTemp,
            DaysToGermination = request.DaysToGermination,
            SowIndoors = request.SowIndoors,
            SowOutdoors = request.SowOutdoors,
            PhRange = request.PhRange,
            GrowingSoilTemp = request.GrowingSoilTemp,
            SpacingBeds = request.SpacingBeds,
            Watering = request.Watering,
            Light = request.Light,
            GoodCompanions = request.GoodCompanions,
            BadCompanions = request.BadCompanions,
            SowingDescription = request.SowingDescription,
            GrowingDescription = request.GrowingDescription,
            HarvestDescription = request.HarvestDescription,
            Active = request.Active,
            Season = request.Season,
            DaysToHarvestSeeds = request.DaysToHarvestSeeds,
            DaysToHarvestSeedlings = request.DaysToHarvestSeedlings,
            HealthBenefits = request.HealthBenefits,
            Pests = request.Pests
        }, now);
    }

    private static void SyncPests(Vegetable vegetable, IReadOnlyCollection<VegetablePestWriteDto> pestRequests, DateTimeOffset now)
    {
        var existingPests = vegetable.Pests.ToDictionary(x => x.Id);
        var incomingIds = pestRequests
            .Where(x => x.Id.HasValue && x.Id.Value != Guid.Empty)
            .Select(x => x.Id!.Value)
            .ToHashSet();

        var pestsToRemove = vegetable.Pests
            .Where(x => !incomingIds.Contains(x.Id))
            .ToList();

        foreach (var pest in pestsToRemove)
        {
            vegetable.Pests.Remove(pest);
        }

        foreach (var pestRequest in pestRequests)
        {
            if (pestRequest.Id.HasValue && pestRequest.Id.Value != Guid.Empty && existingPests.TryGetValue(pestRequest.Id.Value, out var existingPest))
            {
                existingPest.Name = pestRequest.Name.Trim();
                existingPest.Description = pestRequest.Description.Trim();
                existingPest.Symptoms = pestRequest.Symptoms.Trim();
                existingPest.Treatment = pestRequest.Treatment.Trim();
                existingPest.Photo = pestRequest.Photo.Trim();
                existingPest.UpdatedAt = now;
                continue;
            }

            vegetable.Pests.Add(new Pest
            {
                Id = Guid.NewGuid(),
                VegetableId = vegetable.Id,
                Name = pestRequest.Name.Trim(),
                Description = pestRequest.Description.Trim(),
                Symptoms = pestRequest.Symptoms.Trim(),
                Treatment = pestRequest.Treatment.Trim(),
                Photo = pestRequest.Photo.Trim(),
                CreatedAt = now,
                UpdatedAt = now
            });
        }
    }
}
