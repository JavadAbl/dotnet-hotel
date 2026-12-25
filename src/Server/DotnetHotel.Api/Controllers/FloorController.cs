using DotnetHotel.Application.Modules.Rooms;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DotnetHotel.Api.Controllers;

[ApiController]
[Authorize]
public sealed class FloorController(IFloorService service) : ControllerBase
{
    [HttpGet("api/v1/floors/layout")]
    public async Task<ActionResult<IReadOnlyList<FloorDto>>> GetLayout(CancellationToken cancellationToken)
        => Ok(await service.GetLayoutAsync(cancellationToken));

    [HttpPost("api/v1/floors/layout")]
    public async Task<ActionResult<IReadOnlyList<FloorDto>>> GenerateLayout(FloorLayoutRequest request, CancellationToken cancellationToken)
        => Ok(await service.GenerateLayoutAsync(request, cancellationToken));
}
