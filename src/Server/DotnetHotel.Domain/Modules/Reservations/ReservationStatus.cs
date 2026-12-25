namespace DotnetHotel.Domain.Modules.Reservations;

public enum ReservationStatus
{
    Draft,
    Confirmed,
    CheckedIn,
    CheckedOut,
    Cancelled,
    NoShow
}
