namespace YFM.Domain.Enums;

/// <summary>审核状态（新增→审核→启用/停用）</summary>
public enum AuditStatus
{
    Draft = 0,      // 草稿（新增未审）
    Active = 1,     // 启用
    Inactive = 2,   // 停用
}
