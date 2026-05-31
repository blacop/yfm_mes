namespace YFM.Domain.Entities.Commerce;

/// <summary>客户实体</summary>
public class Customer : AuditableEntity
{
    public string OrgCode { get; set; } = default!;
    public string OrgName { get; set; } = default!;
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? ContactName { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? Remark { get; set; }
}
