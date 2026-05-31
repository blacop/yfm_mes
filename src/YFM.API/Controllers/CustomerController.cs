using MediatR;
using Microsoft.AspNetCore.Mvc;
using YFM.Application.Common.Models;
using YFM.Application.Features.Customers.Commands;
using YFM.Application.Features.Customers.DTOs;
using YFM.Application.Features.Customers.Queries;

namespace YFM.API.Controllers;

/// <summary>客户管理</summary>
public class CustomerController(IMediator mediator) : BaseController(mediator)
{
    [HttpGet]
    public Task<Result<PagedResult<CustomerDto>>> GetPaged([FromQuery] CustomerPageQry qry, CancellationToken ct)
        => Mediator.Send(new GetCustomersPagedQuery(qry), ct);

    [HttpGet("{id:long}")]
    public Task<Result<CustomerDto>> GetById(long id, CancellationToken ct)
        => Mediator.Send(new GetCustomerByIdQuery(id), ct);

    [HttpPost]
    public Task<Result<long>> Create([FromBody] CustomerFormDto dto, CancellationToken ct)
        => Mediator.Send(new CreateCustomerCommand(dto), ct);

    [HttpPut("{id:long}")]
    public Task<Result> Update(long id, [FromBody] CustomerFormDto dto, CancellationToken ct)
        => Mediator.Send(new UpdateCustomerCommand(id, dto), ct);

    [HttpDelete("{id:long}")]
    public Task<Result> Delete(long id, CancellationToken ct)
        => Mediator.Send(new DeleteCustomerCommand(id), ct);

    [HttpPut("{id:long}/audit")]
    public Task<Result> Audit(long id, CancellationToken ct)
        => Mediator.Send(new AuditCustomerCommand(id), ct);

    [HttpPut("{id:long}/reject")]
    public Task<Result> Reject(long id, CancellationToken ct)
        => Mediator.Send(new RejectCustomerCommand(id), ct);

    [HttpPut("{id:long}/enable")]
    public Task<Result> Enable(long id, CancellationToken ct)
        => Mediator.Send(new EnableCustomerCommand(id), ct);

    [HttpPut("{id:long}/disable")]
    public Task<Result> Disable(long id, CancellationToken ct)
        => Mediator.Send(new DisableCustomerCommand(id), ct);
}
