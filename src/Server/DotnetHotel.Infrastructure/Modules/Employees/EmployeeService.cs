using DotnetHotel.Application.Common;
using DotnetHotel.Application.Modules.Employees;
using DotnetHotel.Domain.Modules.Employees;
using DotnetHotel.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DotnetHotel.Infrastructure.Modules.Employees;

public sealed class EmployeeTypeService(AppDbContext db) : IEmployeeTypeService
{
    public async Task<PagedResult<EmployeeTypeDto>> ListAsync(int page, int pageSize, string? search, bool? isActive, CancellationToken cancellationToken)
    {
        page = Math.Max(page, 1); pageSize = Math.Clamp(pageSize, 1, 100);
        var query = db.EmployeeTypes.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search)) query = query.Where(item => EF.Functions.ILike(item.Name, $"%{search.Trim()}%"));
        if (isActive.HasValue) query = query.Where(item => item.IsActive == isActive.Value);
        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query.OrderBy(item => item.Name).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return new PagedResult<EmployeeTypeDto>(items.Select(ToDto).ToList(), page, pageSize, totalCount);
    }

    public async Task<EmployeeTypeDto> GetAsync(Guid id, CancellationToken cancellationToken)
        => ToDto(await db.EmployeeTypes.AsNoTracking().SingleOrDefaultAsync(item => item.Id == id, cancellationToken) ?? throw new ResourceNotFoundException("Employee type", id));

    public async Task<EmployeeTypeDto> CreateAsync(CreateEmployeeTypeRequest request, CancellationToken cancellationToken)
    {
        var name = request.Name?.Trim() ?? string.Empty;
        if (await db.EmployeeTypes.AnyAsync(item => item.Name.ToLower() == name.ToLower(), cancellationToken)) throw new InvalidOperationException("An employee type with this name already exists.");
        var type = new EmployeeType(name, request.Description);
        db.EmployeeTypes.Add(type);
        await db.SaveChangesAsync(cancellationToken);
        return ToDto(type);
    }

    public async Task<EmployeeTypeDto> UpdateAsync(Guid id, UpdateEmployeeTypeRequest request, CancellationToken cancellationToken)
    {
        var type = await db.EmployeeTypes.SingleOrDefaultAsync(item => item.Id == id, cancellationToken) ?? throw new ResourceNotFoundException("Employee type", id);
        var name = request.Name?.Trim() ?? string.Empty;
        if (await db.EmployeeTypes.AnyAsync(item => item.Id != id && item.Name.ToLower() == name.ToLower(), cancellationToken)) throw new InvalidOperationException("An employee type with this name already exists.");
        type.Update(name, request.Description, request.IsActive);
        await db.SaveChangesAsync(cancellationToken);
        return ToDto(type);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var type = await db.EmployeeTypes.SingleOrDefaultAsync(item => item.Id == id, cancellationToken) ?? throw new ResourceNotFoundException("Employee type", id);
        if (await db.EmployeeTypeAssignments.AnyAsync(item => item.EmployeeTypeId == id, cancellationToken)) throw new InvalidOperationException("Employee types assigned to employees cannot be deleted. Deactivate the type instead.");
        db.EmployeeTypes.Remove(type);
        await db.SaveChangesAsync(cancellationToken);
    }

    internal static EmployeeTypeDto ToDto(EmployeeType item) => new(item.Id, item.Name, item.Description, item.IsActive, item.CreatedAtUtc, item.UpdatedAtUtc);
}

