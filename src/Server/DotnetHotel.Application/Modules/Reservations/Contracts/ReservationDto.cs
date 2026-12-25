using DotnetHotel.Domain.Modules.Reservations;

namespace DotnetHotel.Application.Modules.Reservations;

public sealed record ReservationRoomDto(Guid RoomId, string RoomNumber, int Floor, string RoomTypeName, decimal DailyRate = 0m);

public sealed record ReservationDto(
    Guid Id,
    Guid GuestId,
    string GuestName,
    DateOnly CheckInDate,
    DateOnly CheckOutDate,
    ReservationStatus Status,
    PaymentStatus PaymentStatus,
    decimal NightlyRate,
    decimal PaymentAmount,
    decimal TotalAmount,
    string? Notes,
    IReadOnlyList<ReservationRoomDto> Rooms,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc);
