using DotnetHotel.Domain.Modules.Reservations;
using DotnetHotel.Domain.Modules.Rooms;
using Xunit;

namespace DotnetHotel.UnitTests;

public sealed class ReservationAndFloorTests
{
    [Fact]
    public void Floor_Constructor_UsesDefaultName()
    {
        var floor = new Floor(2);

        Assert.Equal(2, floor.Number);
        Assert.Equal("Floor 2", floor.Name);
        Assert.True(floor.IsActive);
    }

    [Fact]
    public void Reservation_AddRooms_CalculatesTotalByNightsAndRooms()
    {
        var reservation = new Reservation(Guid.NewGuid(), new DateOnly(2026, 1, 10), new DateOnly(2026, 1, 13), 125);

        reservation.AddRoom(Guid.NewGuid());
        reservation.AddRoom(Guid.NewGuid());

        Assert.Equal(750m, reservation.TotalAmount);
    }

    [Fact]
    public void Reservation_RejectsCheckoutBeforeCheckin()
    {
        Assert.Throws<ArgumentException>(() => new Reservation(Guid.NewGuid(), new DateOnly(2026, 1, 13), new DateOnly(2026, 1, 10), 125));
    }
}
