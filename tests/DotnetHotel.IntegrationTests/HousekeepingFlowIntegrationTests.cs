using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace DotnetHotel.IntegrationTests;

public sealed class HousekeepingFlowIntegrationTests(PostgresFixture postgres) : IClassFixture<PostgresFixture>
{
    [Fact]
    public async Task Checkout_CreatesRoundRobinTasksAndReservationPromotesCleaningToUrgent()
    {
        using var factory = CreateFactory();
        using var admin = factory.CreateClient();
        await LoginAsync(admin, "admin@dotnethotel.local", "Admin1234!");

        var suffix = Guid.NewGuid().ToString("N");
        var roomCleanerTypeId = await GetEmployeeTypeIdAsync(admin, "Room Cleaner");
        var cleanerA = await CreateCleanerAsync(admin, suffix, "A", roomCleanerTypeId);
        var cleanerB = await CreateCleanerAsync(admin, suffix, "B", roomCleanerTypeId);
        var (roomTypeId, roomIds, roomNumbers) = await CreateRoomsAsync(admin, suffix, 2);
        var guestId = await CreateGuestAsync(admin, suffix);
        var startDate = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(4);
        var reservationId = await CreateReservationAsync(admin, guestId, roomIds, startDate, startDate.AddDays(2));

        using var checkIn = await admin.PostAsync($"/api/v1/reservations/{reservationId}/status?status=CheckedIn", null);
        Assert.Equal(HttpStatusCode.OK, checkIn.StatusCode);
        using var checkOut = await admin.PostAsync($"/api/v1/reservations/{reservationId}/status?status=CheckedOut", null);
        Assert.Equal(HttpStatusCode.OK, checkOut.StatusCode);
        using var repeatedCheckOut = await admin.PostAsync($"/api/v1/reservations/{reservationId}/status?status=CheckedOut", null);
        Assert.Equal(HttpStatusCode.OK, repeatedCheckOut.StatusCode);

        using var tasksResponse = await admin.GetAsync("/api/v1/housekeeping/tasks");
        Assert.Equal(HttpStatusCode.OK, tasksResponse.StatusCode);
        using var tasks = await JsonDocument.ParseAsync(await tasksResponse.Content.ReadAsStreamAsync());
        var checkoutTasks = tasks.RootElement.EnumerateArray()
            .Where(item => item.GetProperty("reservationId").GetGuid() == reservationId)
            .OrderBy(item => item.GetProperty("roomNumber").GetString())
            .ToArray();
        Assert.Equal(2, checkoutTasks.Length);
        Assert.Equal("CheckoutCleaning", checkoutTasks[0].GetProperty("type").GetString());
        Assert.Equal(
            new HashSet<Guid> { cleanerA.Id, cleanerB.Id },
            checkoutTasks.Select(item => item.GetProperty("assignedEmployeeId").GetGuid()).ToHashSet());

        foreach (var roomNumber in roomNumbers)
        {
            using var roomResponse = await admin.GetAsync($"/api/v1/rooms?search={Uri.EscapeDataString(roomNumber)}");
            Assert.Equal(HttpStatusCode.OK, roomResponse.StatusCode);
            using var roomResult = await JsonDocument.ParseAsync(await roomResponse.Content.ReadAsStreamAsync());
            var room = roomResult.RootElement.GetProperty("items").EnumerateArray().Single(item => item.GetProperty("roomNumber").GetString() == roomNumber);
            Assert.Equal("Available", room.GetProperty("housekeepingStatus").GetString());
        }

        using var availabilityResponse = await admin.GetAsync($"/api/v1/reservations/availability?checkInDate={startDate:yyyy-MM-dd}&checkOutDate={startDate.AddDays(2):yyyy-MM-dd}");
        Assert.Equal(HttpStatusCode.OK, availabilityResponse.StatusCode);
        using var availability = await JsonDocument.ParseAsync(await availabilityResponse.Content.ReadAsStreamAsync());
        var availableRoom = availability.RootElement.EnumerateArray()
            .SelectMany(item => item.GetProperty("rooms").EnumerateArray())
            .Single(item => item.GetProperty("id").GetGuid() == roomIds[0]);
        Assert.True(availableRoom.GetProperty("isAvailable").GetBoolean());
        Assert.True(availableRoom.GetProperty("requiresCleaning").GetBoolean());

        var secondReservationId = await CreateReservationAsync(admin, guestId, [roomIds[0]], startDate, startDate.AddDays(2));
        using var promotedTasksResponse = await admin.GetAsync("/api/v1/housekeeping/tasks");
        using var promotedTasks = await JsonDocument.ParseAsync(await promotedTasksResponse.Content.ReadAsStreamAsync());
        var urgentTask = promotedTasks.RootElement.EnumerateArray().Single(item => item.GetProperty("id").GetGuid() == checkoutTasks[0].GetProperty("id").GetGuid());
        Assert.True(urgentTask.GetProperty("isUrgent").GetBoolean());

        var cleanerAClient = factory.CreateClient();
        await LoginAsync(cleanerAClient, cleanerA.Email, "Cleaner123");
        using var cleanerTasksResponse = await cleanerAClient.GetAsync("/api/v1/housekeeping/tasks");
        Assert.Equal(HttpStatusCode.OK, cleanerTasksResponse.StatusCode);
        using var cleanerTasks = await JsonDocument.ParseAsync(await cleanerTasksResponse.Content.ReadAsStreamAsync());
        Assert.Equal(1, cleanerTasks.RootElement.GetArrayLength());
        var ownTaskId = checkoutTasks.Single(item => item.GetProperty("assignedEmployeeId").GetGuid() == cleanerA.Id).GetProperty("id").GetGuid();
        using var completeResponse = await cleanerAClient.PutAsJsonAsync($"/api/v1/housekeeping/tasks/{ownTaskId}/status", new { status = "Done" });
        Assert.Equal(HttpStatusCode.OK, completeResponse.StatusCode);
        using var reopenForbidden = await cleanerAClient.PostAsync($"/api/v1/housekeeping/tasks/{ownTaskId}/reopen", null);
        Assert.Equal(HttpStatusCode.Forbidden, reopenForbidden.StatusCode);

        var cleanerBClient = factory.CreateClient();
        await LoginAsync(cleanerBClient, cleanerB.Email, "Cleaner123");
        using var foreignTask = await cleanerBClient.PutAsJsonAsync($"/api/v1/housekeeping/tasks/{ownTaskId}/status", new { status = "InProgress" });
        Assert.Equal(HttpStatusCode.Forbidden, foreignTask.StatusCode);
        using var reopenResponse = await admin.PostAsync($"/api/v1/housekeeping/tasks/{ownTaskId}/reopen", null);
        Assert.Equal(HttpStatusCode.OK, reopenResponse.StatusCode);

        var urgentTaskId = checkoutTasks.Single(item => item.GetProperty("roomId").GetGuid() == roomIds[0]).GetProperty("id").GetGuid();
        using var unassignUrgentTask = await admin.PutAsJsonAsync($"/api/v1/housekeeping/tasks/{urgentTaskId}/assignment", new { employeeId = (Guid?)null });
        Assert.Equal(HttpStatusCode.OK, unassignUrgentTask.StatusCode);
        using var assignUrgentTask = await admin.PutAsJsonAsync($"/api/v1/housekeeping/tasks/{urgentTaskId}/assignment", new { employeeId = cleanerB.Id });
        Assert.Equal(HttpStatusCode.OK, assignUrgentTask.StatusCode);
        using var assignedUrgentTask = await JsonDocument.ParseAsync(await assignUrgentTask.Content.ReadAsStreamAsync());
        Assert.Equal($"Housekeeping Cleaner B {suffix}", assignedUrgentTask.RootElement.GetProperty("assignedEmployeeName").GetString());

        using var customTaskResponse = await admin.PostAsJsonAsync("/api/v1/housekeeping/tasks", new
        {
            description = "Inspect the lobby after the event.",
            roomId = (Guid?)null,
            assignedEmployeeId = cleanerB.Id
        });
        Assert.Equal(HttpStatusCode.OK, customTaskResponse.StatusCode);
        using var customTask = await JsonDocument.ParseAsync(await customTaskResponse.Content.ReadAsStreamAsync());
        Assert.Equal("Custom", customTask.RootElement.GetProperty("type").GetString());
        Assert.Equal(cleanerB.Id, customTask.RootElement.GetProperty("assignedEmployeeId").GetGuid());
        Assert.False(customTask.RootElement.GetProperty("roomId").ValueKind == JsonValueKind.String);

        using var automaticTaskResponse = await admin.PostAsJsonAsync("/api/v1/housekeeping/tasks", new
        {
            description = "Prepare the linen cart.",
            roomId = (Guid?)null,
            assignedEmployeeId = (Guid?)null
        });
        Assert.Equal(HttpStatusCode.OK, automaticTaskResponse.StatusCode);
        using var automaticTask = await JsonDocument.ParseAsync(await automaticTaskResponse.Content.ReadAsStreamAsync());
        Assert.Contains(
            automaticTask.RootElement.GetProperty("assignedEmployeeId").GetGuid(),
            new[] { cleanerA.Id, cleanerB.Id });

        Assert.NotEqual(Guid.Empty, secondReservationId);
        Assert.NotEqual(Guid.Empty, roomTypeId);
    }

