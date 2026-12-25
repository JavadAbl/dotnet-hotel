using DotnetHotel.Domain.Modules.Reservations;

namespace DotnetHotel.Application.Modules.Reservations;

public interface IReservationService
{
    Task<IReadOnlyList<AvailabilityFloorDto>> GetAvailabilityAsync(DateOnly checkInDate, DateOnly checkOutDate, CancellationToken cancellationToken);
    Task<IReadOnlyList<ReservationDto>> ListAsync(CancellationToken cancellationToken);
    Task<ReservationDto> GetAsync(Guid id, CancellationToken cancellationToken);
    Task<ReservationDto> CreateAsync(CreateReservationRequest request, CancellationToken cancellationToken);
    Task<ReservationDto> SetStatusAsync(Guid id, ReservationStatus status, CancellationToken cancellationToken);
}
