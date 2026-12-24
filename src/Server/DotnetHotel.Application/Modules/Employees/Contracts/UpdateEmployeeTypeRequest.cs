namespace DotnetHotel.Application.Modules.Employees;

public sealed record UpdateEmployeeTypeRequest(string Name, string? Description, bool IsActive);
