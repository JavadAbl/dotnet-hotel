using DotnetHotel.Application.Common;

namespace DotnetHotel.Application.Modules.Employees;

public interface IEmployeeTypeService
{
    Task<PagedResult<EmployeeTypeDto>> ListAsync(int page, int pageSize, string? search, bool? isActive, CancellationToken cancellationToken);
    Task<EmployeeTypeDto> GetAsync(Guid id, CancellationToken cancellationToken);
    Task<EmployeeTypeDto> CreateAsync(CreateEmployeeTypeRequest request, CancellationToken cancellationToken);
    Task<EmployeeTypeDto> UpdateAsync(Guid id, UpdateEmployeeTypeRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
