using Microsoft.AspNetCore.Mvc;
using PlantThumb.Application.DTOs.Pests;
using PlantThumb.Application.Interfaces;
using PlantThumb.Application.Queries;

namespace PlantThumb.Api.Controllers;

[ApiController]
[Route("api/v1/pests")]
public class PestsController(IPestsService pestsService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPests([FromQuery] PestListQuery query, CancellationToken cancellationToken)
    {
        var result = await pestsService.GetPestsAsync(query, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPestById(Guid id, CancellationToken cancellationToken)
    {
        var result = await pestsService.GetPestByIdAsync(id, cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreatePest([FromBody] CreatePestDto request, CancellationToken cancellationToken)
    {
        var created = await pestsService.CreatePestAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetPestById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdatePest(Guid id, [FromBody] UpdatePestDto request, CancellationToken cancellationToken)
    {
        var updated = await pestsService.UpdatePestAsync(id, request, cancellationToken);
        return Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeletePest(Guid id, CancellationToken cancellationToken)
    {
        await pestsService.DeletePestAsync(id, cancellationToken);
        return NoContent();
    }
}
