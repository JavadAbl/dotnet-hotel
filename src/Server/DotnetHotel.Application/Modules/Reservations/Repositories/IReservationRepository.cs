using DotnetHotel.Domain.Modules.Reservations;

namespace DotnetHotel.Application.Modules.Reservations;

public interface IReservationRepository
{
    Task<IReadOnlyList<Reservation>> ListAsync(CancellationToken cancellationToken);
    Task<Reservation?> FindByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<HashSet<Guid>> FindReservedRoomIdsAsync(DateOnly checkInDate, DateOnly checkOutDate, CancellationToken cancellationToken);
    void Add(Reservation reservation);
}
