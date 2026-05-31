namespace YFM.Domain.Entities.Organization;

/// <summary>员工实体</summary>
public class Employee : AuditableEntity
{
    public string OrgCode { get; set; } = default!;
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? Gender { get; set; }
    public long DepartmentId { get; set; }
    public string? EmploymentType { get; set; }
    public string? Phone { get; set; }
    public string? Avatar { get; set; }

    public Department? Department { get; set; }
}
