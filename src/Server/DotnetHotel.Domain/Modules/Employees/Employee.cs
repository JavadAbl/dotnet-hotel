namespace DotnetHotel.Domain.Modules.Employees;

public sealed class Employee
{
    private readonly List<EmployeeTypeAssignment> _typeAssignments = [];
    private Employee() { }

    public Employee(string name, string email, DateOnly hireDate)
        : this(name, email, null, hireDate, null)
    {
    }

    public Employee(string name, string email, string? phone, DateOnly hireDate, string? notes, string? identityUserId = null)
    {
        Id = Guid.NewGuid();
        Name = NormalizeRequired(name, "Employee name", 200);
        Email = NormalizeEmail(email);
        Phone = Normalize(phone, 50);
        HireDate = hireDate;
        Notes = Normalize(notes, 4000);
        IdentityUserId = Normalize(identityUserId, 450);
        IsActive = true;
        CreatedAtUtc = DateTimeOffset.UtcNow;
        UpdatedAtUtc = CreatedAtUtc;
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string? Phone { get; private set; }
    public DateOnly HireDate { get; private set; }
    public bool IsActive { get; private set; }
    public string? Notes { get; private set; }
    public string? IdentityUserId { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset UpdatedAtUtc { get; private set; }
    public ICollection<EmployeeTypeAssignment> TypeAssignments => _typeAssignments;

    public void Update(string name, string email, string? phone, DateOnly hireDate, string? notes, string? identityUserId, bool isActive)
    {
        Name = NormalizeRequired(name, "Employee name", 200);
        Email = NormalizeEmail(email);
        Phone = Normalize(phone, 50);
        HireDate = hireDate;
        Notes = Normalize(notes, 4000);
        IdentityUserId = Normalize(identityUserId, 450);
        IsActive = isActive;
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }

    public void SetTypes(IEnumerable<Guid> typeIds)
    {
        var ids = typeIds.Distinct().ToHashSet();
        _typeAssignments.RemoveAll(item => !ids.Contains(item.EmployeeTypeId));
        foreach (var typeId in ids.Where(typeId => _typeAssignments.All(item => item.EmployeeTypeId != typeId)))
        {
            _typeAssignments.Add(new EmployeeTypeAssignment(Id, typeId));
        }
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }

    private static string NormalizeRequired(string value, string field, int maxLength)
    {
        var normalized = value?.Trim();
        if (string.IsNullOrWhiteSpace(normalized)) throw new ArgumentException($"{field} is required.", nameof(value));
        if (normalized.Length > maxLength) throw new ArgumentException($"{field} cannot exceed {maxLength} characters.", nameof(value));
        return normalized;
    }

    private static string NormalizeEmail(string value)
    {
        var email = NormalizeRequired(value, "Employee email", 320);
        if (!email.Contains('@', StringComparison.Ordinal)) throw new ArgumentException("A valid employee email is required.", nameof(value));
        return email;
    }

    private static string? Normalize(string? value, int maxLength)
    {
        var normalized = value?.Trim();
        if (string.IsNullOrWhiteSpace(normalized)) return null;
        if (normalized.Length > maxLength) throw new ArgumentException($"A value cannot exceed {maxLength} characters.", nameof(value));
        return normalized;
    }
}
