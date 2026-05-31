using MediatR;
using Microsoft.AspNetCore.Mvc;
using YFM.Application.Common.Models;
using YFM.Application.Features.CodeReview.Commands;
using YFM.Application.Features.CodeReview.DTOs;

namespace YFM.API.Controllers;

/// <summary>AI 代码审查接口</summary>
public class CodeReviewController(IMediator mediator) : BaseController(mediator)
{
    /// <summary>提交代码并获取 AI 审查结果</summary>
    [HttpPost("review")]
    public async Task<Result<CodeReviewResultDto>> Review(
        [FromBody] CodeReviewRequestDto request,
        CancellationToken ct)
        => await Mediator.Send(new ReviewCodeCommand(request), ct);
}
