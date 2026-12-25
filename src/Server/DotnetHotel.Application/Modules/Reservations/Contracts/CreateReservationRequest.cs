using DotnetHotel.Domain.Modules.Reservations;

namespace DotnetHotel.Application.Modules.Reservations;

public sealed record CreateReservationRequest(
    Guid GuestId,
    DateOnly CheckInDate,
    DateOnly CheckOutDate,
    IReadOnlyList<Guid> RoomIds,
    decimal NightlyRate = 0,
    decimal PaymentAmount = 0,
    PaymentStatus PaymentStatus = PaymentStatus.Pending,
    ReservationStatus Status = ReservationStatus.Confirmed,
    string? Notes = null);
