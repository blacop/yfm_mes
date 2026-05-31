namespace YFM.Domain.Entities.Organization;

/// <summary>部门实体（支持树形结构）</summary>
public class Department : AuditableEntity
{
    public string OrgCode { get; set; } = default!;
    public string OrgName { get; set; } = default!;
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? AltName { get; set; }
    public long? ParentId { get; set; }
    public bool IsLeaf { get; set; }
    public int SortOrder { get; set; }

    public Department? Parent { get; set; }
    public ICollection<Department> Children { get; set; } = [];
}
