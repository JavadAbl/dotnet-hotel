using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace DotnetHotel.IntegrationTests;

public sealed class AuthAndEmployeeIntegrationTests(PostgresFixture postgres) : IClassFixture<PostgresFixture>
{
    [Fact]
    public async Task AdminLogin_RefreshesToken_AndRegistrationEndpointIsUnavailable()
    {
        using var factory = CreateFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = true });

        var login = await client.PostAsJsonAsync("/api/v1/auth/login", new { email = "admin@dotnethotel.local", password = "Admin1234!" });
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        var loginBody = await login.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.False(string.IsNullOrWhiteSpace(loginBody?.AccessToken));

        var refresh = await client.PostAsync("/api/v1/auth/refresh", null);
        Assert.Equal(HttpStatusCode.OK, refresh.StatusCode);
        var refreshBody = await refresh.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.False(string.IsNullOrWhiteSpace(refreshBody?.AccessToken));

        var registration = await client.PostAsJsonAsync("/api/v1/auth/register", new { email = "public@example.com", password = "Password1" });
        Assert.Equal(HttpStatusCode.NotFound, registration.StatusCode);
    }

    [Fact]
    public async Task EmployeePassword_CreatesLoginAccount_AndInvalidEmployeeRollsBackAccount()
    {
        using var factory = CreateFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = true });

        var adminLogin = await client.PostAsJsonAsync("/api/v1/auth/login", new { email = "admin@dotnethotel.local", password = "Admin1234!" });
        var admin = await adminLogin.Content.ReadFromJsonAsync<AuthResponse>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", admin!.AccessToken);

        var email = $"employee-{Guid.NewGuid():N}@example.com";
        var createEmployee = await client.PostAsJsonAsync("/api/v1/employees", new
        {
            name = "Provisioned Employee",
            email,
            phone = (string?)null,
            hireDate = "2024-02-01",
            notes = (string?)null,
            employeeTypeIds = Array.Empty<Guid>(),
            password = "Employee123"
        });
        Assert.Equal(HttpStatusCode.Created, createEmployee.StatusCode);

        var employeeLogin = await client.PostAsJsonAsync("/api/v1/auth/login", new { email, password = "Employee123" });
        Assert.Equal(HttpStatusCode.OK, employeeLogin.StatusCode);

        var rollbackEmail = $"rollback-{Guid.NewGuid():N}@example.com";
        var invalidEmployee = await client.PostAsJsonAsync("/api/v1/employees", new
        {
            name = " ",
            email = rollbackEmail,
            phone = (string?)null,
            hireDate = "2024-02-01",
            notes = (string?)null,
            employeeTypeIds = Array.Empty<Guid>(),
            password = "Employee123"
        });
        Assert.Equal(HttpStatusCode.BadRequest, invalidEmployee.StatusCode);

        client.DefaultRequestHeaders.Authorization = null;
        var rolledBackLogin = await client.PostAsJsonAsync("/api/v1/auth/login", new { email = rollbackEmail, password = "Employee123" });
        Assert.Equal(HttpStatusCode.Unauthorized, rolledBackLogin.StatusCode);
    }

    private WebApplicationFactory<Program> CreateFactory() =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseSetting("ConnectionStrings:Default", postgres.ConnectionString);
            builder.UseSetting("Database:EnsureCreated", "true");
            builder.UseSetting("Jwt:Key", "integration-test-key-with-at-least-32-characters");
        });

    private sealed record AuthResponse(string AccessToken, DateTimeOffset AccessTokenExpiresAtUtc);
}
