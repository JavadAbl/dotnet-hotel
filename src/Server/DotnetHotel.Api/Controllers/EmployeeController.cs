using DotnetHotel.Application.Modules.Employees;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DotnetHotel.Api.Controllers;

[ApiController]
[Authorize]
public sealed class EmployeeTypeController(IEmployeeTypeService service) : ControllerBase
{
    [HttpGet("api/v1/employee-types")]
    public async Task<ActionResult> List([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] string? search = null, [FromQuery] bool? isActive = null, CancellationToken cancellationToken = default) => Ok(await service.ListAsync(page, pageSize, search, isActive, cancellationToken));
    [HttpGet("api/v1/employee-types/{id:guid}")]
    public async Task<ActionResult<EmployeeTypeDto>> Get(Guid id, CancellationToken cancellationToken) => Ok(await service.GetAsync(id, cancellationToken));
    [HttpPost("api/v1/employee-types")]
    public async Task<ActionResult<EmployeeTypeDto>> Create(CreateEmployeeTypeRequest request, CancellationToken cancellationToken) { var type = await service.CreateAsync(request, cancellationToken); return CreatedAtAction(nameof(Get), new { id = type.Id }, type); }
    [HttpPut("api/v1/employee-types/{id:guid}")]
    public async Task<ActionResult<EmployeeTypeDto>> Update(Guid id, UpdateEmployeeTypeRequest request, CancellationToken cancellationToken) => Ok(await service.UpdateAsync(id, request, cancellationToken));
    [HttpDelete("api/v1/employee-types/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken) { await service.DeleteAsync(id, cancellationToken); return NoContent(); }
}

[ApiController]
[Authorize]
public sealed class EmployeeController(IEmployeeService service) : ControllerBase
{
    [HttpGet("api/v1/employees")]
    public async Task<ActionResult> List([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] string? search = null, [FromQuery] Guid? employeeTypeId = null, [FromQuery] bool? isActive = null, CancellationToken cancellationToken = default) => Ok(await service.ListAsync(page, pageSize, search, employeeTypeId, isActive, cancellationToken));
    [HttpGet("api/v1/employees/{id:guid}")]
    public async Task<ActionResult<EmployeeDto>> Get(Guid id, CancellationToken cancellationToken) => Ok(await service.GetAsync(id, cancellationToken));
    [HttpPost("api/v1/employees")]
    public async Task<ActionResult<EmployeeDto>> Create(CreateEmployeeRequest request, CancellationToken cancellationToken) { var employee = await service.CreateAsync(request, cancellationToken); return CreatedAtAction(nameof(Get), new { id = employee.Id }, employee); }
    [HttpPut("api/v1/employees/{id:guid}")]
    public async Task<ActionResult<EmployeeDto>> Update(Guid id, UpdateEmployeeRequest request, CancellationToken cancellationToken) => Ok(await service.UpdateAsync(id, request, cancellationToken));
    [HttpDelete("api/v1/employees/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken) { await service.DeleteAsync(id, cancellationToken); return NoContent(); }
}
