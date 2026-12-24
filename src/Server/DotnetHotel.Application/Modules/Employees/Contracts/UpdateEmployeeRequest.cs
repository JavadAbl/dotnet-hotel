namespace DotnetHotel.Application.Modules.Employees;

public sealed record UpdateEmployeeRequest(
    string Name,
    string Email,
    string? Phone,
    DateOnly HireDate,
    string? Notes,
    string? IdentityUserId,
    IReadOnlyCollection<Guid>? EmployeeTypeIds,
    bool IsActive);
