using MediatR;
using Microsoft.EntityFrameworkCore;
using YFM.Application.Common.Models;
using YFM.Application.Features.Employees.DTOs;
using YFM.Domain.Entities.Organization;
using YFM.Domain.Enums;
using YFM.Domain.Interfaces.Repositories;

namespace YFM.Application.Features.Employees.Queries;

public record GetEmployeesPagedQuery(EmployeePageQry Qry) : IRequest<Result<PagedResult<EmployeeDto>>>;

public class GetEmployeesPagedHandler(IRepository<Employee> repo)
    : IRequestHandler<GetEmployeesPagedQuery, Result<PagedResult<EmployeeDto>>>
{
    public async Task<Result<PagedResult<EmployeeDto>>> Handle(
        GetEmployeesPagedQuery req, CancellationToken ct)
    {
        var q = req.Qry;
        var query = repo.AsQueryable();

        query = q.Status switch
        {
            "active"   => query.Where(e => e.Status == AuditStatus.Active),
            "inactive" => query.Where(e => e.Status == AuditStatus.Inactive),
            _          => query
        };

        if (q.DepartmentId.HasValue)
            query = query.Where(e => e.DepartmentId == q.DepartmentId);

        if (!string.IsNullOrWhiteSpace(q.Keyword))
            query = query.Where(e => e.Name.Contains(q.Keyword) || e.Code.Contains(q.Keyword));

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderBy(e => e.Code)
            .Skip((q.PageIndex - 1) * q.PageSize)
            .Take(q.PageSize)
            .Select(e => new EmployeeDto
            {
                Id = e.Id,
                OrgCode = e.OrgCode,
                OrgDisplay = e.Department != null
                    ? $"{e.Department.OrgCode}({e.Department.OrgName})"
                    : e.OrgCode,
                Code = e.Code,
                Name = e.Name,
                Gender = e.Gender,
                DepartmentId = e.DepartmentId,
                DepartmentName = e.Department != null ? e.Department.Name : null,
                EmploymentType = e.EmploymentType,
                Phone = e.Phone,
                Status = e.Status,
                CreateAt = e.CreateAt,
            })
            .ToListAsync(ct);

        return Result<PagedResult<EmployeeDto>>.Ok(
            PagedResult<EmployeeDto>.Create(items, total, q.PageIndex, q.PageSize));
    }
}
