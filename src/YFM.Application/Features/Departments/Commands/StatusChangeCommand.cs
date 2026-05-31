using MediatR;
using YFM.Application.Common.Models;
using YFM.Domain.Entities.Organization;
using YFM.Domain.Interfaces.Repositories;

namespace YFM.Application.Features.Departments.Commands;

// ── 审核 ──────────────────────────────────────────
public record AuditDepartmentCommand(long Id) : IRequest<Result>;

public class AuditDepartmentHandler(IRepository<Department> repo)
    : IRequestHandler<AuditDepartmentCommand, Result>
{
    public async Task<Result> Handle(AuditDepartmentCommand cmd, CancellationToken ct)
    {
        var entity = await repo.GetByIdAsync(cmd.Id, ct)
            ?? throw new KeyNotFoundException($"部门 {cmd.Id} 不存在");
        entity.Audit();
        await repo.UpdateAsync(entity, ct);
        return Result.Ok("审核成功");
    }
}

// ── 弃审 ──────────────────────────────────────────
public record RejectDepartmentCommand(long Id) : IRequest<Result>;

public class RejectDepartmentHandler(IRepository<Department> repo)
    : IRequestHandler<RejectDepartmentCommand, Result>
{
    public async Task<Result> Handle(RejectDepartmentCommand cmd, CancellationToken ct)
    {
        var entity = await repo.GetByIdAsync(cmd.Id, ct)
            ?? throw new KeyNotFoundException($"部门 {cmd.Id} 不存在");
        entity.Reject();
        await repo.UpdateAsync(entity, ct);
        return Result.Ok("弃审成功");
    }
}

// ── 启用 ──────────────────────────────────────────
public record EnableDepartmentCommand(long Id) : IRequest<Result>;

public class EnableDepartmentHandler(IRepository<Department> repo)
    : IRequestHandler<EnableDepartmentCommand, Result>
{
    public async Task<Result> Handle(EnableDepartmentCommand cmd, CancellationToken ct)
    {
        var entity = await repo.GetByIdAsync(cmd.Id, ct)
            ?? throw new KeyNotFoundException($"部门 {cmd.Id} 不存在");
        entity.Enable();
        await repo.UpdateAsync(entity, ct);
        return Result.Ok("启用成功");
    }
}

// ── 停用 ──────────────────────────────────────────
public record DisableDepartmentCommand(long Id) : IRequest<Result>;

public class DisableDepartmentHandler(IRepository<Department> repo)
    : IRequestHandler<DisableDepartmentCommand, Result>
{
    public async Task<Result> Handle(DisableDepartmentCommand cmd, CancellationToken ct)
    {
        var entity = await repo.GetByIdAsync(cmd.Id, ct)
            ?? throw new KeyNotFoundException($"部门 {cmd.Id} 不存在");
        entity.Disable();
        await repo.UpdateAsync(entity, ct);
        return Result.Ok("停用成功");
    }
}
