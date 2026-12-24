using DotnetHotel.Application.Modules.Guests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DotnetHotel.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/guests")]
public sealed class GuestController(IGuestService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult> List([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] string? search = null, [FromQuery] bool? isActive = null, CancellationToken cancellationToken = default)
        => Ok(await service.ListAsync(page, pageSize, search, isActive, cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GuestDto>> Get(Guid id, CancellationToken cancellationToken) => Ok(await service.GetAsync(id, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<GuestDto>> Create(CreateGuestRequest request, CancellationToken cancellationToken)
    {
        var guest = await service.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = guest.Id }, guest);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<GuestDto>> Update(Guid id, UpdateGuestRequest request, CancellationToken cancellationToken) => Ok(await service.UpdateAsync(id, request, cancellationToken));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken) { await service.DeleteAsync(id, cancellationToken); return NoContent(); }
}
