using YFM.Domain.Enums;

namespace YFM.Domain.Entities;

/// <summary>支持审核状态机的实体基类（新增→审核→启用/停用）</summary>
public abstract class AuditableEntity : BaseEntity
{
    public AuditStatus Status { get; set; } = AuditStatus.Draft;

    public void Audit()
    {
        if (Status != AuditStatus.Draft)
            throw new InvalidOperationException("只有草稿状态可以审核");
        Status = AuditStatus.Active;
    }

    public void Reject()
    {
        if (Status != AuditStatus.Active)
            throw new InvalidOperationException("只有已审核状态可以弃审");
        Status = AuditStatus.Draft;
    }

    public void Enable()
    {
        if (Status == AuditStatus.Draft)
            throw new InvalidOperationException("草稿状态不可直接启用，请先审核");
        Status = AuditStatus.Active;
    }

    public void Disable()
    {
        Status = AuditStatus.Inactive;
    }
}
