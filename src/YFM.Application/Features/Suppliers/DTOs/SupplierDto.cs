using YFM.Domain.Enums;

namespace YFM.Application.Features.Suppliers.DTOs;

public class SupplierDto
{
    public long Id { get; set; }
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? ContactName { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? Remark { get; set; }
    public AuditStatus Status { get; set; }
    public bool IsAudited => Status == AuditStatus.Active;
    public DateTime? AuditedAt { get; set; }
    public DateTime CreateAt { get; set; }
    public string CreateBy { get; set; } = default!;
    public string CreateName { get; set; } = default!;
    public DateTime UpdateAt { get; set; }
    public string UpdateBy { get; set; } = default!;
    public string UpdateName { get; set; } = default!;
}

public class SupplierFormDto
{
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? ContactName { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? Remark { get; set; }
}

public class SupplierPageQry
{
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 50;
    public string? Status { get; set; }
    public string? Code { get; set; }
    public string? Name { get; set; }
    public string? CreateName { get; set; }
    public string? UpdateName { get; set; }
}
