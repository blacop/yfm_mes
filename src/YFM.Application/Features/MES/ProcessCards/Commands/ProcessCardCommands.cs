using MediatR;
using Microsoft.EntityFrameworkCore;
using YFM.Application.Common.Models;
using YFM.Domain.Entities.MES;
using YFM.Domain.Interfaces.Repositories;

namespace YFM.Application.Features.MES.ProcessCards.Commands;

public record FinishProcessCardCommand(long Id) : IRequest<Result>;
public record UnfinishProcessCardCommand(long Id) : IRequest<Result>;
public record MarkPrintedCommand(long[] Ids) : IRequest<Result>;

public class FinishProcessCardHandler(IRepository<ProcessCard> repo) : IRequestHandler<FinishProcessCardCommand, Result>
{
    public async Task<Result> Handle(FinishProcessCardCommand request, CancellationToken ct)
    {
        var card = await repo.GetByIdAsync(request.Id, ct) ?? throw new KeyNotFoundException("流程卡不存在");
        card.Finish();
        await repo.UpdateAsync(card, ct);
        return Result.Ok("结卡成功");
    }
}

public class UnfinishProcessCardHandler(IRepository<ProcessCard> repo) : IRequestHandler<UnfinishProcessCardCommand, Result>
{
    public async Task<Result> Handle(UnfinishProcessCardCommand request, CancellationToken ct)
    {
        var card = await repo.GetByIdAsync(request.Id, ct) ?? throw new KeyNotFoundException("流程卡不存在");
        card.Unfinish();
        await repo.UpdateAsync(card, ct);
        return Result.Ok("反结卡成功");
    }
}

public class MarkPrintedHandler(IRepository<ProcessCard> repo) : IRequestHandler<MarkPrintedCommand, Result>
{
    public async Task<Result> Handle(MarkPrintedCommand request, CancellationToken ct)
    {
        var cards = await repo.AsQueryable().Where(x => request.Ids.Contains(x.Id)).ToListAsync(ct);
        foreach (var c in cards) c.MarkPrinted();
        foreach (var c in cards) await repo.UpdateAsync(c, ct);
        return Result.Ok("打印标记成功");
    }
}
