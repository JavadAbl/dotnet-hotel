using DotnetHotel.Application.Common;
using DotnetHotel.Application.Modules.Rooms;
using DotnetHotel.Domain.Modules.Rooms;

namespace DotnetHotel.Application.Modules.Rooms.Services;

public sealed class RoomService(IRoomRepository repository, IUnitOfWork unitOfWork) : IRoomService
{
    public async Task<PagedResult<RoomDto>> ListAsync(int page, int pageSize, string? search, Guid? roomTypeId, HousekeepingStatus? housekeepingStatus, bool? isActive, CancellationToken cancellationToken)
    {
        var result = await repository.ListAsync(page, pageSize, search, roomTypeId, housekeepingStatus, isActive, cancellationToken);
        return new PagedResult<RoomDto>(result.Items.Select(ToDto).ToList(), result.Page, result.PageSize, result.TotalCount);
    }

    public async Task<RoomDto> GetAsync(Guid id, CancellationToken cancellationToken)
        => ToDto(await repository.FindByIdAsync(id, cancellationToken)
            ?? throw new ResourceNotFoundException("Room", id));

    public async Task<RoomDto> CreateAsync(CreateRoomRequest request, CancellationToken cancellationToken)
    {
        await EnsureRoomType(request.RoomTypeId, cancellationToken);
        var normalizedRoomNumber = request.RoomNumber?.Trim() ?? string.Empty;
        if (await repository.ExistsByNumberAsync(normalizedRoomNumber, null, cancellationToken))
        {
            throw new InvalidOperationException("A room with this number already exists.");
        }

        var room = new Room(normalizedRoomNumber, request.Floor, request.RoomTypeId, request.HousekeepingStatus);
        repository.Add(room);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await GetAsync(room.Id, cancellationToken);
    }

    public async Task<RoomDto> UpdateAsync(Guid id, UpdateRoomRequest request, CancellationToken cancellationToken)
    {
        var room = await repository.FindByIdAsync(id, cancellationToken)
            ?? throw new ResourceNotFoundException("Room", id);
        await EnsureRoomType(request.RoomTypeId, cancellationToken);
        var normalizedRoomNumber = request.RoomNumber?.Trim() ?? string.Empty;
        if (await repository.ExistsByNumberAsync(normalizedRoomNumber, id, cancellationToken))
        {
            throw new InvalidOperationException("A room with this number already exists.");
        }

        room.Update(normalizedRoomNumber, request.Floor, request.RoomTypeId, request.HousekeepingStatus, request.IsActive);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await GetAsync(id, cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var room = await repository.FindByIdAsync(id, cancellationToken)
            ?? throw new ResourceNotFoundException("Room", id);
        repository.Remove(room);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureRoomType(Guid id, CancellationToken cancellationToken)
    {
        if (!await repository.HasActiveRoomTypeAsync(id, cancellationToken))
        {
            throw new InvalidOperationException("The room type does not exist or is inactive.");
        }
    }

    private static RoomDto ToDto(Room item) => new(item.Id, item.RoomNumber, item.Floor, item.RoomTypeId, item.RoomType?.Name ?? string.Empty, item.HousekeepingStatus, item.IsActive, item.GridRow, item.GridColumn, item.CreatedAtUtc, item.UpdatedAtUtc);
}
