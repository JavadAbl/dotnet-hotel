using DotnetHotel.Application.Modules.Rooms;
using DotnetHotel.Domain.Modules.Rooms;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DotnetHotel.Api.Controllers;

[ApiController]
[Authorize]
public sealed class RoomTypeController(IRoomTypeService service) : ControllerBase
{
    [HttpGet("api/v1/room-types")]
    public async Task<ActionResult> List([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] string? search = null, [FromQuery] bool? isActive = null, CancellationToken cancellationToken = default) => Ok(await service.ListAsync(page, pageSize, search, isActive, cancellationToken));
    [HttpGet("api/v1/room-types/{id:guid}")]
    public async Task<ActionResult<RoomTypeDto>> Get(Guid id, CancellationToken cancellationToken) => Ok(await service.GetAsync(id, cancellationToken));
    [HttpPost("api/v1/room-types")]
    public async Task<ActionResult<RoomTypeDto>> Create(CreateRoomTypeRequest request, CancellationToken cancellationToken) { var type = await service.CreateAsync(request, cancellationToken); return CreatedAtAction(nameof(Get), new { id = type.Id }, type); }
    [HttpPut("api/v1/room-types/{id:guid}")]
    public async Task<ActionResult<RoomTypeDto>> Update(Guid id, UpdateRoomTypeRequest request, CancellationToken cancellationToken) => Ok(await service.UpdateAsync(id, request, cancellationToken));
    [HttpDelete("api/v1/room-types/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken) { await service.DeleteAsync(id, cancellationToken); return NoContent(); }
}

[ApiController]
[Authorize]
public sealed class RoomController(IRoomService service) : ControllerBase
{
    [HttpGet("api/v1/rooms")]
    public async Task<ActionResult> List([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] string? search = null, [FromQuery] Guid? roomTypeId = null, [FromQuery] HousekeepingStatus? housekeepingStatus = null, [FromQuery] bool? isActive = null, CancellationToken cancellationToken = default) => Ok(await service.ListAsync(page, pageSize, search, roomTypeId, housekeepingStatus, isActive, cancellationToken));
    [HttpGet("api/v1/rooms/{id:guid}")]
    public async Task<ActionResult<RoomDto>> Get(Guid id, CancellationToken cancellationToken) => Ok(await service.GetAsync(id, cancellationToken));
    [HttpPost("api/v1/rooms")]
    public async Task<ActionResult<RoomDto>> Create(CreateRoomRequest request, CancellationToken cancellationToken) { var room = await service.CreateAsync(request, cancellationToken); return CreatedAtAction(nameof(Get), new { id = room.Id }, room); }
    [HttpPut("api/v1/rooms/{id:guid}")]
    public async Task<ActionResult<RoomDto>> Update(Guid id, UpdateRoomRequest request, CancellationToken cancellationToken) => Ok(await service.UpdateAsync(id, request, cancellationToken));
    [HttpDelete("api/v1/rooms/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken) { await service.DeleteAsync(id, cancellationToken); return NoContent(); }
}
