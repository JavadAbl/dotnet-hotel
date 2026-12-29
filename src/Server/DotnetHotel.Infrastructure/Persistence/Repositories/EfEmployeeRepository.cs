using DotnetHotel.Application.Common;
using DotnetHotel.Application.Modules.Employees;
using DotnetHotel.Domain.Modules.Employees;
using Microsoft.EntityFrameworkCore;

namespace DotnetHotel.Infrastructure.Persistence.Repositories;

public sealed class EfEmployeeRepository(AppDbContext db) : IEmployeeRepository
{
    public async Task<PagedResult<Employee>> ListAsync(int page, int pageSize, string? search, Guid? employeeTypeId, bool? isActive, CancellationToken cancellationToken)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var query = db.Employees.AsNoTracking().Include(item => item.TypeAssignments).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search.Trim()}%";
            query = query.Where(item => EF.Functions.ILike(item.Name, pattern)
                || EF.Functions.ILike(item.Email, pattern)
                || (item.Phone != null && EF.Functions.ILike(item.Phone, pattern)));
        }

        if (employeeTypeId.HasValue)
        {
            query = query.Where(item => item.TypeAssignments.Any(assignment => assignment.EmployeeTypeId == employeeTypeId.Value));
        }

        if (isActive.HasValue)
        {
            query = query.Where(item => item.IsActive == isActive.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query.OrderBy(item => item.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        return new PagedResult<Employee>(items, page, pageSize, totalCount);
    }

    public Task<Employee?> FindByIdAsync(Guid id, CancellationToken cancellationToken)
        => db.Employees.Include(item => item.TypeAssignments).SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

    public async Task<IReadOnlyList<string>> ListActiveEmployeeTypeNamesByIdentityUserIdAsync(string identityUserId, CancellationToken cancellationToken)
        => await (from employee in db.Employees.AsNoTracking()
                  where employee.IdentityUserId == identityUserId && employee.IsActive
                  from assignment in employee.TypeAssignments
                  join employeeType in db.EmployeeTypes.AsNoTracking() on assignment.EmployeeTypeId equals employeeType.Id
                  where employeeType.IsActive
                  orderby employeeType.Name
                  select employeeType.Name)
            .Distinct()
            .ToListAsync(cancellationToken);

    public async Task<bool> AreActiveEmployeeTypesAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        var requested = ids.Distinct().ToArray();
        if (requested.Length == 0)
        {
            return true;
        }

        var activeCount = await db.EmployeeTypes.CountAsync(item => requested.Contains(item.Id) && item.IsActive, cancellationToken);
        return activeCount == requested.Length;
    }

    public void Add(Employee employee) => db.Employees.Add(employee);

    public void Remove(Employee employee) => db.Employees.Remove(employee);
}
