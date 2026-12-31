using System.Security.Claims;
using DotnetHotel.Application.Modules.Housekeeping;
using DotnetHotel.Domain.Modules.Housekeeping;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DotnetHotel.Api.Controllers;

[ApiController]
[Authorize(Roles = "Admin,EmployeeType:Reception,EmployeeType:Room Cleaner")]
[Route("api/v1/housekeeping")]
public sealed class HousekeepingController(IHousekeepingService service) : ControllerBase
{
    [HttpGet("tasks")]
    public async Task<ActionResult<IReadOnlyList<HousekeepingTaskDto>>> ListTasks(CancellationToken cancellationToken)
        => Ok(await service.ListTasksAsync(CurrentUserId, IsManager, cancellationToken));

    [Authorize(Roles = "Admin,EmployeeType:Reception")]
    [HttpGet("cleaners")]
    public async Task<ActionResult<IReadOnlyList<HousekeepingCleanerDto>>> ListCleaners(CancellationToken cancellationToken)
        => Ok(await service.ListCleanersAsync(cancellationToken));

    [Authorize(Roles = "Admin,EmployeeType:Reception")]
    [HttpPost("tasks")]
    public async Task<ActionResult<HousekeepingTaskDto>> CreateTask(CreateHousekeepingTaskRequest request, CancellationToken cancellationToken)
        => Ok(await service.CreateCustomTaskAsync(request, CurrentUserId, cancellationToken));

    [HttpPut("tasks/{id:guid}/status")]
    public async Task<ActionResult<HousekeepingTaskDto>> SetStatus(Guid id, UpdateHousekeepingTaskStatusRequest request, CancellationToken cancellationToken)
        => Ok(await service.SetStatusAsync(id, request.Status, CurrentUserId, IsManager, cancellationToken));

    [Authorize(Roles = "Admin,EmployeeType:Reception")]
    [HttpPut("tasks/{id:guid}/assignment")]
    public async Task<ActionResult<HousekeepingTaskDto>> Assign(Guid id, AssignHousekeepingTaskRequest request, CancellationToken cancellationToken)
        => Ok(await service.AssignAsync(id, request.EmployeeId, cancellationToken));

    [Authorize(Roles = "Admin,EmployeeType:Reception")]
    [HttpPost("tasks/{id:guid}/reopen")]
    public async Task<ActionResult<HousekeepingTaskDto>> Reopen(Guid id, CancellationToken cancellationToken)
        => Ok(await service.ReopenAsync(id, cancellationToken));

    [HttpGet("push/public-key")]
    public ActionResult GetPushPublicKey() => Ok(new { publicKey = service.GetPushPublicKey() });

    [HttpPost("push/subscriptions")]
    public async Task<ActionResult> RegisterSubscription(WebPushSubscriptionRequest request, CancellationToken cancellationToken)
    {
        await service.RegisterPushSubscriptionAsync(CurrentUserId, request, cancellationToken);
        return NoContent();
    }

    [HttpPost("push/subscriptions/remove")]
    public async Task<ActionResult> RemoveSubscription(RemoveWebPushSubscriptionRequest request, CancellationToken cancellationToken)
    {
        await service.RemovePushSubscriptionAsync(CurrentUserId, request.Endpoint, cancellationToken);
        return NoContent();
    }

    private string CurrentUserId
        => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedAccessException("The authenticated user ID is missing.");

    private bool IsManager => User.IsInRole("Admin") || User.IsInRole("EmployeeType:Reception");
}
