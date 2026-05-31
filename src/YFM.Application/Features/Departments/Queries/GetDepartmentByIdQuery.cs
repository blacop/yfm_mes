using MediatR;
using YFM.Application.Common.Models;
using YFM.Application.Features.Departments.DTOs;
using YFM.Domain.Entities.Organization;
using YFM.Domain.Interfaces.Repositories;

namespace YFM.Application.Features.Departments.Queries;

public record GetDepartmentByIdQuery(long Id) : IRequest<Result<DepartmentDto>>;

public class GetDepartmentByIdHandler(IRepository<Department> repo)
    : IRequestHandler<GetDepartmentByIdQuery, Result<DepartmentDto>>
{
    public async Task<Result<DepartmentDto>> Handle(GetDepartmentByIdQuery req, CancellationToken ct)
    {
        var entity = await repo.GetByIdAsync(req.Id, ct)
            ?? throw new KeyNotFoundException($"部门 {req.Id} 不存在");

        return Result<DepartmentDto>.Ok(new DepartmentDto
        {
            Id = entity.Id,
            OrgCode = entity.OrgCode,
            OrgName = entity.OrgName,
            Code = entity.Code,
            Name = entity.Name,
            AltName = entity.AltName,
            IsLeaf = entity.IsLeaf,
            ParentId = entity.ParentId,
            Status = entity.Status,
            CreateAt = entity.CreateAt,
        });
    }
}