    private WebApplicationFactory<Program> CreateFactory() => new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
    {
        builder.UseSetting("ConnectionStrings:Default", postgres.ConnectionString);
        builder.UseSetting("Database:EnsureCreated", "true");
        builder.UseSetting("Jwt:Key", "integration-test-key-with-at-least-32-characters");
    });

    private static async Task<Guid> GetEmployeeTypeIdAsync(HttpClient client, string name)
    {
        using var response = await client.GetAsync($"/api/v1/employee-types?search={Uri.EscapeDataString(name)}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        return json.RootElement.GetProperty("items").EnumerateArray().Single(item => item.GetProperty("name").GetString() == name).GetProperty("id").GetGuid();
    }

    private static async Task<CleanerResponse> CreateCleanerAsync(HttpClient client, string suffix, string suffixLetter, Guid cleanerTypeId)
    {
        var email = $"housekeeping-{suffix}-{suffixLetter.ToLowerInvariant()}@example.com";
        using var response = await client.PostAsJsonAsync("/api/v1/employees", new
        {
            name = $"Housekeeping Cleaner {suffixLetter} {suffix}",
            email,
            phone = (string?)null,
            hireDate = DateOnly.FromDateTime(DateTime.UtcNow),
            notes = (string?)null,
            identityUserId = (string?)null,
            employeeTypeIds = new[] { cleanerTypeId },
            password = "Cleaner123"
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        using var json = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        return new CleanerResponse(json.RootElement.GetProperty("id").GetGuid(), email);
    }

    private static async Task<(Guid RoomTypeId, Guid[] RoomIds, string[] RoomNumbers)> CreateRoomsAsync(HttpClient client, string suffix, int count)
    {
        using var roomTypeResponse = await client.PostAsJsonAsync("/api/v1/room-types", new
        {
            name = $"Housekeeping room type {suffix}",
            description = "Housekeeping integration test",
            maximumOccupancy = 2,
            bedConfiguration = "Queen",
            dailyRate = 140m
        });
        Assert.Equal(HttpStatusCode.Created, roomTypeResponse.StatusCode);
        using var roomType = await JsonDocument.ParseAsync(await roomTypeResponse.Content.ReadAsStreamAsync());
        var roomTypeId = roomType.RootElement.GetProperty("id").GetGuid();
        using var floorResponse = await client.PostAsJsonAsync("/api/v1/floors/layout", new
        {
            floors = new[] { new { number = 1, roomCount = 0, name = $"Housekeeping floor {suffix}" } }
        });
        Assert.Equal(HttpStatusCode.OK, floorResponse.StatusCode);
        var roomIds = new List<Guid>();
        var roomNumbers = new List<string>();
        for (var index = 0; index < count; index++)
        {
            var roomNumber = $"H{suffix[..5]}{index + 1}";
            using var response = await client.PostAsJsonAsync("/api/v1/rooms", new { roomNumber, floor = 1, roomTypeId, housekeepingStatus = "Available" });
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            using var room = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
            roomIds.Add(room.RootElement.GetProperty("id").GetGuid());
            roomNumbers.Add(roomNumber);
        }

        return (roomTypeId, roomIds.ToArray(), roomNumbers.ToArray());
    }

    private static async Task<Guid> CreateGuestAsync(HttpClient client, string suffix)
    {
        using var response = await client.PostAsJsonAsync("/api/v1/guests", new
        {
            name = $"Housekeeping Guest {suffix}",
            email = $"housekeeping-guest-{suffix}@example.com",
            phone = (string?)null,
            nationality = "US",
            dateOfBirth = (DateOnly?)null,
            address = (string?)null,
            identityDocumentType = (string?)null,
            identityDocumentNumber = (string?)null,
            notes = (string?)null
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        using var json = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        return json.RootElement.GetProperty("id").GetGuid();
    }

    private static async Task<Guid> CreateReservationAsync(HttpClient client, Guid guestId, IReadOnlyCollection<Guid> roomIds, DateOnly checkIn, DateOnly checkOut)
    {
        using var response = await client.PostAsJsonAsync("/api/v1/reservations", new
        {
            guestId,
            checkInDate = checkIn,
            checkOutDate = checkOut,
            roomIds,
            paymentAmount = 0m,
            paymentStatus = "Pending",
            status = "Confirmed",
            notes = "Housekeeping integration test"
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        using var json = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        return json.RootElement.GetProperty("id").GetGuid();
    }

    private static async Task LoginAsync(HttpClient client, string email, string password)
    {
        using var response = await client.PostAsJsonAsync("/api/v1/auth/login", new { email, password });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.False(string.IsNullOrWhiteSpace(auth?.AccessToken));
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.AccessToken);
    }

    private sealed record CleanerResponse(Guid Id, string Email);
    private sealed record AuthResponse(string AccessToken, DateTimeOffset AccessTokenExpiresAtUtc);
}
