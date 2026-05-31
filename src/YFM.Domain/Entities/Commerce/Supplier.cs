namespace YFM.Domain.Entities.Commerce;

/// <summary>供应商实体</summary>
public class Supplier : AuditableEntity
{
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    /// <summary>审核时间（审核动作发生时记录）</summary>
    public DateTime? AuditedAt { get; set; }
    public string? ContactName { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? Remark { get; set; }

    public new void Audit()
    {
        base.Audit();
        AuditedAt = DateTime.UtcNow;
    }
}
