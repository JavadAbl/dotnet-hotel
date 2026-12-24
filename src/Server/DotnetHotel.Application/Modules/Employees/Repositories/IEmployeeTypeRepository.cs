using DotnetHotel.Application.Common;
using DotnetHotel.Domain.Modules.Employees;

namespace DotnetHotel.Application.Modules.Employees;

public interface IEmployeeTypeRepository
{
    Task<PagedResult<EmployeeType>> ListAsync(int page, int pageSize, string? search, bool? isActive, CancellationToken cancellationToken);
    Task<EmployeeType?> FindByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<EmployeeType>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken);
    Task<bool> ExistsByNameAsync(string name, Guid? excludingId, CancellationToken cancellationToken);
    Task<bool> HasAssignmentsAsync(Guid id, CancellationToken cancellationToken);
    void Add(EmployeeType employeeType);
    void Remove(EmployeeType employeeType);
}
