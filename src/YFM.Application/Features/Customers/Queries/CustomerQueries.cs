using MediatR;
using Microsoft.EntityFrameworkCore;
using YFM.Application.Common.Models;
using YFM.Application.Features.Customers.DTOs;
using YFM.Domain.Entities.Commerce;
using YFM.Domain.Enums;
using YFM.Domain.Interfaces.Repositories;

namespace YFM.Application.Features.Customers.Queries;

// ── 分页列表 ──────────────────────────────────────
public record GetCustomersPagedQuery(CustomerPageQry Qry) : IRequest<Result<PagedResult<CustomerDto>>>;

public class GetCustomersPagedHandler(IRepository<Customer> repo)
    : IRequestHandler<GetCustomersPagedQuery, Result<PagedResult<CustomerDto>>>
{
    public async Task<Result<PagedResult<CustomerDto>>> Handle(GetCustomersPagedQuery req, CancellationToken ct)
    {
        var q = req.Qry;
        var query = repo.AsQueryable();

        query = q.Status switch
        {
            "active"   => query.Where(x => x.Status == AuditStatus.Active),
            "inactive" => query.Where(x => x.Status == AuditStatus.Inactive),
            _          => query
        };

        if (!string.IsNullOrWhiteSpace(q.Code))
            query = query.Where(x => x.Code.Contains(q.Code));
        if (!string.IsNullOrWhiteSpace(q.Name))
            query = query.Where(x => x.Name.Contains(q.Name));
        if (!string.IsNullOrWhiteSpace(q.OrgCode))
            query = query.Where(x => x.OrgCode.Contains(q.OrgCode) || x.OrgName.Contains(q.OrgCode));
        if (!string.IsNullOrWhiteSpace(q.CreateName))
            query = query.Where(x => x.CreateName.Contains(q.CreateName));
        if (!string.IsNullOrWhiteSpace(q.UpdateName))
            query = query.Where(x => x.UpdateName.Contains(q.UpdateName));

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderBy(x => x.Code)
            .Skip((q.PageIndex - 1) * q.PageSize)
            .Take(q.PageSize)
            .Select(x => new CustomerDto
            {
                Id = x.Id,
                OrgCode = x.OrgCode,
                OrgName = x.OrgName,
                OrgDisplay = $"{x.OrgCode}({x.OrgName})",
                Code = x.Code,
                Name = x.Name,
                ContactName = x.ContactName,
                Phone = x.Phone,
                Address = x.Address,
                Remark = x.Remark,
                Status = x.Status,
                CreateAt = x.CreateAt,
                CreateBy = x.CreateBy,
                CreateName = x.CreateName,
                UpdateAt = x.UpdateAt,
                UpdateBy = x.UpdateBy,
                UpdateName = x.UpdateName,
            })
            .ToListAsync(ct);

        return Result<PagedResult<CustomerDto>>.Ok(
            PagedResult<CustomerDto>.Create(items, total, q.PageIndex, q.PageSize));
    }
}

// ── 单条 ──────────────────────────────────────────
public record GetCustomerByIdQuery(long Id) : IRequest<Result<CustomerDto>>;

public class GetCustomerByIdHandler(IRepository<Customer> repo)
    : IRequestHandler<GetCustomerByIdQuery, Result<CustomerDto>>
{
    public async Task<Result<CustomerDto>> Handle(GetCustomerByIdQuery req, CancellationToken ct)
    {
        var x = await repo.AsQueryable()
            .Where(c => c.Id == req.Id)
            .Select(c => new CustomerDto
            {
                Id = c.Id,
                OrgCode = c.OrgCode,
                OrgName = c.OrgName,
                OrgDisplay = $"{c.OrgCode}({c.OrgName})",
                Code = c.Code,
                Name = c.Name,
                ContactName = c.ContactName,
                Phone = c.Phone,
                Address = c.Address,
                Remark = c.Remark,
                Status = c.Status,
                CreateAt = c.CreateAt,
                CreateBy = c.CreateBy,
                CreateName = c.CreateName,
                UpdateAt = c.UpdateAt,
                UpdateBy = c.UpdateBy,
                UpdateName = c.UpdateName,
            })
            .FirstOrDefaultAsync(ct)
            ?? throw new KeyNotFoundException($"客户 {req.Id} 不存在");

        return Result<CustomerDto>.Ok(x);
    }
}
