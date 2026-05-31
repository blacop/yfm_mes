using MediatR;
using Microsoft.EntityFrameworkCore;
using YFM.Application.Common.Models;
using YFM.Application.Features.Departments.DTOs;
using YFM.Domain.Entities.Organization;
using YFM.Domain.Enums;
using YFM.Domain.Interfaces.Repositories;

namespace YFM.Application.Features.Departments.Queries;

public record GetDepartmentsPagedQuery(DepartmentPageQry Qry) : IRequest<Result<PagedResult<DepartmentDto>>>;

public class GetDepartmentsPagedHandler(IRepository<Department> repo)
    : IRequestHandler<GetDepartmentsPagedQuery, Result<PagedResult<DepartmentDto>>>
{
    public async Task<Result<PagedResult<DepartmentDto>>> Handle(
        GetDepartmentsPagedQuery req, CancellationToken ct)
    {
        var q = req.Qry;
        var query = repo.AsQueryable();

        // 状态过滤
        query = q.Status switch
        {
            "active"   => query.Where(d => d.Status == AuditStatus.Active),
            "inactive" => query.Where(d => d.Status == AuditStatus.Inactive),
            _          => query   // "all"：不过滤
        };

        // 上级部门过滤（点击树节点）
        if (q.ParentId.HasValue)
            query = query.Where(d => d.ParentId == q.ParentId);

        // 关键词搜索
        if (!string.IsNullOrWhiteSpace(q.Keyword))
            query = query.Where(d => d.Name.Contains(q.Keyword) || d.Code.Contains(q.Keyword));

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderBy(d => d.SortOrder).ThenBy(d => d.Code)
            .Skip((q.PageIndex - 1) * q.PageSize)
            .Take(q.PageSize)
            .Select(d => new DepartmentDto
            {
                Id = d.Id,
                OrgCode = d.OrgCode,
                OrgName = d.OrgName,
                Code = d.Code,
                Name = d.Name,
                AltName = d.AltName,
                IsLeaf = d.IsLeaf,
                ParentId = d.ParentId,
                ParentName = d.Parent != null ? d.Parent.Name : null,
                Status = d.Status,
                CreateAt = d.CreateAt,
            })
            .ToListAsync(ct);

        return Result<PagedResult<DepartmentDto>>.Ok(
            PagedResult<DepartmentDto>.Create(items, total, q.PageIndex, q.PageSize));
    }
}
