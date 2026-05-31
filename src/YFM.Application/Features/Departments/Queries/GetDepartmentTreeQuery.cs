using MediatR;
using Microsoft.EntityFrameworkCore;
using YFM.Application.Common.Models;
using YFM.Application.Features.Departments.DTOs;
using YFM.Domain.Entities.Organization;
using YFM.Domain.Enums;
using YFM.Domain.Interfaces.Repositories;

namespace YFM.Application.Features.Departments.Queries;

public record GetDepartmentTreeQuery : IRequest<Result<List<DepartmentTreeNodeDto>>>;

public class GetDepartmentTreeHandler(IRepository<Department> repo)
    : IRequestHandler<GetDepartmentTreeQuery, Result<List<DepartmentTreeNodeDto>>>
{
    public async Task<Result<List<DepartmentTreeNodeDto>>> Handle(
        GetDepartmentTreeQuery _, CancellationToken ct)
    {
        var all = await repo.AsQueryable()
            .OrderBy(d => d.SortOrder).ThenBy(d => d.Code)
            .ToListAsync(ct);

        return Result<List<DepartmentTreeNodeDto>>.Ok(BuildTree(all, null));
    }

    private static List<DepartmentTreeNodeDto> BuildTree(List<Department> all, long? parentId)
    {
        return all
            .Where(d => d.ParentId == parentId)
            .Select(d => new DepartmentTreeNodeDto
            {
                Id = d.Id,
                Label = d.Status == AuditStatus.Inactive
                    ? $"{d.Code}({d.Name})[已停用]"
                    : $"{d.Code}({d.Name})",
                Code = d.Code,
                Name = d.Name,
                Status = d.Status,
                Children = BuildTree(all, d.Id),
            })
            .ToList();
    }
}
