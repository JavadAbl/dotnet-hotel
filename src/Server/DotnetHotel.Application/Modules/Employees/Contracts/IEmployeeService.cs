using DotnetHotel.Application.Common;

namespace DotnetHotel.Application.Modules.Employees;

public interface IEmployeeService
{
    Task<PagedResult<EmployeeDto>> ListAsync(int page, int pageSize, string? search, Guid? employeeTypeId, bool? isActive, CancellationToken cancellationToken);
    Task<EmployeeDto> GetAsync(Guid id, CancellationToken cancellationToken);
    Task<EmployeeDto> CreateAsync(CreateEmployeeRequest request, CancellationToken cancellationToken);
    Task<EmployeeDto> UpdateAsync(Guid id, UpdateEmployeeRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
