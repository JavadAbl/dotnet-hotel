namespace DotnetHotel.Application.Modules.Employees;

public sealed record CreateEmployeeRequest(
    string Name,
    string Email,
    string? Phone,
    DateOnly HireDate,
    string? Notes,
    string? IdentityUserId,
    IReadOnlyCollection<Guid>? EmployeeTypeIds,
    string? Password = null);
