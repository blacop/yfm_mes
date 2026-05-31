using MediatR;
using Microsoft.AspNetCore.Mvc;
using YFM.Application.Features.MES.ProcessCards.Commands;
using YFM.Application.Features.MES.ProcessCards.DTOs;
using YFM.Application.Features.MES.ProcessCards.Queries;

namespace YFM.API.Controllers;

[Route("api/process-card")]
public class ProcessCardController(IMediator mediator) : BaseController(mediator)
{
    [HttpGet]
    public async Task<IActionResult> GetPaged([FromQuery] ProcessCardPageQry qry)
        => Ok(await Mediator.Send(new GetProcessCardsPagedQuery(qry)));

    [HttpPut("{id}/finish")]
    public async Task<IActionResult> Finish(long id)
        => Ok(await Mediator.Send(new FinishProcessCardCommand(id)));

    [HttpPut("{id}/unfinish")]
    public async Task<IActionResult> Unfinish(long id)
        => Ok(await Mediator.Send(new UnfinishProcessCardCommand(id)));

    [HttpPut("print")]
    public async Task<IActionResult> MarkPrinted([FromBody] long[] ids)
        => Ok(await Mediator.Send(new MarkPrintedCommand(ids)));
}
