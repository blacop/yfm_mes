using YFM.Application.Features.CodeReview.DTOs;

namespace YFM.Application.Features.CodeReview.Interfaces;

/// <summary>代码审查服务，内部使用 IAiProvider 完成审查并解析结果</summary>
public interface IAiReviewService
{
    Task<CodeReviewResultDto> ReviewAsync(CodeReviewRequestDto request, CancellationToken ct = default);
}
