using MediatR;
using Microsoft.EntityFrameworkCore;
using YFM.Application.Common.Models;
using YFM.Application.Features.MES.ProcessCards.DTOs;
using YFM.Domain.Entities.MES;
using YFM.Domain.Interfaces.Repositories;

namespace YFM.Application.Features.MES.ProcessCards.Queries;

public record GetProcessCardsPagedQuery(ProcessCardPageQry Qry) : IRequest<Result<PagedResult<ProcessCardDto>>>;

public class GetProcessCardsPagedHandler(IRepository<ProcessCard> repo)
    : IRequestHandler<GetProcessCardsPagedQuery, Result<PagedResult<ProcessCardDto>>>
{
    public async Task<Result<PagedResult<ProcessCardDto>>> Handle(GetProcessCardsPagedQuery request, CancellationToken ct)
    {
        var q = request.Qry;
        var query = repo.AsQueryable().Where(x => x.CardType == q.CardType);

        if (!string.IsNullOrWhiteSpace(q.PrintStatusFilter))
        {
            if (q.PrintStatusFilter == "finished")
                query = query.Where(x => x.IsFinished);
            else if (q.PrintStatusFilter == "all")
                { /* no extra filter */ }
            else if (int.TryParse(q.PrintStatusFilter, out var ps))
                query = query.Where(x => !x.IsFinished && x.PrintStatus == ps);
        }
        else
        {
            query = query.Where(x => !x.IsFinished && x.PrintStatus == 0);
        }

        if (!string.IsNullOrWhiteSpace(q.Workshop))
            query = query.Where(x => x.Workshop == q.Workshop);
        if (!string.IsNullOrWhiteSpace(q.DateFrom) && DateTime.TryParse(q.DateFrom, out var df))
            query = query.Where(x => x.CardDate >= DateTime.SpecifyKind(df, DateTimeKind.Utc));
        if (!string.IsNullOrWhiteSpace(q.DateTo) && DateTime.TryParse(q.DateTo, out var dt))
            query = query.Where(x => x.CardDate <= DateTime.SpecifyKind(dt.AddDays(1), DateTimeKind.Utc));
        if (!string.IsNullOrWhiteSpace(q.CardNo))
            query = query.Where(x => x.CardNo.Contains(q.CardNo));
        if (!string.IsNullOrWhiteSpace(q.MergeNo))
            query = query.Where(x => x.MergeNo != null && x.MergeNo.Contains(q.MergeNo));
        if (!string.IsNullOrWhiteSpace(q.MaterialCode))
            query = query.Where(x => x.MaterialCode.Contains(q.MaterialCode));
        if (!string.IsNullOrWhiteSpace(q.MaterialName))
            query = query.Where(x => x.MaterialName.Contains(q.MaterialName));
        if (!string.IsNullOrWhiteSpace(q.Spec))
            query = query.Where(x => x.Spec.Contains(q.Spec));
        if (!string.IsNullOrWhiteSpace(q.ProcessRoute))
            query = query.Where(x => x.ProcessRoute.Contains(q.ProcessRoute));

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(x => x.CardDate).ThenByDescending(x => x.CardNo)
            .Skip((q.PageIndex - 1) * q.PageSize).Take(q.PageSize)
            .Select(x => new ProcessCardDto
            {
                Id = x.Id, CardNo = x.CardNo, MergeNo = x.MergeNo,
                MaterialCode = x.MaterialCode, MaterialName = x.MaterialName,
                Spec = x.Spec, ProcessRoute = x.ProcessRoute, Quantity = x.Quantity,
                PrintStatus = x.PrintStatus, IsFinished = x.IsFinished,
                Workshop = x.Workshop, CardType = x.CardType,
                CardDate = x.CardDate, CreateAt = x.CreateAt,
            })
            .ToListAsync(ct);

        return Result<PagedResult<ProcessCardDto>>.Ok(
            PagedResult<ProcessCardDto>.Create(items, total, q.PageIndex, q.PageSize));
    }
}
