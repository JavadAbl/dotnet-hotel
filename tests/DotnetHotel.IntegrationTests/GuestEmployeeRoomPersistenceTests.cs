using DotnetHotel.Application.Modules.Employees;
using DotnetHotel.Application.Modules.Guests;
using DotnetHotel.Application.Modules.Rooms;
using DotnetHotel.Infrastructure.Modules.Employees;
using DotnetHotel.Infrastructure.Modules.Guests;
using DotnetHotel.Infrastructure.Modules.Rooms;
using DotnetHotel.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DotnetHotel.IntegrationTests;

public sealed class GuestEmployeeRoomPersistenceTests(PostgresFixture postgres) : IClassFixture<PostgresFixture>
{
    [Fact]
    public async Task Modules_CreateListFilterAndProtectReferencedTypes()
    {
        await using var db = CreateDb();
        await db.Database.EnsureCreatedAsync();
        var employeeTypeService = new EmployeeTypeService(db);
        var employeeService = new EmployeeService(db);
        var roomTypeService = new RoomTypeService(db);
        var roomService = new RoomService(db);
        var guestService = new GuestService(db);

        var seededTypes = await employeeTypeService.ListAsync(1, 20, null, true, CancellationToken.None);
        Assert.Contains(seededTypes.Items, type => type.Name == "Reception");
        var employee = await employeeService.CreateAsync(new CreateEmployeeRequest("Morgan Smith", "morgan@example.com", "555-0100", new DateOnly(2024, 2, 1), null, null, seededTypes.Items.Take(2).Select(type => type.Id).ToArray()), CancellationToken.None);
        Assert.Equal(2, employee.EmployeeTypes.Count);

        var roomType = await roomTypeService.CreateAsync(new CreateRoomTypeRequest("Integration Suite", "Test room type", 2, "Queen"), CancellationToken.None);
        var room = await roomService.CreateAsync(new CreateRoomRequest("901", 9, roomType.Id), CancellationToken.None);
        Assert.Equal("Integration Suite", room.RoomTypeName);
        var filteredRooms = await roomService.ListAsync(1, 20, null, roomType.Id, null, true, CancellationToken.None);
        Assert.Contains(filteredRooms.Items, item => item.Id == room.Id);

        var guest = await guestService.CreateAsync(new CreateGuestRequest("Taylor Guest", "taylor@example.com", null, "US", null, null, null, null, null), CancellationToken.None);
        var guests = await guestService.ListAsync(1, 20, "Taylor", true, CancellationToken.None);
        Assert.Contains(guests.Items, item => item.Id == guest.Id);

        await Assert.ThrowsAsync<InvalidOperationException>(() => roomTypeService.DeleteAsync(roomType.Id, CancellationToken.None));
    }

    private AppDbContext CreateDb() => new(new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(postgres.ConnectionString).Options);
}
