using PlantThumb.Application.Common.Models;
using PlantThumb.Application.DTOs.Pests;
using PlantThumb.Application.Queries;

namespace PlantThumb.Application.Interfaces;

public interface IPestsService
{
    Task<PagedResult<PestSummaryDto>> GetPestsAsync(PestListQuery query, CancellationToken cancellationToken = default);
    Task<PestDetailsDto> GetPestByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PestDetailsDto> CreatePestAsync(CreatePestDto request, CancellationToken cancellationToken = default);
    Task<PestDetailsDto> UpdatePestAsync(Guid id, UpdatePestDto request, CancellationToken cancellationToken = default);
    Task DeletePestAsync(Guid id, CancellationToken cancellationToken = default);
}
