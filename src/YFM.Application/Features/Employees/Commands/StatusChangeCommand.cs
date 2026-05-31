using MediatR;
using YFM.Application.Common.Models;
using YFM.Domain.Entities.Organization;
using YFM.Domain.Interfaces.Repositories;

namespace YFM.Application.Features.Employees.Commands;

public record AuditEmployeeCommand(long Id) : IRequest<Result>;

public class AuditEmployeeHandler(IRepository<Employee> repo)
    : IRequestHandler<AuditEmployeeCommand, Result>
{
    public async Task<Result> Handle(AuditEmployeeCommand cmd, CancellationToken ct)
    {
        var entity = await repo.GetByIdAsync(cmd.Id, ct)
            ?? throw new KeyNotFoundException($"员工 {cmd.Id} 不存在");
        entity.Audit();
        await repo.UpdateAsync(entity, ct);
        return Result.Ok("审核成功");
    }
}

public record RejectEmployeeCommand(long Id) : IRequest<Result>;

public class RejectEmployeeHandler(IRepository<Employee> repo)
    : IRequestHandler<RejectEmployeeCommand, Result>
{
    public async Task<Result> Handle(RejectEmployeeCommand cmd, CancellationToken ct)
    {
        var entity = await repo.GetByIdAsync(cmd.Id, ct)
            ?? throw new KeyNotFoundException($"员工 {cmd.Id} 不存在");
        entity.Reject();
        await repo.UpdateAsync(entity, ct);
        return Result.Ok("弃审成功");
    }
}

public record EnableEmployeeCommand(long Id) : IRequest<Result>;

public class EnableEmployeeHandler(IRepository<Employee> repo)
    : IRequestHandler<EnableEmployeeCommand, Result>
{
    public async Task<Result> Handle(EnableEmployeeCommand cmd, CancellationToken ct)
    {
        var entity = await repo.GetByIdAsync(cmd.Id, ct)
            ?? throw new KeyNotFoundException($"员工 {cmd.Id} 不存在");
        entity.Enable();
        await repo.UpdateAsync(entity, ct);
        return Result.Ok("启用成功");
    }
}

public record DisableEmployeeCommand(long Id) : IRequest<Result>;

public class DisableEmployeeHandler(IRepository<Employee> repo)
    : IRequestHandler<DisableEmployeeCommand, Result>
{
    public async Task<Result> Handle(DisableEmployeeCommand cmd, CancellationToken ct)
    {
        var entity = await repo.GetByIdAsync(cmd.Id, ct)
            ?? throw new KeyNotFoundException($"员工 {cmd.Id} 不存在");
        entity.Disable();
        await repo.UpdateAsync(entity, ct);
        return Result.Ok("停用成功");
    }
}
