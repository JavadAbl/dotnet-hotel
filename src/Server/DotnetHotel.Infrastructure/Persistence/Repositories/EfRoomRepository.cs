using DotnetHotel.Application.Common;
using DotnetHotel.Application.Modules.Rooms;
using DotnetHotel.Domain.Modules.Rooms;
using Microsoft.EntityFrameworkCore;

namespace DotnetHotel.Infrastructure.Persistence.Repositories;

public sealed class EfRoomRepository(AppDbContext db) : IRoomRepository
{
    public async Task<PagedResult<Room>> ListAsync(int page, int pageSize, string? search, Guid? roomTypeId, HousekeepingStatus? housekeepingStatus, bool? isActive, CancellationToken cancellationToken)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var query = db.Rooms.AsNoTracking().Include(item => item.RoomType).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(item => EF.Functions.ILike(item.RoomNumber, $"%{search.Trim()}%"));
        }

        if (roomTypeId.HasValue)
        {
            query = query.Where(item => item.RoomTypeId == roomTypeId.Value);
        }

        if (housekeepingStatus.HasValue)
        {
            query = query.Where(item => item.HousekeepingStatus == housekeepingStatus.Value);
        }

        if (isActive.HasValue)
        {
            query = query.Where(item => item.IsActive == isActive.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query.OrderBy(item => item.RoomNumber)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        return new PagedResult<Room>(items, page, pageSize, totalCount);
    }

    public Task<Room?> FindByIdAsync(Guid id, CancellationToken cancellationToken)
        => db.Rooms.Include(item => item.RoomType).SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

    public Task<bool> ExistsByNumberAsync(string roomNumber, Guid? excludingId, CancellationToken cancellationToken)
    {
        var normalizedRoomNumber = roomNumber.ToLower();
        return db.Rooms.AnyAsync(item => item.RoomNumber.ToLower() == normalizedRoomNumber
            && (!excludingId.HasValue || item.Id != excludingId.Value), cancellationToken);
    }

    public Task<bool> HasActiveRoomTypeAsync(Guid roomTypeId, CancellationToken cancellationToken)
        => db.RoomTypes.AnyAsync(item => item.Id == roomTypeId && item.IsActive, cancellationToken);

    public async Task<IReadOnlyList<Room>> ListAllAsync(CancellationToken cancellationToken)
        => await db.Rooms.AsNoTracking().Include(item => item.RoomType).OrderBy(item => item.Floor).ThenBy(item => item.RoomNumber).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Room>> FindByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
        => await db.Rooms.Include(item => item.RoomType).Where(item => ids.Contains(item.Id)).ToListAsync(cancellationToken);

    public void Add(Room room) => db.Rooms.Add(room);

    public void Remove(Room room) => db.Rooms.Remove(room);
}
