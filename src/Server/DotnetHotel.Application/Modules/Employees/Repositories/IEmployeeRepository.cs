using DotnetHotel.Application.Common;
using DotnetHotel.Domain.Modules.Employees;

namespace DotnetHotel.Application.Modules.Employees;

public interface IEmployeeRepository
{
    Task<PagedResult<Employee>> ListAsync(int page, int pageSize, string? search, Guid? employeeTypeId, bool? isActive, CancellationToken cancellationToken);
    Task<Employee?> FindByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<string>> ListActiveEmployeeTypeNamesByIdentityUserIdAsync(string identityUserId, CancellationToken cancellationToken);
    Task<bool> AreActiveEmployeeTypesAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken);
    void Add(Employee employee);
    void Remove(Employee employee);
}
