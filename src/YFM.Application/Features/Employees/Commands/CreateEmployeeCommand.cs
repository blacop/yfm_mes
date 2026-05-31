using FluentValidation;
using MediatR;
using YFM.Application.Common.Models;
using YFM.Application.Features.Employees.DTOs;
using YFM.Domain.Entities.Organization;
using YFM.Domain.Interfaces.Repositories;

namespace YFM.Application.Features.Employees.Commands;

public record CreateEmployeeCommand(EmployeeFormDto Dto) : IRequest<Result<long>>;

public class CreateEmployeeValidator : AbstractValidator<CreateEmployeeCommand>
{
    public CreateEmployeeValidator()
    {
        RuleFor(x => x.Dto.OrgCode).NotEmpty().WithMessage("组织编号不能为空");
        RuleFor(x => x.Dto.Code).NotEmpty().MaximumLength(50).WithMessage("员工编号不能为空");
        RuleFor(x => x.Dto.Name).NotEmpty().MaximumLength(100).WithMessage("员工姓名不能为空");
        RuleFor(x => x.Dto.DepartmentId).GreaterThan(0).WithMessage("所属部门不能为空");
    }
}

public class CreateEmployeeHandler(IRepository<Employee> repo)
    : IRequestHandler<CreateEmployeeCommand, Result<long>>
{
    public async Task<Result<long>> Handle(CreateEmployeeCommand cmd, CancellationToken ct)
    {
        var dto = cmd.Dto;
        var entity = new Employee
        {
            OrgCode = dto.OrgCode,
            Code = dto.Code,
            Name = dto.Name,
            Gender = dto.Gender,
            DepartmentId = dto.DepartmentId,
            EmploymentType = dto.EmploymentType,
            Phone = dto.Phone,
        };
        await repo.AddAsync(entity, ct);
        return Result<long>.Ok(entity.Id, "创建成功");
    }
}
