using MediatR;
using Microsoft.AspNetCore.Mvc;
using YFM.Application.Common.Models;
using YFM.Application.Features.Employees.Commands;
using YFM.Application.Features.Employees.DTOs;
using YFM.Application.Features.Employees.Queries;

namespace YFM.API.Controllers;

/// <summary>员工管理</summary>
public class EmployeeController(IMediator mediator) : BaseController(mediator)
{
    [HttpGet]
    public Task<Result<PagedResult<EmployeeDto>>> GetPaged([FromQuery] EmployeePageQry qry, CancellationToken ct)
        => Mediator.Send(new GetEmployeesPagedQuery(qry), ct);

    [HttpGet("{id:long}")]
    public Task<Result<EmployeeDto>> GetById(long id, CancellationToken ct)
        => Mediator.Send(new GetEmployeeByIdQuery(id), ct);

    [HttpPost]
    public Task<Result<long>> Create([FromBody] EmployeeFormDto dto, CancellationToken ct)
        => Mediator.Send(new CreateEmployeeCommand(dto), ct);

    [HttpPut("{id:long}")]
    public Task<Result> Update(long id, [FromBody] EmployeeFormDto dto, CancellationToken ct)
        => Mediator.Send(new UpdateEmployeeCommand(id, dto), ct);

    [HttpDelete("{id:long}")]
    public Task<Result> Delete(long id, CancellationToken ct)
        => Mediator.Send(new DeleteEmployeeCommand(id), ct);

    [HttpPut("{id:long}/audit")]
    public Task<Result> Audit(long id, CancellationToken ct)
        => Mediator.Send(new AuditEmployeeCommand(id), ct);

    [HttpPut("{id:long}/reject")]
    public Task<Result> Reject(long id, CancellationToken ct)
        => Mediator.Send(new RejectEmployeeCommand(id), ct);

    [HttpPut("{id:long}/enable")]
    public Task<Result> Enable(long id, CancellationToken ct)
        => Mediator.Send(new EnableEmployeeCommand(id), ct);

    [HttpPut("{id:long}/disable")]
    public Task<Result> Disable(long id, CancellationToken ct)
        => Mediator.Send(new DisableEmployeeCommand(id), ct);
}
