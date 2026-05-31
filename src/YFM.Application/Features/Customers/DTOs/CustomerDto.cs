using YFM.Domain.Enums;

namespace YFM.Application.Features.Customers.DTOs;

public class CustomerDto
{
    public long Id { get; set; }
    public string OrgCode { get; set; } = default!;
    public string OrgName { get; set; } = default!;
    public string OrgDisplay { get; set; } = default!;
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? ContactName { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? Remark { get; set; }
    public AuditStatus Status { get; set; }
    public DateTime CreateAt { get; set; }
    public string CreateBy { get; set; } = default!;
    public string CreateName { get; set; } = default!;
    public DateTime UpdateAt { get; set; }
    public string UpdateBy { get; set; } = default!;
    public string UpdateName { get; set; } = default!;
}

public class CustomerFormDto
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

public class CustomerPageQry
{
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 50;
    public string? Status { get; set; }
    public string? Code { get; set; }
    public string? Name { get; set; }
    public string? OrgCode { get; set; }
    public string? CreateName { get; set; }
    public string? UpdateName { get; set; }
}
