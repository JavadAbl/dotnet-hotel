using DotnetHotel.Application.Auth;
using DotnetHotel.Application.Common;
using DotnetHotel.Application.Modules.Employees;
using DotnetHotel.Domain.Modules.Employees;

namespace DotnetHotel.Application.Modules.Employees.Services;

public sealed class EmployeeService(
    IEmployeeRepository repository,
    IEmployeeTypeRepository employeeTypeRepository,
    IUnitOfWork unitOfWork,
    IUserAccountService? userAccountService = null) : IEmployeeService
{
    public async Task<PagedResult<EmployeeDto>> ListAsync(int page, int pageSize, string? search, Guid? employeeTypeId, bool? isActive, CancellationToken cancellationToken)
    {
        var result = await repository.ListAsync(page, pageSize, search, employeeTypeId, isActive, cancellationToken);
        return new PagedResult<EmployeeDto>(await ToDtosAsync(result.Items, cancellationToken), result.Page, result.PageSize, result.TotalCount);
    }

    public async Task<EmployeeDto> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var employee = await repository.FindByIdAsync(id, cancellationToken)
            ?? throw new ResourceNotFoundException("Employee", id);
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

        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var identityUserId = request.IdentityUserId;
            if (password is not null)
            {
                if (userAccountService is null)
                {
                    throw new InvalidOperationException("Employee login provisioning is not available.");
                }

                var user = await userAccountService.CreateAsync(request.Email.Trim(), password, cancellationToken);
                identityUserId = user.Id;
            }
            else if (!string.IsNullOrWhiteSpace(identityUserId) && userAccountService is not null && await userAccountService.FindByIdAsync(identityUserId, cancellationToken) is null)
            {
                throw new InvalidOperationException("The selected identity user does not exist.");
            }

            var employee = new Employee(request.Name, request.Email, request.Phone, request.HireDate, request.Notes, identityUserId);
            employee.SetTypes(typeIds);
            repository.Add(employee);
            await unitOfWork.SaveChangesAsync(cancellationToken);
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
        var employee = await repository.FindByIdAsync(id, cancellationToken)
            ?? throw new ResourceNotFoundException("Employee", id);
        var typeIds = request.EmployeeTypeIds?.Distinct().ToArray() ?? [];
        await EnsureTypesExist(typeIds, cancellationToken);
        employee.Update(request.Name, request.Email, request.Phone, request.HireDate, request.Notes, request.IdentityUserId, request.IsActive);
        employee.SetTypes(typeIds);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return (await ToDtosAsync([employee], cancellationToken))[0];
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var employee = await repository.FindByIdAsync(id, cancellationToken)
            ?? throw new ResourceNotFoundException("Employee", id);
        repository.Remove(employee);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureTypesExist(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        if (ids.Count > 0 && !await repository.AreActiveEmployeeTypesAsync(ids, cancellationToken))
        {
            throw new InvalidOperationException("One or more employee types do not exist or are inactive.");
        }
    }

    private async Task<List<EmployeeDto>> ToDtosAsync(IReadOnlyCollection<Employee> employees, CancellationToken cancellationToken)
    {
        var typeIds = employees
            .SelectMany(item => item.TypeAssignments)
            .Select(assignment => assignment.EmployeeTypeId)
            .Distinct()
            .ToArray();
        var types = (await employeeTypeRepository.GetByIdsAsync(typeIds, cancellationToken))
            .ToDictionary(item => item.Id);

        return employees.Select(item => new EmployeeDto(
            item.Id,
            item.Name,
            item.Email,
            item.Phone,
            item.HireDate,
            item.IsActive,
            item.Notes,
            item.IdentityUserId,
            item.TypeAssignments
                .Where(assignment => types.ContainsKey(assignment.EmployeeTypeId))
                .Select(assignment => types[assignment.EmployeeTypeId])
                .Select(EmployeeTypeService.ToDto)
                .OrderBy(type => type.Name)
                .ToList(),
            item.CreatedAtUtc,
            item.UpdatedAtUtc)).ToList();
    }
}
