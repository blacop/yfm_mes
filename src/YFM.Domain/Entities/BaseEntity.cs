namespace YFM.Domain.Entities;

/// <summary>所有实体的基类，包含审计字段和软删除</summary>
public abstract class BaseEntity
{
    public long Id { get; set; }
    public string TenantCode { get; set; } = default!;
    public DateTime CreateAt { get; set; }
    public string CreateBy { get; set; } = default!;
    public string CreateName { get; set; } = default!;
    public DateTime UpdateAt { get; set; }
    public string UpdateBy { get; set; } = default!;
    public string UpdateName { get; set; } = default!;
    public bool IsDeleted { get; set; }
}
