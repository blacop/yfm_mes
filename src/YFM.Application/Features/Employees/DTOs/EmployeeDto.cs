using YFM.Domain.Enums;

namespace YFM.Application.Features.Employees.DTOs;

public class EmployeeDto
{
    public long Id { get; set; }
    public string OrgCode { get; set; } = default!;
    public string OrgDisplay { get; set; } = default!;
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? Gender { get; set; }
    public long DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public string? EmploymentType { get; set; }
    public string? Phone { get; set; }
    public AuditStatus Status { get; set; }
    public DateTime CreateAt { get; set; }
}

public class EmployeeFormDto
{
    public string OrgCode { get; set; } = default!;
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? Gender { get; set; }
    public long DepartmentId { get; set; }
    public string? EmploymentType { get; set; }
    public string? Phone { get; set; }
}

public class EmployeePageQry
{
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 50;
    public string? Status { get; set; }
    public string? Keyword { get; set; }
    public long? DepartmentId { get; set; }
}
