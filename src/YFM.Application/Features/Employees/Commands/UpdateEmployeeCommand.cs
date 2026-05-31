using MediatR;
using YFM.Application.Common.Models;
using YFM.Application.Features.Employees.DTOs;
using YFM.Domain.Entities.Organization;
using YFM.Domain.Interfaces.Repositories;

namespace YFM.Application.Features.Employees.Commands;

public record UpdateEmployeeCommand(long Id, EmployeeFormDto Dto) : IRequest<Result>;

public class UpdateEmployeeHandler(IRepository<Employee> repo)
    : IRequestHandler<UpdateEmployeeCommand, Result>
{
    public async Task<Result> Handle(UpdateEmployeeCommand cmd, CancellationToken ct)
    {
        var entity = await repo.GetByIdAsync(cmd.Id, ct)
            ?? throw new KeyNotFoundException($"员工 {cmd.Id} 不存在");

        var dto = cmd.Dto;
        entity.OrgCode = dto.OrgCode;
        entity.Code = dto.Code;
        entity.Name = dto.Name;
        entity.Gender = dto.Gender;
        entity.DepartmentId = dto.DepartmentId;
        entity.EmploymentType = dto.EmploymentType;
        entity.Phone = dto.Phone;

        await repo.UpdateAsync(entity, ct);
        return Result.Ok("更新成功");
    }
}
