using DotnetHotel.Application.Common;
using DotnetHotel.Domain.Modules.Rooms;

namespace DotnetHotel.Application.Modules.Rooms.Services;

public sealed class FloorService(IFloorRepository floorRepository, IRoomRepository roomRepository, IRoomTypeRepository roomTypeRepository, IUnitOfWork unitOfWork) : IFloorService
{
    public async Task<IReadOnlyList<FloorDto>> GetLayoutAsync(CancellationToken cancellationToken)
        => await BuildLayout(cancellationToken);

    public async Task<IReadOnlyList<FloorDto>> GenerateLayoutAsync(FloorLayoutRequest request, CancellationToken cancellationToken)
    {
        if (request.Floors is null || request.Floors.Count == 0) throw new ArgumentException("At least one floor is required.");
        var existingRooms = (await roomRepository.ListAllAsync(cancellationToken)).ToList();
        RoomType? defaultRoomType = null;
        foreach (var setup in request.Floors.OrderBy(item => item.Number))
        {
            if (setup.Number < 1 || setup.RoomCount < 0) throw new ArgumentException("Floor numbers and room counts must be positive.");
            var floor = await floorRepository.FindByNumberAsync(setup.Number, cancellationToken);
            if (floor is null)
            {
                floor = new Floor(setup.Number, setup.Name);
                floorRepository.Add(floor);
            }
            else
            {
                floor.Update(setup.Name, true);
            }

            var floorRooms = existingRooms.Where(item => item.Floor == setup.Number).ToList();
            var nextSequence = 1;
            while (floorRooms.Count < setup.RoomCount)
            {
                defaultRoomType ??= await roomTypeRepository.FindFirstActiveAsync(cancellationToken)
                    ?? throw new InvalidOperationException("Create an active room type before generating rooms.");
                while (existingRooms.Any(item => item.RoomNumber == $"{setup.Number}{nextSequence:00}")) nextSequence++;
                var room = new Room($"{setup.Number}{nextSequence:00}", setup.Number, defaultRoomType.Id, HousekeepingStatus.Available);
                room.SetLayout((floorRooms.Count / 4) + 1, (floorRooms.Count % 4) + 1);
                roomRepository.Add(room);
                existingRooms.Add(room);
                floorRooms.Add(room);
                nextSequence++;
            }
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await BuildLayout(cancellationToken);
    }

    private async Task<IReadOnlyList<FloorDto>> BuildLayout(CancellationToken cancellationToken)
    {
        var floors = await floorRepository.ListAsync(cancellationToken);
        var rooms = await roomRepository.ListAllAsync(cancellationToken);
        return floors.OrderBy(item => item.Number).Select(floor => new FloorDto(
            floor.Id,
            floor.Number,
            floor.Name,
            floor.IsActive,
            rooms.Where(room => room.Floor == floor.Number).OrderBy(room => room.GridRow).ThenBy(room => room.GridColumn).ThenBy(room => room.RoomNumber).Select(ToDto).ToList())).ToList();
    }

    private static RoomDto ToDto(Room item) => new(item.Id, item.RoomNumber, item.Floor, item.RoomTypeId, item.RoomType?.Name ?? string.Empty, item.HousekeepingStatus, item.IsActive, item.GridRow, item.GridColumn, item.CreatedAtUtc, item.UpdatedAtUtc);
}
