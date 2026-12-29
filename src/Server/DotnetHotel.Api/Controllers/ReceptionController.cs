using DotnetHotel.Application.Modules.Reception;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DotnetHotel.Api.Controllers;

[ApiController]
[Authorize(Roles = "Admin,EmployeeType:Reception")]
public sealed class ReceptionController(IReceptionService service) : ControllerBase
{
    [HttpGet("api/v1/reception/situations")]
    public async Task<ActionResult<IReadOnlyList<ReceptionSituationDto>>> ListSituations(CancellationToken cancellationToken)
        => Ok(await service.ListSituationsAsync(cancellationToken));
}
