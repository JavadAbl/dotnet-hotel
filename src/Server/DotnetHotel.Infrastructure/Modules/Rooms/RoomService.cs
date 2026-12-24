using DotnetHotel.Application.Common;
using DotnetHotel.Application.Modules.Rooms;
using DotnetHotel.Domain.Modules.Rooms;
using DotnetHotel.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DotnetHotel.Infrastructure.Modules.Rooms;

public sealed class RoomTypeService(AppDbContext db) : IRoomTypeService
{
    public async Task<PagedResult<RoomTypeDto>> ListAsync(int page, int pageSize, string? search, bool? isActive, CancellationToken cancellationToken)
    {
        page = Math.Max(page, 1); pageSize = Math.Clamp(pageSize, 1, 100);
        var query = db.RoomTypes.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search)) query = query.Where(item => EF.Functions.ILike(item.Name, $"%{search.Trim()}%"));
        if (isActive.HasValue) query = query.Where(item => item.IsActive == isActive.Value);
        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query.OrderBy(item => item.Name).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return new PagedResult<RoomTypeDto>(items.Select(ToDto).ToList(), page, pageSize, totalCount);
    }

    public async Task<RoomTypeDto> GetAsync(Guid id, CancellationToken cancellationToken)
        => ToDto(await db.RoomTypes.AsNoTracking().SingleOrDefaultAsync(item => item.Id == id, cancellationToken) ?? throw new ResourceNotFoundException("Room type", id));

    public async Task<RoomTypeDto> CreateAsync(CreateRoomTypeRequest request, CancellationToken cancellationToken)
    {
        var normalizedName = request.Name?.Trim() ?? string.Empty;
        if (await db.RoomTypes.AnyAsync(item => item.Name.ToLower() == normalizedName.ToLower(), cancellationToken)) throw new InvalidOperationException("A room type with this name already exists.");
        var type = new RoomType(normalizedName, request.Description, request.MaximumOccupancy, request.BedConfiguration);
        db.RoomTypes.Add(type); await db.SaveChangesAsync(cancellationToken); return ToDto(type);
    }

    public async Task<RoomTypeDto> UpdateAsync(Guid id, UpdateRoomTypeRequest request, CancellationToken cancellationToken)
    {
        var type = await db.RoomTypes.SingleOrDefaultAsync(item => item.Id == id, cancellationToken) ?? throw new ResourceNotFoundException("Room type", id);
        var normalizedName = request.Name?.Trim() ?? string.Empty;
        if (await db.RoomTypes.AnyAsync(item => item.Id != id && item.Name.ToLower() == normalizedName.ToLower(), cancellationToken)) throw new InvalidOperationException("A room type with this name already exists.");
        type.Update(normalizedName, request.Description, request.MaximumOccupancy, request.BedConfiguration, request.IsActive);
        await db.SaveChangesAsync(cancellationToken); return ToDto(type);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var type = await db.RoomTypes.SingleOrDefaultAsync(item => item.Id == id, cancellationToken) ?? throw new ResourceNotFoundException("Room type", id);
        if (await db.Rooms.AnyAsync(item => item.RoomTypeId == id, cancellationToken)) throw new InvalidOperationException("Room types referenced by rooms cannot be deleted. Deactivate the type instead.");
        db.RoomTypes.Remove(type); await db.SaveChangesAsync(cancellationToken);
    }

    internal static RoomTypeDto ToDto(RoomType item) => new(item.Id, item.Name, item.Description, item.MaximumOccupancy, item.BedConfiguration, item.IsActive, item.CreatedAtUtc, item.UpdatedAtUtc);
}

public sealed class RoomService(AppDbContext db) : IRoomService
{
    public async Task<PagedResult<RoomDto>> ListAsync(int page, int pageSize, string? search, Guid? roomTypeId, HousekeepingStatus? housekeepingStatus, bool? isActive, CancellationToken cancellationToken)
    {
        page = Math.Max(page, 1); pageSize = Math.Clamp(pageSize, 1, 100);
        var query = db.Rooms.AsNoTracking().Include(item => item.RoomType).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search)) query = query.Where(item => EF.Functions.ILike(item.RoomNumber, $"%{search.Trim()}%"));
        if (roomTypeId.HasValue) query = query.Where(item => item.RoomTypeId == roomTypeId.Value);
        if (housekeepingStatus.HasValue) query = query.Where(item => item.HousekeepingStatus == housekeepingStatus.Value);
        if (isActive.HasValue) query = query.Where(item => item.IsActive == isActive.Value);
        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query.OrderBy(item => item.RoomNumber).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return new PagedResult<RoomDto>(items.Select(ToDto).ToList(), page, pageSize, totalCount);
    }

    public async Task<RoomDto> GetAsync(Guid id, CancellationToken cancellationToken)
        => ToDto(await db.Rooms.AsNoTracking().Include(item => item.RoomType).SingleOrDefaultAsync(item => item.Id == id, cancellationToken) ?? throw new ResourceNotFoundException("Room", id));

    public async Task<RoomDto> CreateAsync(CreateRoomRequest request, CancellationToken cancellationToken)
    {
        await EnsureRoomType(request.RoomTypeId, cancellationToken);
        var normalizedRoomNumber = request.RoomNumber?.Trim() ?? string.Empty;
        if (await db.Rooms.AnyAsync(item => item.RoomNumber.ToLower() == normalizedRoomNumber.ToLower(), cancellationToken)) throw new InvalidOperationException("A room with this number already exists.");
        var room = new Room(normalizedRoomNumber, request.Floor, request.RoomTypeId, request.HousekeepingStatus);
        db.Rooms.Add(room); await db.SaveChangesAsync(cancellationToken);
        return await GetAsync(room.Id, cancellationToken);
    }

    public async Task<RoomDto> UpdateAsync(Guid id, UpdateRoomRequest request, CancellationToken cancellationToken)
    {
        var room = await db.Rooms.SingleOrDefaultAsync(item => item.Id == id, cancellationToken) ?? throw new ResourceNotFoundException("Room", id);
        await EnsureRoomType(request.RoomTypeId, cancellationToken);
        var normalizedRoomNumber = request.RoomNumber?.Trim() ?? string.Empty;
        if (await db.Rooms.AnyAsync(item => item.Id != id && item.RoomNumber.ToLower() == normalizedRoomNumber.ToLower(), cancellationToken)) throw new InvalidOperationException("A room with this number already exists.");
        room.Update(normalizedRoomNumber, request.Floor, request.RoomTypeId, request.HousekeepingStatus, request.IsActive);
        await db.SaveChangesAsync(cancellationToken); return await GetAsync(id, cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var room = await db.Rooms.SingleOrDefaultAsync(item => item.Id == id, cancellationToken) ?? throw new ResourceNotFoundException("Room", id);
        db.Rooms.Remove(room); await db.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureRoomType(Guid id, CancellationToken cancellationToken)
    {
        if (!await db.RoomTypes.AnyAsync(item => item.Id == id && item.IsActive, cancellationToken)) throw new InvalidOperationException("The room type does not exist or is inactive.");
    }

    private static RoomDto ToDto(Room item) => new(item.Id, item.RoomNumber, item.Floor, item.RoomTypeId, item.RoomType?.Name ?? string.Empty, item.HousekeepingStatus, item.IsActive, item.CreatedAtUtc, item.UpdatedAtUtc);
}
