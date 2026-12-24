namespace DotnetHotel.Domain.Modules.Employees;

public sealed class EmployeeType
{
    private EmployeeType() { }

    public EmployeeType(string name, string? description = null)
    {
        Id = Guid.NewGuid();
        Name = NormalizeName(name);
        Description = NormalizeDescription(description);
        IsActive = true;
        CreatedAtUtc = DateTimeOffset.UtcNow;
        UpdatedAtUtc = CreatedAtUtc;
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset UpdatedAtUtc { get; private set; }

    public void Update(string name, string? description, bool isActive)
    {
        Name = NormalizeName(name);
        Description = NormalizeDescription(description);
        IsActive = isActive;
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }

    private static string NormalizeName(string value)
    {
        var normalized = value?.Trim();
        if (string.IsNullOrWhiteSpace(normalized)) throw new ArgumentException("Employee type name is required.", nameof(value));
        if (normalized.Length > 200) throw new ArgumentException("Employee type name cannot exceed 200 characters.", nameof(value));
        return normalized;
    }

    private static string? NormalizeDescription(string? value)
    {
        var normalized = value?.Trim();
        return string.IsNullOrWhiteSpace(normalized) ? null : normalized;
    }
}

public sealed class EmployeeTypeAssignment
{
    private EmployeeTypeAssignment() { }
    public EmployeeTypeAssignment(Guid employeeId, Guid employeeTypeId)
    {
        EmployeeId = employeeId;
        EmployeeTypeId = employeeTypeId;
    }

    public Guid EmployeeId { get; private set; }
    public Guid EmployeeTypeId { get; private set; }
}
