using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace DotnetHotel.IntegrationTests;

public sealed class ReceptionFlowIntegrationTests(PostgresFixture postgres) : IClassFixture<PostgresFixture>
{
    [Fact]
    public async Task ReceptionEndpoint_RestrictsAccessAndReturnsGuestRoomSituations()
    {
        using var factory = CreateFactory();
        using var anonymousClient = factory.CreateClient();
        using var adminClient = factory.CreateClient();
        using var receptionClient = factory.CreateClient();
        using var staffClient = factory.CreateClient();

        using (var unauthorized = await anonymousClient.GetAsync("/api/v1/reception/situations"))
        {
            Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        }

        await LoginAsync(adminClient, "admin@dotnethotel.local", "Admin1234!");
        using var employeeTypesResponse = await adminClient.GetAsync("/api/v1/employee-types?search=Reception");
        Assert.Equal(HttpStatusCode.OK, employeeTypesResponse.StatusCode);
        using var employeeTypes = await JsonDocument.ParseAsync(await employeeTypesResponse.Content.ReadAsStreamAsync());
        var receptionTypeId = employeeTypes.RootElement.GetProperty("items").EnumerateArray()
            .Single(item => item.GetProperty("name").GetString() == "Reception")
            .GetProperty("id").GetGuid();

        var suffix = Guid.NewGuid().ToString("N");
        using var roomTypeResponse = await adminClient.PostAsJsonAsync("/api/v1/room-types", new
        {
            name = $"Reception room type {suffix}",
            description = "Reception flow integration test",
            maximumOccupancy = 2,
            bedConfiguration = "Queen",
            dailyRate = 175m
        });
        Assert.Equal(HttpStatusCode.Created, roomTypeResponse.StatusCode);
        using var roomType = await JsonDocument.ParseAsync(await roomTypeResponse.Content.ReadAsStreamAsync());
        var roomTypeId = roomType.RootElement.GetProperty("id").GetGuid();

        using var roomResponse = await adminClient.PostAsJsonAsync("/api/v1/rooms", new
        {
            roomNumber = $"R{suffix[..6]}",
            floor = 5,
            roomTypeId,
            housekeepingStatus = "Available"
        });
        Assert.Equal(HttpStatusCode.Created, roomResponse.StatusCode);
        using var room = await JsonDocument.ParseAsync(await roomResponse.Content.ReadAsStreamAsync());
        var roomId = room.RootElement.GetProperty("id").GetGuid();
        var roomNumber = room.RootElement.GetProperty("roomNumber").GetString();

        var guestEmail = $"guest-{suffix}@example.com";
        using var guestResponse = await adminClient.PostAsJsonAsync("/api/v1/guests", new
        {
            name = "Reception Flow Guest",
            email = guestEmail,
            phone = "555-0199",
            nationality = "US",
            dateOfBirth = (DateOnly?)null,
            address = (string?)null,
            identityDocumentType = (string?)null,
            identityDocumentNumber = (string?)null,
            notes = (string?)null
        });
        Assert.Equal(HttpStatusCode.Created, guestResponse.StatusCode);
        using var guest = await JsonDocument.ParseAsync(await guestResponse.Content.ReadAsStreamAsync());
        var guestId = guest.RootElement.GetProperty("id").GetGuid();

        var checkIn = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(2);
        using var reservationResponse = await adminClient.PostAsJsonAsync("/api/v1/reservations", new
        {
            guestId,
            checkInDate = checkIn,
            checkOutDate = checkIn.AddDays(2),
            roomIds = new[] { roomId },
            paymentAmount = 0m,
            paymentStatus = "Pending",
            status = "Confirmed",
            notes = "Reception flow integration test"
        });
        Assert.Equal(HttpStatusCode.Created, reservationResponse.StatusCode);
        using var reservation = await JsonDocument.ParseAsync(await reservationResponse.Content.ReadAsStreamAsync());
        var reservationId = reservation.RootElement.GetProperty("id").GetGuid();

        var receptionistEmail = $"reception-{suffix}@example.com";
        using var receptionistResponse = await adminClient.PostAsJsonAsync("/api/v1/employees", new
        {
            name = "Reception Flow Employee",
            email = receptionistEmail,
            phone = (string?)null,
            hireDate = DateOnly.FromDateTime(DateTime.UtcNow),
            notes = (string?)null,
            identityUserId = (string?)null,
            employeeTypeIds = new[] { receptionTypeId },
            password = "Reception123"
        });
        Assert.Equal(HttpStatusCode.Created, receptionistResponse.StatusCode);

        var staffEmail = $"staff-{suffix}@example.com";
        using var staffResponse = await adminClient.PostAsJsonAsync("/api/v1/employees", new
        {
            name = "Reception Flow Staff",
            email = staffEmail,
            phone = (string?)null,
            hireDate = DateOnly.FromDateTime(DateTime.UtcNow),
            notes = (string?)null,
            identityUserId = (string?)null,
            employeeTypeIds = Array.Empty<Guid>(),
            password = "StaffMember123"
        });
        Assert.Equal(HttpStatusCode.Created, staffResponse.StatusCode);

        using var adminSituations = await adminClient.GetAsync("/api/v1/reception/situations");
        Assert.Equal(HttpStatusCode.OK, adminSituations.StatusCode);

        await LoginAsync(receptionClient, receptionistEmail, "Reception123");
        using var currentUserResponse = await receptionClient.GetAsync("/api/v1/auth/me");
        var currentUser = await currentUserResponse.Content.ReadFromJsonAsync<CurrentUserResponse>();
        Assert.Contains("Reception", currentUser!.EmployeeTypes);

        using var situationsResponse = await receptionClient.GetAsync("/api/v1/reception/situations");
        Assert.Equal(HttpStatusCode.OK, situationsResponse.StatusCode);
        using var situations = await JsonDocument.ParseAsync(await situationsResponse.Content.ReadAsStreamAsync());
        var guestSituation = situations.RootElement.EnumerateArray()
            .Single(item => item.GetProperty("reservationId").GetGuid() == reservationId);
        Assert.Equal("Reception Flow Guest", guestSituation.GetProperty("guestName").GetString());
        Assert.Equal(guestEmail, guestSituation.GetProperty("guestEmail").GetString());
        Assert.Equal(roomNumber, guestSituation.GetProperty("rooms")[0].GetProperty("roomNumber").GetString());

        using var checkInResponse = await receptionClient.PostAsync($"/api/v1/reservations/{reservationId}/status?status=CheckedIn", null);
        Assert.Equal(HttpStatusCode.OK, checkInResponse.StatusCode);

        await LoginAsync(staffClient, staffEmail, "StaffMember123");
        using var forbidden = await staffClient.GetAsync("/api/v1/reception/situations");
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    private WebApplicationFactory<Program> CreateFactory() =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseSetting("ConnectionStrings:Default", postgres.ConnectionString);
            builder.UseSetting("Database:EnsureCreated", "true");
            builder.UseSetting("Jwt:Key", "integration-test-key-with-at-least-32-characters");
        });

    private static async Task LoginAsync(HttpClient client, string email, string password)
    {
        using var response = await client.PostAsJsonAsync("/api/v1/auth/login", new { email, password });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.False(string.IsNullOrWhiteSpace(auth?.AccessToken));
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.AccessToken);
    }

    private sealed record AuthResponse(string AccessToken, DateTimeOffset AccessTokenExpiresAtUtc);
    private sealed record CurrentUserResponse(string Id, string Email, IReadOnlyList<string> Roles, IReadOnlyList<string> EmployeeTypes);
}
