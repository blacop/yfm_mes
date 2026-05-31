using FluentValidation;
using MediatR;
using YFM.Application.Common.Models;
using YFM.Application.Features.Departments.DTOs;
using YFM.Domain.Entities.Organization;
using YFM.Domain.Interfaces.Repositories;

namespace YFM.Application.Features.Departments.Commands;

public record CreateDepartmentCommand(DepartmentFormDto Dto) : IRequest<Result<long>>;

public class CreateDepartmentValidator : AbstractValidator<CreateDepartmentCommand>
{
    public CreateDepartmentValidator()
    {
        RuleFor(x => x.Dto.OrgCode).NotEmpty().WithMessage("组织编号不能为空");
        RuleFor(x => x.Dto.OrgName).NotEmpty().WithMessage("组织名称不能为空");
        RuleFor(x => x.Dto.Code).NotEmpty().MaximumLength(50).WithMessage("部门编号不能为空");
        RuleFor(x => x.Dto.Name).NotEmpty().MaximumLength(100).WithMessage("部门名称不能为空");
    }
}

public class CreateDepartmentHandler(IRepository<Department> repo)
    : IRequestHandler<CreateDepartmentCommand, Result<long>>
{
    public async Task<Result<long>> Handle(CreateDepartmentCommand cmd, CancellationToken ct)
    {
        var dto = cmd.Dto;
        var entity = new Department
        {
            OrgCode = dto.OrgCode,
            OrgName = dto.OrgName,
            Code = dto.Code,
            Name = dto.Name,
            AltName = dto.AltName,
            ParentId = dto.ParentId,
            IsLeaf = dto.IsLeaf,
            SortOrder = dto.SortOrder,
        };

        await repo.AddAsync(entity, ct);
        return Result<long>.Ok(entity.Id, "创建成功");
    }
}
