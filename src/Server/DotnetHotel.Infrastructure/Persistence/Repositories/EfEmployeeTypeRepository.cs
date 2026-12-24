using DotnetHotel.Application.Common;
using DotnetHotel.Application.Modules.Employees;
using DotnetHotel.Domain.Modules.Employees;
using Microsoft.EntityFrameworkCore;

namespace DotnetHotel.Infrastructure.Persistence.Repositories;

public sealed class EfEmployeeTypeRepository(AppDbContext db) : IEmployeeTypeRepository
{
    public async Task<PagedResult<EmployeeType>> ListAsync(int page, int pageSize, string? search, bool? isActive, CancellationToken cancellationToken)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var query = db.EmployeeTypes.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(item => EF.Functions.ILike(item.Name, $"%{search.Trim()}%"));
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
        return new PagedResult<EmployeeType>(items, page, pageSize, totalCount);
    }

    public Task<EmployeeType?> FindByIdAsync(Guid id, CancellationToken cancellationToken)
        => db.EmployeeTypes.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

    public async Task<IReadOnlyList<EmployeeType>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
        => await db.EmployeeTypes.AsNoTracking().Where(item => ids.Contains(item.Id)).ToListAsync(cancellationToken);

    public Task<bool> ExistsByNameAsync(string name, Guid? excludingId, CancellationToken cancellationToken)
    {
        var normalizedName = name.ToLower();
        return db.EmployeeTypes.AnyAsync(item => item.Name.ToLower() == normalizedName
            && (!excludingId.HasValue || item.Id != excludingId.Value), cancellationToken);
    }

    public Task<bool> HasAssignmentsAsync(Guid id, CancellationToken cancellationToken)
        => db.EmployeeTypeAssignments.AnyAsync(item => item.EmployeeTypeId == id, cancellationToken);

    public void Add(EmployeeType employeeType) => db.EmployeeTypes.Add(employeeType);

    public void Remove(EmployeeType employeeType) => db.EmployeeTypes.Remove(employeeType);
}
