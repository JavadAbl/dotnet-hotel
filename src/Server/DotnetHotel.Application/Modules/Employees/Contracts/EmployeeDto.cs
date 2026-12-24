namespace DotnetHotel.Application.Modules.Employees;

public sealed record EmployeeDto(
    Guid Id,
    string Name,
    string Email,
    string? Phone,
    DateOnly HireDate,
    bool IsActive,
    string? Notes,
    string? IdentityUserId,
    IReadOnlyList<EmployeeTypeDto> EmployeeTypes,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc);
