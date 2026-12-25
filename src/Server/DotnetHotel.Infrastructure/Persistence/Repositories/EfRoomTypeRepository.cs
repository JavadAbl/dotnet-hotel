using DotnetHotel.Application.Common;
using DotnetHotel.Application.Modules.Rooms;
using DotnetHotel.Domain.Modules.Rooms;
using Microsoft.EntityFrameworkCore;

namespace DotnetHotel.Infrastructure.Persistence.Repositories;

public sealed class EfRoomTypeRepository(AppDbContext db) : IRoomTypeRepository
{
    public Task<RoomType?> FindFirstActiveAsync(CancellationToken cancellationToken)
        => db.RoomTypes.AsNoTracking().Where(item => item.IsActive).OrderBy(item => item.Name).FirstOrDefaultAsync(cancellationToken);

    public Task<bool> ExistsActiveAsync(Guid id, CancellationToken cancellationToken)
        => db.RoomTypes.AnyAsync(item => item.Id == id && item.IsActive, cancellationToken);

    public async Task<PagedResult<RoomType>> ListAsync(int page, int pageSize, string? search, bool? isActive, CancellationToken cancellationToken)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var query = db.RoomTypes.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(item => EF.Functions.ILike(item.Name, $"%{search.Trim()}%"));
        }

        if (isActive.HasValue)
        {
            query = query.Where(item => item.IsActive == isActive.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query.OrderBy(item => item.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        return new PagedResult<RoomType>(items, page, pageSize, totalCount);
    }

    public Task<RoomType?> FindByIdAsync(Guid id, CancellationToken cancellationToken)
        => db.RoomTypes.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

    public Task<bool> ExistsByNameAsync(string name, Guid? excludingId, CancellationToken cancellationToken)
    {
        var normalizedName = name.ToLower();
        return db.RoomTypes.AnyAsync(item => item.Name.ToLower() == normalizedName
            && (!excludingId.HasValue || item.Id != excludingId.Value), cancellationToken);
    }

    public Task<bool> HasRoomsAsync(Guid id, CancellationToken cancellationToken)
        => db.Rooms.AnyAsync(item => item.RoomTypeId == id, cancellationToken);

    public void Add(RoomType roomType) => db.RoomTypes.Add(roomType);

    public void Remove(RoomType roomType) => db.RoomTypes.Remove(roomType);
}
