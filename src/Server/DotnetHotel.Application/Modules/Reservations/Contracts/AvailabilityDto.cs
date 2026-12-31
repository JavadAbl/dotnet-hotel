using DotnetHotel.Domain.Modules.Rooms;

namespace DotnetHotel.Application.Modules.Reservations;

public sealed record AvailabilityRoomDto(Guid Id, string RoomNumber, int Floor, Guid RoomTypeId, string RoomTypeName, HousekeepingStatus HousekeepingStatus, bool IsAvailable, int GridRow, int GridColumn, decimal DailyRate = 0m, bool RequiresCleaning = false);

public sealed record AvailabilityFloorDto(int Number, string Name, IReadOnlyList<AvailabilityRoomDto> Rooms);
