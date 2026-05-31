using MediatR;
using Microsoft.AspNetCore.Mvc;
using YFM.Application.Features.MES.ProductionTasks.Commands;
using YFM.Application.Features.MES.ProductionTasks.DTOs;
using YFM.Application.Features.MES.ProductionTasks.Queries;

namespace YFM.API.Controllers;

[Route("api/production-task")]
public class ProductionTaskController(IMediator mediator) : BaseController(mediator)
{
    [HttpGet]
    public async Task<IActionResult> GetPaged([FromQuery] ProductionTaskPageQry qry)
        => Ok(await Mediator.Send(new GetProductionTasksPagedQuery(qry)));

    [HttpPut("{id}/start")]
    public async Task<IActionResult> Start(long id)
        => Ok(await Mediator.Send(new StartTaskCommand(id)));

    [HttpPut("{id}/complete")]
    public async Task<IActionResult> Complete(long id)
        => Ok(await Mediator.Send(new CompleteTaskCommand(id)));
}
