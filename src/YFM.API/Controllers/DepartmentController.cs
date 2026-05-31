using MediatR;
using Microsoft.AspNetCore.Mvc;
using YFM.Application.Common.Models;
using YFM.Application.Features.Departments.Commands;
using YFM.Application.Features.Departments.DTOs;
using YFM.Application.Features.Departments.Queries;

namespace YFM.API.Controllers;

/// <summary>部门管理</summary>
public class DepartmentController(IMediator mediator) : BaseController(mediator)
{
    /// <summary>获取部门树（左侧树形结构）</summary>
    [HttpGet("tree")]
    public Task<Result<List<DepartmentTreeNodeDto>>> GetTree(CancellationToken ct)
        => Mediator.Send(new GetDepartmentTreeQuery(), ct);

    /// <summary>分页列表</summary>
    [HttpGet]
    public Task<Result<PagedResult<DepartmentDto>>> GetPaged([FromQuery] DepartmentPageQry qry, CancellationToken ct)
        => Mediator.Send(new GetDepartmentsPagedQuery(qry), ct);

    /// <summary>获取单条</summary>
    [HttpGet("{id:long}")]
    public Task<Result<DepartmentDto>> GetById(long id, CancellationToken ct)
        => Mediator.Send(new GetDepartmentByIdQuery(id), ct);

    /// <summary>新增</summary>
    [HttpPost]
    public Task<Result<long>> Create([FromBody] DepartmentFormDto dto, CancellationToken ct)
        => Mediator.Send(new CreateDepartmentCommand(dto), ct);

    /// <summary>更新</summary>
    [HttpPut("{id:long}")]
    public Task<Result> Update(long id, [FromBody] DepartmentFormDto dto, CancellationToken ct)
        => Mediator.Send(new UpdateDepartmentCommand(id, dto), ct);

    /// <summary>删除（软删除）</summary>
    [HttpDelete("{id:long}")]
    public Task<Result> Delete(long id, CancellationToken ct)
        => Mediator.Send(new DeleteDepartmentCommand(id), ct);

    /// <summary>审核</summary>
    [HttpPut("{id:long}/audit")]
    public Task<Result> Audit(long id, CancellationToken ct)
        => Mediator.Send(new AuditDepartmentCommand(id), ct);

    /// <summary>弃审</summary>
    [HttpPut("{id:long}/reject")]
    public Task<Result> Reject(long id, CancellationToken ct)
        => Mediator.Send(new RejectDepartmentCommand(id), ct);

    /// <summary>启用</summary>
    [HttpPut("{id:long}/enable")]
    public Task<Result> Enable(long id, CancellationToken ct)
        => Mediator.Send(new EnableDepartmentCommand(id), ct);

    /// <summary>停用</summary>
    [HttpPut("{id:long}/disable")]
    public Task<Result> Disable(long id, CancellationToken ct)
        => Mediator.Send(new DisableDepartmentCommand(id), ct);
}
