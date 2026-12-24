namespace DotnetHotel.Application.Modules.Employees;

public sealed record EmployeeTypeDto(Guid Id, string Name, string? Description, bool IsActive, DateTimeOffset CreatedAtUtc, DateTimeOffset UpdatedAtUtc);
