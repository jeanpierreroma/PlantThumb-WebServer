using PlantThumb.Application.Common.Models;
using PlantThumb.Application.DTOs.Vegetables;
using PlantThumb.Application.Queries;

namespace PlantThumb.Application.Interfaces;

public interface IVegetablesService
{
    Task<PagedResult<VegetableSummaryDto>> GetVegetablesAsync(VegetableListQuery query, CancellationToken cancellationToken = default);
    Task<VegetableDetailsDto> GetVegetableByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<VegetableDetailsDto> CreateVegetableAsync(CreateVegetableDto request, CancellationToken cancellationToken = default);
    Task<VegetableDetailsDto> UpdateVegetableAsync(Guid id, UpdateVegetableDto request, CancellationToken cancellationToken = default);
    Task DeleteVegetableAsync(Guid id, CancellationToken cancellationToken = default);
}
