using DotnetHotel.Application.Modules.Catalog;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DotnetHotel.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/catalog/items")]
public sealed class CatalogController(ICatalogService catalogService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult> List([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] string? search = null, CancellationToken cancellationToken = default)
        => Ok(await catalogService.ListAsync(page, pageSize, search, cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CatalogItemDto>> Get(Guid id, CancellationToken cancellationToken)
        => Ok(await catalogService.GetAsync(id, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<CatalogItemDto>> Create(CreateCatalogItemRequest request, CancellationToken cancellationToken)
    {
        var item = await catalogService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = item.Id }, item);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<CatalogItemDto>> Update(Guid id, UpdateCatalogItemRequest request, CancellationToken cancellationToken)
        => Ok(await catalogService.UpdateAsync(id, request, cancellationToken));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await catalogService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
