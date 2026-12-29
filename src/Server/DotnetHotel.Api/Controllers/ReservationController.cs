using DotnetHotel.Application.Modules.Reservations;
using DotnetHotel.Domain.Modules.Reservations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DotnetHotel.Api.Controllers;

[ApiController]
[Authorize]
public sealed class ReservationController(IReservationService service) : ControllerBase
{
    [HttpGet("api/v1/reservations/availability")]
    public async Task<ActionResult<IReadOnlyList<AvailabilityFloorDto>>> Availability([FromQuery] DateOnly checkInDate, [FromQuery] DateOnly checkOutDate, CancellationToken cancellationToken)
        => Ok(await service.GetAvailabilityAsync(checkInDate, checkOutDate, cancellationToken));

    [HttpGet("api/v1/reservations")]
    public async Task<ActionResult<IReadOnlyList<ReservationDto>>> List(CancellationToken cancellationToken)
        => Ok(await service.ListAsync(cancellationToken));

    [HttpGet("api/v1/reservations/{id:guid}")]
    public async Task<ActionResult<ReservationDto>> Get(Guid id, CancellationToken cancellationToken)
        => Ok(await service.GetAsync(id, cancellationToken));

    [HttpPost("api/v1/reservations")]
    public async Task<ActionResult<ReservationDto>> Create(CreateReservationRequest request, CancellationToken cancellationToken)
    {
        var reservation = await service.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = reservation.Id }, reservation);
    }

    [Authorize(Roles = "Admin,EmployeeType:Reception")]
    [HttpPost("api/v1/reservations/{id:guid}/status")]
    public async Task<ActionResult<ReservationDto>> SetStatus(Guid id, ReservationStatus status, CancellationToken cancellationToken)
        => Ok(await service.SetStatusAsync(id, status, cancellationToken));
}
