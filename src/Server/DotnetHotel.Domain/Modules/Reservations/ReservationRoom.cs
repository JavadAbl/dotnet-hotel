namespace DotnetHotel.Domain.Modules.Reservations;

using DotnetHotel.Domain.Modules.Rooms;

public sealed class ReservationRoom
{
    private ReservationRoom() { }

    public ReservationRoom(Guid reservationId, Guid roomId)
    {
        ReservationId = reservationId;
        RoomId = roomId;
    }

    public Guid ReservationId { get; private set; }
    public Guid RoomId { get; private set; }
    public Room? Room { get; private set; }
}
