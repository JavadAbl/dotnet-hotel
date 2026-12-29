using DotnetHotel.Application.Modules.Reservations;
using DotnetHotel.Domain.Modules.Rooms;

namespace DotnetHotel.Application.Modules.Reception.Services;

public sealed class ReceptionService(IReservationRepository reservationRepository) : IReceptionService
{
    public async Task<IReadOnlyList<ReceptionSituationDto>> ListSituationsAsync(CancellationToken cancellationToken)
        => (await reservationRepository.ListAsync(cancellationToken))
            .Select(reservation => new ReceptionSituationDto(
                reservation.Id,
                reservation.GuestId,
                reservation.Guest?.Name ?? "Unknown guest",
                reservation.Guest?.Email ?? string.Empty,
                reservation.Guest?.Phone,
                reservation.CheckInDate,
                reservation.CheckOutDate,
                reservation.Status,
                reservation.PaymentStatus,
                reservation.PaymentAmount,
                reservation.TotalAmount,
                reservation.Rooms.Select(room => new ReceptionRoomDto(
                    room.RoomId,
                    room.Room?.RoomNumber ?? "Unknown room",
                    room.Room?.Floor ?? 0,
                    room.Room?.RoomType?.Name ?? "Unassigned type",
                    room.Room?.HousekeepingStatus ?? HousekeepingStatus.Maintenance)).ToList()))
            .ToList();
}
