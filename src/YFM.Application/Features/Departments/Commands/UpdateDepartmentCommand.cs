using FluentValidation;
using MediatR;
using YFM.Application.Common.Models;
using YFM.Application.Features.Departments.DTOs;
using YFM.Domain.Entities.Organization;
using YFM.Domain.Interfaces.Repositories;

namespace YFM.Application.Features.Departments.Commands;

public record UpdateDepartmentCommand(long Id, DepartmentFormDto Dto) : IRequest<Result>;

public class UpdateDepartmentValidator : AbstractValidator<UpdateDepartmentCommand>
{
    public UpdateDepartmentValidator()
    {
        RuleFor(x => x.Dto.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Dto.Name).NotEmpty().MaximumLength(100);
    }
}

public class UpdateDepartmentHandler(IRepository<Department> repo)
    : IRequestHandler<UpdateDepartmentCommand, Result>
{
    public async Task<Result> Handle(UpdateDepartmentCommand cmd, CancellationToken ct)
    {
        var entity = await repo.GetByIdAsync(cmd.Id, ct)
            ?? throw new KeyNotFoundException($"部门 {cmd.Id} 不存在");

        var dto = cmd.Dto;
        entity.OrgCode = dto.OrgCode;
        entity.OrgName = dto.OrgName;
        entity.Code = dto.Code;
        entity.Name = dto.Name;
        entity.AltName = dto.AltName;
        entity.ParentId = dto.ParentId;
        entity.IsLeaf = dto.IsLeaf;
        entity.SortOrder = dto.SortOrder;

        await repo.UpdateAsync(entity, ct);
        return Result.Ok("更新成功");
    }
}
