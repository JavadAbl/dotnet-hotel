namespace DotnetHotel.Domain.Modules.Reservations;

using DotnetHotel.Domain.Modules.Guests;
using DotnetHotel.Domain.Modules.Rooms;

public sealed class Reservation
{
    private Reservation() { }

    public Reservation(Guid guestId, DateOnly checkInDate, DateOnly checkOutDate, decimal nightlyRate, string? notes = null)
    {
        if (checkOutDate <= checkInDate) throw new ArgumentException("Check-out must be after check-in.");
        if (nightlyRate < 0) throw new ArgumentOutOfRangeException(nameof(nightlyRate));
        Id = Guid.NewGuid();
        GuestId = guestId;
        CheckInDate = checkInDate;
        CheckOutDate = checkOutDate;
        NightlyRate = nightlyRate;
        Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
        Status = ReservationStatus.Draft;
        PaymentStatus = PaymentStatus.Pending;
        CreatedAtUtc = DateTimeOffset.UtcNow;
        UpdatedAtUtc = CreatedAtUtc;
    }

    public Guid Id { get; private set; }
    public Guid GuestId { get; private set; }
    public DateOnly CheckInDate { get; private set; }
    public DateOnly CheckOutDate { get; private set; }
    public ReservationStatus Status { get; private set; }
    public PaymentStatus PaymentStatus { get; private set; }
    public decimal NightlyRate { get; private set; }
    public decimal PaymentAmount { get; private set; }
    public decimal TotalAmount { get; private set; }
    public string? Notes { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset UpdatedAtUtc { get; private set; }
    public List<ReservationRoom> Rooms { get; private set; } = [];
    public Guest? Guest { get; private set; }

    public void AddRoom(Guid roomId)
        => AddRoom(roomId, NightlyRate);

    public void AddRoom(Guid roomId, decimal dailyRate)
    {
        if (dailyRate < 0) throw new ArgumentOutOfRangeException(nameof(dailyRate));
        if (Rooms.All(item => item.RoomId != roomId)) Rooms.Add(new ReservationRoom(Id, roomId, dailyRate));
        RecalculateTotal();
    }

    public void AddRoom(Room room, decimal dailyRate)
    {
        ArgumentNullException.ThrowIfNull(room);
        if (dailyRate < 0) throw new ArgumentOutOfRangeException(nameof(dailyRate));
        if (Rooms.All(item => item.RoomId != room.Id)) Rooms.Add(new ReservationRoom(Id, room, dailyRate));
        RecalculateTotal();
    }

    public void UpdatePayment(decimal amount, PaymentStatus status)
    {
        if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
        PaymentAmount = amount;
        PaymentStatus = status;
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }

    public void SetStatus(ReservationStatus status)
    {
        Status = status;
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }

    public void UpdateDates(DateOnly checkInDate, DateOnly checkOutDate, decimal nightlyRate, string? notes)
    {
        if (checkOutDate <= checkInDate) throw new ArgumentException("Check-out must be after check-in.");
        if (nightlyRate < 0) throw new ArgumentOutOfRangeException(nameof(nightlyRate));
        CheckInDate = checkInDate;
        CheckOutDate = checkOutDate;
        NightlyRate = nightlyRate;
        Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
        RecalculateTotal();
    }

    private void RecalculateTotal()
    {
        if (Rooms.Count > 0)
        {
            NightlyRate = Rooms.Sum(item => item.DailyRate);
        }

        TotalAmount = NightlyRate * (CheckOutDate.DayNumber - CheckInDate.DayNumber);
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }
}
