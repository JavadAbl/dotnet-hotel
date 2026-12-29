using DotnetHotel.Domain.Modules.Reservations;

namespace DotnetHotel.Application.Modules.Reception;

public sealed record ReceptionSituationDto(
    Guid ReservationId,
    Guid GuestId,
    string GuestName,
    string GuestEmail,
    string? GuestPhone,
    DateOnly CheckInDate,
    DateOnly CheckOutDate,
    ReservationStatus Status,
    PaymentStatus PaymentStatus,
    decimal PaymentAmount,
    decimal TotalAmount,
    IReadOnlyList<ReceptionRoomDto> Rooms);
