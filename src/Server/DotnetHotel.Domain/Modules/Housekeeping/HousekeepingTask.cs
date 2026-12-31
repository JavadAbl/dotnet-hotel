using DotnetHotel.Domain.Modules.Employees;
using DotnetHotel.Domain.Modules.Rooms;

namespace DotnetHotel.Domain.Modules.Housekeeping;

public sealed class HousekeepingTask
{
    private HousekeepingTask() { }

    public HousekeepingTask(
        HousekeepingTaskType type,
        string description,
        Guid? roomId,
        Guid? reservationId,
        Guid? assignedEmployeeId,
        bool assignedByRoundRobin,
        string? createdByUserId = null)
    {
        Id = Guid.NewGuid();
        Type = type;
        Description = NormalizeDescription(description);
        RoomId = roomId;
        ReservationId = reservationId;
        AssignedEmployeeId = assignedEmployeeId;
        AssignedByRoundRobin = assignedByRoundRobin;
        CreatedByUserId = NormalizeUserId(createdByUserId);
        Status = HousekeepingTaskStatus.Pending;
        CreatedAtUtc = DateTimeOffset.UtcNow;
        UpdatedAtUtc = CreatedAtUtc;
    }

    public Guid Id { get; private set; }
    public HousekeepingTaskType Type { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public Guid? RoomId { get; private set; }
    public Guid? ReservationId { get; private set; }
    public Guid? AssignedEmployeeId { get; private set; }
    public bool AssignedByRoundRobin { get; private set; }
    public HousekeepingTaskStatus Status { get; private set; }
    public bool IsUrgent { get; private set; }
    public string? CreatedByUserId { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset UpdatedAtUtc { get; private set; }
    public Room? Room { get; private set; }
    public Employee? AssignedEmployee { get; private set; }

    public void SetStatus(HousekeepingTaskStatus status)
    {
        Status = status;
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }

    public void Assign(Guid? employeeId, bool assignedByRoundRobin = false)
    {
        AssignedEmployeeId = employeeId;
        AssignedByRoundRobin = employeeId.HasValue && assignedByRoundRobin;
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }

    public bool MarkUrgent()
    {
        if (Status == HousekeepingTaskStatus.Done || IsUrgent)
        {
            return false;
        }

        IsUrgent = true;
        UpdatedAtUtc = DateTimeOffset.UtcNow;
        return true;
    }

    public void Reopen()
    {
        if (Status != HousekeepingTaskStatus.Done)
        {
            throw new InvalidOperationException("Only completed tasks can be reopened.");
        }

        Status = HousekeepingTaskStatus.Pending;
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }

    private static string NormalizeDescription(string value)
    {
        var normalized = value?.Trim();
        if (string.IsNullOrWhiteSpace(normalized)) throw new ArgumentException("Task description is required.", nameof(value));
        if (normalized.Length > 4000) throw new ArgumentException("Task description cannot exceed 4000 characters.", nameof(value));
        return normalized;
    }

    private static string? NormalizeUserId(string? value)
    {
        var normalized = value?.Trim();
        if (string.IsNullOrWhiteSpace(normalized)) return null;
        if (normalized.Length > 450) throw new ArgumentException("User ID cannot exceed 450 characters.", nameof(value));
        return normalized;
    }
}
