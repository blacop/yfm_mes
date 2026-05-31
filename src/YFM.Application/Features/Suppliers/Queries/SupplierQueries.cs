using MediatR;
using Microsoft.EntityFrameworkCore;
using YFM.Application.Common.Models;
using YFM.Application.Features.Suppliers.DTOs;
using YFM.Domain.Entities.Commerce;
using YFM.Domain.Enums;
using YFM.Domain.Interfaces.Repositories;

namespace YFM.Application.Features.Suppliers.Queries;

public record GetSuppliersPagedQuery(SupplierPageQry Qry) : IRequest<Result<PagedResult<SupplierDto>>>;

public class GetSuppliersPagedHandler(IRepository<Supplier> repo)
    : IRequestHandler<GetSuppliersPagedQuery, Result<PagedResult<SupplierDto>>>
{
    public async Task<Result<PagedResult<SupplierDto>>> Handle(GetSuppliersPagedQuery req, CancellationToken ct)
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
        if (!string.IsNullOrWhiteSpace(q.CreateName))
            query = query.Where(x => x.CreateName.Contains(q.CreateName));
        if (!string.IsNullOrWhiteSpace(q.UpdateName))
            query = query.Where(x => x.UpdateName.Contains(q.UpdateName));

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderBy(x => x.Code)
            .Skip((q.PageIndex - 1) * q.PageSize)
            .Take(q.PageSize)
            .Select(x => new SupplierDto
            {
                Id = x.Id,
                Code = x.Code, Name = x.Name,
                ContactName = x.ContactName, Phone = x.Phone,
                Address = x.Address, Remark = x.Remark,
                Status = x.Status,
                AuditedAt = x.AuditedAt,
                CreateAt = x.CreateAt, CreateBy = x.CreateBy, CreateName = x.CreateName,
                UpdateAt = x.UpdateAt, UpdateBy = x.UpdateBy, UpdateName = x.UpdateName,
            })
            .ToListAsync(ct);

        return Result<PagedResult<SupplierDto>>.Ok(
            PagedResult<SupplierDto>.Create(items, total, q.PageIndex, q.PageSize));
    }
}

public record GetSupplierByIdQuery(long Id) : IRequest<Result<SupplierDto>>;

public class GetSupplierByIdHandler(IRepository<Supplier> repo)
    : IRequestHandler<GetSupplierByIdQuery, Result<SupplierDto>>
{
    public async Task<Result<SupplierDto>> Handle(GetSupplierByIdQuery req, CancellationToken ct)
    {
        var x = await repo.AsQueryable()
            .Where(s => s.Id == req.Id)
            .Select(s => new SupplierDto
            {
                Id = s.Id, Code = s.Code, Name = s.Name,
                ContactName = s.ContactName, Phone = s.Phone,
                Address = s.Address, Remark = s.Remark,
                Status = s.Status, AuditedAt = s.AuditedAt,
                CreateAt = s.CreateAt, CreateBy = s.CreateBy, CreateName = s.CreateName,
                UpdateAt = s.UpdateAt, UpdateBy = s.UpdateBy, UpdateName = s.UpdateName,
            })
            .FirstOrDefaultAsync(ct)
            ?? throw new KeyNotFoundException($"供应商 {req.Id} 不存在");

        return Result<SupplierDto>.Ok(x);
    }
}
