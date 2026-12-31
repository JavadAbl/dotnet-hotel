namespace DotnetHotel.Domain.Modules.Reservations;

using DotnetHotel.Domain.Modules.Rooms;

public sealed class ReservationRoom
{
    private ReservationRoom() { }

    public ReservationRoom(Guid reservationId, Guid roomId, decimal dailyRate = 0m)
    {
        if (dailyRate < 0) throw new ArgumentOutOfRangeException(nameof(dailyRate));
        ReservationId = reservationId;
        RoomId = roomId;
        DailyRate = decimal.Round(dailyRate, 2, MidpointRounding.AwayFromZero);
    }

    public ReservationRoom(Guid reservationId, Room room, decimal dailyRate = 0m)
        : this(reservationId, room?.Id ?? throw new ArgumentNullException(nameof(room)), dailyRate)
    {
        Room = room;
    }

    public Guid ReservationId { get; private set; }
    public Guid RoomId { get; private set; }
    public decimal DailyRate { get; private set; }
    public Room? Room { get; private set; }
}
