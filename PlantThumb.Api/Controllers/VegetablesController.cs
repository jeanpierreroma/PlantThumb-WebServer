using Microsoft.AspNetCore.Mvc;
using PlantThumb.Application.DTOs.Vegetables;
using PlantThumb.Application.Interfaces;
using PlantThumb.Application.Queries;

namespace PlantThumb.Api.Controllers;

[ApiController]
[Route("api/v1/vegetables")]
public class VegetablesController(IVegetablesService vegetablesService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetVegetables([FromQuery] VegetableListQuery query, CancellationToken cancellationToken)
    {
        var result = await vegetablesService.GetVegetablesAsync(query, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetVegetableById(Guid id, CancellationToken cancellationToken)
    {
        var result = await vegetablesService.GetVegetableByIdAsync(id, cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateVegetable([FromBody] CreateVegetableDto request, CancellationToken cancellationToken)
    {
        var created = await vegetablesService.CreateVegetableAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetVegetableById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateVegetable(Guid id, [FromBody] UpdateVegetableDto request, CancellationToken cancellationToken)
    {
        var updated = await vegetablesService.UpdateVegetableAsync(id, request, cancellationToken);
        return Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteVegetable(Guid id, CancellationToken cancellationToken)
    {
        await vegetablesService.DeleteVegetableAsync(id, cancellationToken);
        return NoContent();
    }
}
