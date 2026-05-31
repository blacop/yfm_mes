using MediatR;
using YFM.Application.Common.Models;
using YFM.Application.Features.CodeReview.DTOs;
using YFM.Application.Features.CodeReview.Interfaces;

namespace YFM.Application.Features.CodeReview.Commands;

public record ReviewCodeCommand(CodeReviewRequestDto Request) : IRequest<Result<CodeReviewResultDto>>;

public class ReviewCodeHandler(IAiReviewService reviewService)
    : IRequestHandler<ReviewCodeCommand, Result<CodeReviewResultDto>>
{
    public async Task<Result<CodeReviewResultDto>> Handle(ReviewCodeCommand cmd, CancellationToken ct)
    {
        var result = await reviewService.ReviewAsync(cmd.Request, ct);
        return Result<CodeReviewResultDto>.Ok(result);
    }
}
