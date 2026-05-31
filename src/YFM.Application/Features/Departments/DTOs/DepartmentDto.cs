using YFM.Domain.Enums;

namespace YFM.Application.Features.Departments.DTOs;

public class DepartmentDto
{
    public long Id { get; set; }
    public string OrgCode { get; set; } = default!;
    public string OrgName { get; set; } = default!;
    public string OrgDisplay => $"{OrgCode}({OrgName})";
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? AltName { get; set; }
    public bool IsLeaf { get; set; }
    public long? ParentId { get; set; }
    public string? ParentName { get; set; }
    public AuditStatus Status { get; set; }
    public DateTime CreateAt { get; set; }
}

public class DepartmentTreeNodeDto
{
    public long Id { get; set; }
    public string Label { get; set; } = default!;  // "BM000022(仓储部)"
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public AuditStatus Status { get; set; }
    public List<DepartmentTreeNodeDto> Children { get; set; } = [];
}

public class DepartmentFormDto
{
    public string OrgCode { get; set; } = default!;
    public string OrgName { get; set; } = default!;
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? AltName { get; set; }
    public long? ParentId { get; set; }
    public bool IsLeaf { get; set; }
    public int SortOrder { get; set; }
}

public class DepartmentPageQry
{
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 50;
    public string? Status { get; set; }   // "active" | "inactive" | "all"
    public string? Keyword { get; set; }
    public long? ParentId { get; set; }
}
