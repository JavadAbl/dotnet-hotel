using DotnetHotel.Application.Modules.Reservations;
using DotnetHotel.Domain.Modules.Reservations;
using Microsoft.EntityFrameworkCore;

namespace DotnetHotel.Infrastructure.Persistence.Repositories;

public sealed class EfReservationRepository(AppDbContext db) : IReservationRepository
{
    private static readonly ReservationStatus[] BlockingStatuses = [ReservationStatus.Draft, ReservationStatus.Confirmed, ReservationStatus.CheckedIn];

    public async Task<IReadOnlyList<Reservation>> ListAsync(CancellationToken cancellationToken)
        => await db.Reservations.AsNoTracking().Include(item => item.Guest).Include(item => item.Rooms).ThenInclude(item => item.Room).ThenInclude(item => item!.RoomType).OrderByDescending(item => item.CheckInDate).ThenByDescending(item => item.CreatedAtUtc).ToListAsync(cancellationToken);

    public Task<Reservation?> FindByIdAsync(Guid id, CancellationToken cancellationToken)
        => db.Reservations.Include(item => item.Guest).Include(item => item.Rooms).ThenInclude(item => item.Room).ThenInclude(item => item!.RoomType).SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

    public async Task<HashSet<Guid>> FindReservedRoomIdsAsync(DateOnly checkInDate, DateOnly checkOutDate, CancellationToken cancellationToken)
    {
        var ids = await db.Reservations.Where(item => BlockingStatuses.Contains(item.Status)
                && item.CheckInDate < checkOutDate
                && item.CheckOutDate > checkInDate)
            .SelectMany(item => item.Rooms.Select(room => room.RoomId))
            .ToListAsync(cancellationToken);
        return ids.ToHashSet();
    }

    public void Add(Reservation reservation) => db.Reservations.Add(reservation);
}
