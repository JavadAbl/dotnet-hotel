using DotnetHotel.Application.Auth;
using DotnetHotel.Application.Common;
using DotnetHotel.Application.Modules.Employees;
using DotnetHotel.Infrastructure.Auth;
using DotnetHotel.Infrastructure.Persistence;
using DotnetHotel.Infrastructure.Persistence.Repositories;
using Microsoft.AspNetCore.Identity;

namespace DotnetHotel.Infrastructure.Modules.Employees;

public sealed class EmployeeTypeService : IEmployeeTypeService
{
    private readonly IEmployeeTypeService inner;

    public EmployeeTypeService(AppDbContext db)
        : this(new EfEmployeeTypeRepository(db), new EfUnitOfWork(db))
    {
    }

    public EmployeeTypeService(IEmployeeTypeRepository repository, IUnitOfWork unitOfWork)
        => inner = new DotnetHotel.Application.Modules.Employees.Services.EmployeeTypeService(repository, unitOfWork);

    public Task<PagedResult<EmployeeTypeDto>> ListAsync(int page, int pageSize, string? search, bool? isActive, CancellationToken cancellationToken)
        => inner.ListAsync(page, pageSize, search, isActive, cancellationToken);

    public Task<EmployeeTypeDto> GetAsync(Guid id, CancellationToken cancellationToken)
        => inner.GetAsync(id, cancellationToken);

    public Task<EmployeeTypeDto> CreateAsync(CreateEmployeeTypeRequest request, CancellationToken cancellationToken)
        => inner.CreateAsync(request, cancellationToken);

    public Task<EmployeeTypeDto> UpdateAsync(Guid id, UpdateEmployeeTypeRequest request, CancellationToken cancellationToken)
        => inner.UpdateAsync(id, request, cancellationToken);

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken)
        => inner.DeleteAsync(id, cancellationToken);
}

public sealed class EmployeeService : IEmployeeService
{
    private readonly IEmployeeService inner;

    public EmployeeService(AppDbContext db, UserManager<IdentityUser>? userManager = null)
        : this(
            new EfEmployeeRepository(db),
            new EfEmployeeTypeRepository(db),
            new EfUnitOfWork(db),
            userManager is null ? null : new IdentityUserAccountService(userManager))
    {
    }

    public EmployeeService(
        IEmployeeRepository repository,
        IEmployeeTypeRepository employeeTypeRepository,
        IUnitOfWork unitOfWork,
        IUserAccountService? userAccountService = null)
        => inner = new DotnetHotel.Application.Modules.Employees.Services.EmployeeService(repository, employeeTypeRepository, unitOfWork, userAccountService);

    public Task<PagedResult<EmployeeDto>> ListAsync(int page, int pageSize, string? search, Guid? employeeTypeId, bool? isActive, CancellationToken cancellationToken)
        => inner.ListAsync(page, pageSize, search, employeeTypeId, isActive, cancellationToken);

    public Task<EmployeeDto> GetAsync(Guid id, CancellationToken cancellationToken)
        => inner.GetAsync(id, cancellationToken);

    public Task<EmployeeDto> CreateAsync(CreateEmployeeRequest request, CancellationToken cancellationToken)
        => inner.CreateAsync(request, cancellationToken);

    public Task<EmployeeDto> UpdateAsync(Guid id, UpdateEmployeeRequest request, CancellationToken cancellationToken)
        => inner.UpdateAsync(id, request, cancellationToken);

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken)
        => inner.DeleteAsync(id, cancellationToken);
}
