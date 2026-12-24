using DotnetHotel.Domain.Modules.Employees;
using DotnetHotel.Domain.Modules.Guests;
using DotnetHotel.Domain.Modules.Rooms;
using Xunit;

namespace DotnetHotel.UnitTests;

public sealed class GuestEmployeeRoomTests
{
    [Fact]
    public void Guest_Constructor_TrimsRequiredAndOptionalFields()
    {
        var guest = new Guest("  Jane Doe ", " jane@example.com ", " 555-1212 ", " Canadian ", new DateOnly(1990, 1, 2), "  1 Main St ", " Passport ", " A123 ", "  VIP ");

        Assert.Equal("Jane Doe", guest.Name);
        Assert.Equal("jane@example.com", guest.Email);
        Assert.Equal("555-1212", guest.Phone);
        Assert.Equal("Canadian", guest.Nationality);
        Assert.Equal("1 Main St", guest.Address);
        Assert.Equal("Passport", guest.IdentityDocumentType);
        Assert.Equal("A123", guest.IdentityDocumentNumber);
        Assert.Equal("VIP", guest.Notes);
        Assert.True(guest.IsActive);
    }

    [Fact]
    public void Guest_Constructor_RejectsMissingNameOrInvalidEmail()
    {
        Assert.Throws<ArgumentException>(() => new Guest("  ", "jane@example.com", null, null, null, null, null, null, null));
        Assert.Throws<ArgumentException>(() => new Guest("Jane", "invalid", null, null, null, null, null, null, null));
    }

    [Fact]
    public void Employee_SetTypes_AllowsMultipleAssignmentsWithoutDuplicates()
    {
        var employee = new Employee("  Alex  ", "alex@example.com", null, new DateOnly(2025, 1, 1), null);
        var reception = Guid.NewGuid();
        var cook = Guid.NewGuid();

        employee.SetTypes([reception, cook, reception]);

        Assert.Equal(2, employee.TypeAssignments.Count);
        Assert.Contains(employee.TypeAssignments, assignment => assignment.EmployeeTypeId == reception);
        Assert.Contains(employee.TypeAssignments, assignment => assignment.EmployeeTypeId == cook);
    }

    [Fact]
    public void RoomType_RejectsInvalidOccupancy()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new RoomType("Suite", null, 0, "King"));
        Assert.Throws<ArgumentOutOfRangeException>(() => new RoomType("Suite", null, 101, "King"));
    }

    [Fact]
    public void Room_ChangeStatus_UpdatesHousekeepingStatus()
    {
        var room = new Room(" 101 ", 1, Guid.NewGuid());

        room.ChangeStatus(HousekeepingStatus.Cleaning);

        Assert.Equal("101", room.RoomNumber);
        Assert.Equal(HousekeepingStatus.Cleaning, room.HousekeepingStatus);
    }
}
