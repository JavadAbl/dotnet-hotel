using DotnetHotel.Application.Common;
using DotnetHotel.Application.Modules.Employees;
using DotnetHotel.Domain.Modules.Employees;

namespace DotnetHotel.Application.Modules.Employees.Services;

public sealed class EmployeeTypeService(IEmployeeTypeRepository repository, IUnitOfWork unitOfWork) : IEmployeeTypeService
{
    public async Task<PagedResult<EmployeeTypeDto>> ListAsync(int page, int pageSize, string? search, bool? isActive, CancellationToken cancellationToken)
    {
        var result = await repository.ListAsync(page, pageSize, search, isActive, cancellationToken);
        return new PagedResult<EmployeeTypeDto>(result.Items.Select(ToDto).ToList(), result.Page, result.PageSize, result.TotalCount);
    }

    public async Task<EmployeeTypeDto> GetAsync(Guid id, CancellationToken cancellationToken)
        => ToDto(await repository.FindByIdAsync(id, cancellationToken)
            ?? throw new ResourceNotFoundException("Employee type", id));

    public async Task<EmployeeTypeDto> CreateAsync(CreateEmployeeTypeRequest request, CancellationToken cancellationToken)
    {
        var name = request.Name?.Trim() ?? string.Empty;
        if (await repository.ExistsByNameAsync(name, null, cancellationToken))
        {
            throw new InvalidOperationException("An employee type with this name already exists.");
        }

        var type = new EmployeeType(name, request.Description);
        repository.Add(type);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToDto(type);
    }

    public async Task<EmployeeTypeDto> UpdateAsync(Guid id, UpdateEmployeeTypeRequest request, CancellationToken cancellationToken)
    {
        var type = await repository.FindByIdAsync(id, cancellationToken)
            ?? throw new ResourceNotFoundException("Employee type", id);
        var name = request.Name?.Trim() ?? string.Empty;
        if (await repository.ExistsByNameAsync(name, id, cancellationToken))
        {
            throw new InvalidOperationException("An employee type with this name already exists.");
        }

        type.Update(name, request.Description, request.IsActive);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToDto(type);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var type = await repository.FindByIdAsync(id, cancellationToken)
            ?? throw new ResourceNotFoundException("Employee type", id);
        if (await repository.HasAssignmentsAsync(id, cancellationToken))
        {
            throw new InvalidOperationException("Employee types assigned to employees cannot be deleted. Deactivate the type instead.");
        }

        repository.Remove(type);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    internal static EmployeeTypeDto ToDto(EmployeeType item) => new(item.Id, item.Name, item.Description, item.IsActive, item.CreatedAtUtc, item.UpdatedAtUtc);
}
