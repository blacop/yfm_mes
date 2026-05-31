using MediatR;
using Microsoft.EntityFrameworkCore;
using YFM.Application.Common.Models;
using YFM.Application.Features.MES.ProductionTasks.DTOs;
using YFM.Domain.Entities.MES;
using YFM.Domain.Interfaces.Repositories;

namespace YFM.Application.Features.MES.ProductionTasks.Queries;

public record GetProductionTasksPagedQuery(ProductionTaskPageQry Qry) : IRequest<Result<PagedResult<ProductionTaskDto>>>;

public class GetProductionTasksPagedHandler(IRepository<ProductionTask> repo)
    : IRequestHandler<GetProductionTasksPagedQuery, Result<PagedResult<ProductionTaskDto>>>
{
    public async Task<Result<PagedResult<ProductionTaskDto>>> Handle(GetProductionTasksPagedQuery request, CancellationToken ct)
    {
        var q = request.Qry;
        var query = repo.AsQueryable();

        if (q.StatusFilter == "active")
            query = query.Where(x => x.TaskStatus != "已完成");
        else if (q.StatusFilter == "finished")
            query = query.Where(x => x.TaskStatus == "已完成");

        if (!string.IsNullOrWhiteSpace(q.ProcessCardNo))
            query = query.Where(x => x.ProcessCardNo.Contains(q.ProcessCardNo));
        if (!string.IsNullOrWhiteSpace(q.TaskStatus))
            query = query.Where(x => x.TaskStatus == q.TaskStatus);
        if (!string.IsNullOrWhiteSpace(q.MaterialName))
            query = query.Where(x => x.MaterialName.Contains(q.MaterialName));
        if (!string.IsNullOrWhiteSpace(q.Spec))
            query = query.Where(x => x.Spec.Contains(q.Spec));
        if (!string.IsNullOrWhiteSpace(q.MaterialCode))
            query = query.Where(x => x.MaterialCode.Contains(q.MaterialCode));
        if (!string.IsNullOrWhiteSpace(q.Process))
            query = query.Where(x => x.Process.Contains(q.Process));
        if (!string.IsNullOrWhiteSpace(q.InspectionStatus))
            query = query.Where(x => x.InspectionStatus == q.InspectionStatus);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(x => x.AssignedAt)
            .Skip((q.PageIndex - 1) * q.PageSize).Take(q.PageSize)
            .Select(x => new ProductionTaskDto
            {
                Id = x.Id, ProcessCardNo = x.ProcessCardNo, TaskStatus = x.TaskStatus,
                MaterialName = x.MaterialName, Spec = x.Spec, MaterialCode = x.MaterialCode,
                AssignedAt = x.AssignedAt, Process = x.Process,
                InspectionStatus = x.InspectionStatus, Department = x.Department,
                Machine = x.Machine, FinishedQty = x.FinishedQty,
            })
            .ToListAsync(ct);

        return Result<PagedResult<ProductionTaskDto>>.Ok(
            PagedResult<ProductionTaskDto>.Create(items, total, q.PageIndex, q.PageSize));
    }
}
