using MediatR;
using Microsoft.EntityFrameworkCore;
using YFM.Application.Common.Models;
using YFM.Application.Features.Employees.DTOs;
using YFM.Domain.Entities.Organization;
using YFM.Domain.Interfaces.Repositories;

namespace YFM.Application.Features.Employees.Queries;

public record GetEmployeeByIdQuery(long Id) : IRequest<Result<EmployeeDto>>;

public class GetEmployeeByIdHandler(IRepository<Employee> repo)
    : IRequestHandler<GetEmployeeByIdQuery, Result<EmployeeDto>>
{
    public async Task<Result<EmployeeDto>> Handle(GetEmployeeByIdQuery req, CancellationToken ct)
    {
        var e = await repo.AsQueryable()
            .Where(x => x.Id == req.Id)
            .Select(x => new EmployeeDto
            {
                Id = x.Id,
                OrgCode = x.OrgCode,
                OrgDisplay = x.Department != null
                    ? $"{x.Department.OrgCode}({x.Department.OrgName})"
                    : x.OrgCode,
                Code = x.Code,
                Name = x.Name,
                Gender = x.Gender,
                DepartmentId = x.DepartmentId,
                DepartmentName = x.Department != null ? x.Department.Name : null,
                EmploymentType = x.EmploymentType,
                Phone = x.Phone,
                Status = x.Status,
                CreateAt = x.CreateAt,
            })
            .FirstOrDefaultAsync(ct)
            ?? throw new KeyNotFoundException($"员工 {req.Id} 不存在");

        return Result<EmployeeDto>.Ok(e);
    }
}