public sealed class EmployeeService(AppDbContext db, UserManager<IdentityUser>? userManager = null) : IEmployeeService
{
    public async Task<PagedResult<EmployeeDto>> ListAsync(int page, int pageSize, string? search, Guid? employeeTypeId, bool? isActive, CancellationToken cancellationToken)
    {
        page = Math.Max(page, 1); pageSize = Math.Clamp(pageSize, 1, 100);
        var query = db.Employees.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search.Trim()}%";
            query = query.Where(item => EF.Functions.ILike(item.Name, pattern) || EF.Functions.ILike(item.Email, pattern) || (item.Phone != null && EF.Functions.ILike(item.Phone, pattern)));
        }
        if (employeeTypeId.HasValue) query = query.Where(item => item.TypeAssignments.Any(assignment => assignment.EmployeeTypeId == employeeTypeId.Value));
        if (isActive.HasValue) query = query.Where(item => item.IsActive == isActive.Value);
        var totalCount = await query.CountAsync(cancellationToken);
        var employees = await query.OrderBy(item => item.Name).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return new PagedResult<EmployeeDto>(await ToDtosAsync(employees, cancellationToken), page, pageSize, totalCount);
    }

    public async Task<EmployeeDto> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var employee = await db.Employees.AsNoTracking().SingleOrDefaultAsync(item => item.Id == id, cancellationToken) ?? throw new ResourceNotFoundException("Employee", id);
        return (await ToDtosAsync([employee], cancellationToken))[0];
    }

    public async Task<EmployeeDto> CreateAsync(CreateEmployeeRequest request, CancellationToken cancellationToken)
    {
        var typeIds = request.EmployeeTypeIds?.Distinct().ToArray() ?? [];
        await EnsureTypesExist(typeIds, cancellationToken);
        var password = string.IsNullOrWhiteSpace(request.Password) ? null : request.Password;
        if (password is not null && !string.IsNullOrWhiteSpace(request.IdentityUserId))
        {
            throw new InvalidOperationException("A new employee login cannot be combined with an existing identity user.");
        }

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var identityUserId = request.IdentityUserId;
            if (password is not null)
            {
                if (userManager is null)
                {
                    throw new InvalidOperationException("Employee login provisioning is not available.");
                }

                var user = new IdentityUser
                {
                    UserName = request.Email.Trim(),
                    Email = request.Email.Trim(),
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(string.Join(" ", result.Errors.Select(error => error.Description)));
                }

                identityUserId = user.Id;
            }
            else if (!string.IsNullOrWhiteSpace(identityUserId) && userManager is not null && await userManager.FindByIdAsync(identityUserId) is null)
            {
                throw new InvalidOperationException("The selected identity user does not exist.");
            }

            var employee = new Employee(request.Name, request.Email, request.Phone, request.HireDate, request.Notes, identityUserId);
            employee.SetTypes(typeIds);
            db.Employees.Add(employee);
            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return (await ToDtosAsync([employee], cancellationToken))[0];
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<EmployeeDto> UpdateAsync(Guid id, UpdateEmployeeRequest request, CancellationToken cancellationToken)
    {
        var employee = await db.Employees.SingleOrDefaultAsync(item => item.Id == id, cancellationToken) ?? throw new ResourceNotFoundException("Employee", id);
        var typeIds = request.EmployeeTypeIds?.Distinct().ToArray() ?? [];
        await EnsureTypesExist(typeIds, cancellationToken);
        employee.Update(request.Name, request.Email, request.Phone, request.HireDate, request.Notes, request.IdentityUserId, request.IsActive);
        employee.SetTypes(typeIds);
        await db.SaveChangesAsync(cancellationToken);
        return (await ToDtosAsync([employee], cancellationToken))[0];
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var employee = await db.Employees.SingleOrDefaultAsync(item => item.Id == id, cancellationToken) ?? throw new ResourceNotFoundException("Employee", id);
        db.Employees.Remove(employee);
        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureTypesExist(IEnumerable<Guid> ids, CancellationToken cancellationToken)
    {
        var requested = ids.ToArray();
        var actual = await db.EmployeeTypes.Where(item => requested.Contains(item.Id) && item.IsActive).Select(item => item.Id).ToListAsync(cancellationToken);
        if (actual.Count != requested.Distinct().Count()) throw new InvalidOperationException("One or more employee types do not exist or are inactive.");
    }

    private async Task<List<EmployeeDto>> ToDtosAsync(IReadOnlyCollection<Employee> employees, CancellationToken cancellationToken)
    {
        var ids = employees.Select(item => item.Id).ToArray();
        var assignments = await db.EmployeeTypeAssignments.AsNoTracking().Where(item => ids.Contains(item.EmployeeId)).ToListAsync(cancellationToken);
        var typeIds = assignments.Select(item => item.EmployeeTypeId).Distinct().ToArray();
        var types = await db.EmployeeTypes.AsNoTracking().Where(item => typeIds.Contains(item.Id)).ToDictionaryAsync(item => item.Id, cancellationToken);
        return employees.Select(item => new EmployeeDto(item.Id, item.Name, item.Email, item.Phone, item.HireDate, item.IsActive, item.Notes, item.IdentityUserId,
            assignments.Where(assignment => assignment.EmployeeId == item.Id).Select(assignment => types[assignment.EmployeeTypeId]).Select(EmployeeTypeService.ToDto).OrderBy(type => type.Name).ToList(), item.CreatedAtUtc, item.UpdatedAtUtc)).ToList();
    }
}
