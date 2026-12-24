using DotnetHotel.Application.Common;

namespace DotnetHotel.Application.Modules.Employees;

public sealed record EmployeeTypeDto(Guid Id, string Name, string? Description, bool IsActive, DateTimeOffset CreatedAtUtc, DateTimeOffset UpdatedAtUtc);
public sealed record CreateEmployeeTypeRequest(string Name, string? Description);
public sealed record UpdateEmployeeTypeRequest(string Name, string? Description, bool IsActive);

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

public sealed record CreateEmployeeRequest(
    string Name,
    string Email,
    string? Phone,
    DateOnly HireDate,
    string? Notes,
    string? IdentityUserId,
    IReadOnlyCollection<Guid>? EmployeeTypeIds,
    string? Password = null);

public sealed record UpdateEmployeeRequest(
    string Name,
    string Email,
    string? Phone,
    DateOnly HireDate,
    string? Notes,
    string? IdentityUserId,
    IReadOnlyCollection<Guid>? EmployeeTypeIds,
    bool IsActive);

public interface IEmployeeTypeService
{
    Task<PagedResult<EmployeeTypeDto>> ListAsync(int page, int pageSize, string? search, bool? isActive, CancellationToken cancellationToken);
    Task<EmployeeTypeDto> GetAsync(Guid id, CancellationToken cancellationToken);
    Task<EmployeeTypeDto> CreateAsync(CreateEmployeeTypeRequest request, CancellationToken cancellationToken);
    Task<EmployeeTypeDto> UpdateAsync(Guid id, UpdateEmployeeTypeRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}

public interface IEmployeeService
{
    Task<PagedResult<EmployeeDto>> ListAsync(int page, int pageSize, string? search, Guid? employeeTypeId, bool? isActive, CancellationToken cancellationToken);
    Task<EmployeeDto> GetAsync(Guid id, CancellationToken cancellationToken);
    Task<EmployeeDto> CreateAsync(CreateEmployeeRequest request, CancellationToken cancellationToken);
    Task<EmployeeDto> UpdateAsync(Guid id, UpdateEmployeeRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
