using MediatR;
using YFM.Application.Common.Models;
using YFM.Domain.Entities.MES;
using YFM.Domain.Interfaces.Repositories;

namespace YFM.Application.Features.MES.ProductionTasks.Commands;

public record StartTaskCommand(long Id) : IRequest<Result>;
public record CompleteTaskCommand(long Id) : IRequest<Result>;

public class StartTaskHandler(IRepository<ProductionTask> repo) : IRequestHandler<StartTaskCommand, Result>
{
    public async Task<Result> Handle(StartTaskCommand request, CancellationToken ct)
    {
        var task = await repo.GetByIdAsync(request.Id, ct) ?? throw new KeyNotFoundException("任务不存在");
        task.Start();
        await repo.UpdateAsync(task, ct);
        return Result.Ok("开工成功");
    }
}

public class CompleteTaskHandler(IRepository<ProductionTask> repo) : IRequestHandler<CompleteTaskCommand, Result>
{
    public async Task<Result> Handle(CompleteTaskCommand request, CancellationToken ct)
    {
        var task = await repo.GetByIdAsync(request.Id, ct) ?? throw new KeyNotFoundException("任务不存在");
        task.Complete();
        await repo.UpdateAsync(task, ct);
        return Result.Ok("完工成功");
    }
}
