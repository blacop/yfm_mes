using MediatR;
using Microsoft.AspNetCore.Mvc;
using YFM.Application.Common.Models;
using YFM.Application.Features.Suppliers.Commands;
using YFM.Application.Features.Suppliers.DTOs;
using YFM.Application.Features.Suppliers.Queries;

namespace YFM.API.Controllers;

/// <summary>供应商管理</summary>
public class SupplierController(IMediator mediator) : BaseController(mediator)
{
    [HttpGet]
    public Task<Result<PagedResult<SupplierDto>>> GetPaged([FromQuery] SupplierPageQry qry, CancellationToken ct)
        => Mediator.Send(new GetSuppliersPagedQuery(qry), ct);

    [HttpGet("{id:long}")]
    public Task<Result<SupplierDto>> GetById(long id, CancellationToken ct)
        => Mediator.Send(new GetSupplierByIdQuery(id), ct);

    [HttpPost]
    public Task<Result<long>> Create([FromBody] SupplierFormDto dto, CancellationToken ct)
        => Mediator.Send(new CreateSupplierCommand(dto), ct);

    [HttpPut("{id:long}")]
    public Task<Result> Update(long id, [FromBody] SupplierFormDto dto, CancellationToken ct)
        => Mediator.Send(new UpdateSupplierCommand(id, dto), ct);

    [HttpDelete("{id:long}")]
    public Task<Result> Delete(long id, CancellationToken ct)
        => Mediator.Send(new DeleteSupplierCommand(id), ct);

    [HttpPut("{id:long}/audit")]
    public Task<Result> Audit(long id, CancellationToken ct)
        => Mediator.Send(new AuditSupplierCommand(id), ct);

    [HttpPut("{id:long}/reject")]
    public Task<Result> Reject(long id, CancellationToken ct)
        => Mediator.Send(new RejectSupplierCommand(id), ct);

    [HttpPut("{id:long}/enable")]
    public Task<Result> Enable(long id, CancellationToken ct)
        => Mediator.Send(new EnableSupplierCommand(id), ct);

    [HttpPut("{id:long}/disable")]
    public Task<Result> Disable(long id, CancellationToken ct)
        => Mediator.Send(new DisableSupplierCommand(id), ct);
}
