using System.Diagnostics;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using YFM.Application.Features.CodeReview.DTOs;
using YFM.Application.Features.CodeReview.Interfaces;
using YFM.Infrastructure.AI.Prompts;

namespace YFM.Infrastructure.AI;

/// <summary>代码审查服务：调用 AI Provider 并将原始文本解析为结构化结果</summary>
public class CodeReviewService(IAiProvider provider, ILogger<CodeReviewService> logger)
    : IAiReviewService
{
    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
    };

    public async Task<CodeReviewResultDto> ReviewAsync(CodeReviewRequestDto request, CancellationToken ct = default)
    {
        var prompt = CodeReviewPrompt.Build(request.Code, request.Language, request.Context);

        var sw = Stopwatch.StartNew();
        var rawResponse = await provider.CompleteAsync(prompt, maxTokens: 4096, ct);
        sw.Stop();

        logger.LogDebug("AI review completed in {Ms}ms by {Provider}", sw.ElapsedMilliseconds, provider.ProviderName);

        return ParseResponse(rawResponse, sw.ElapsedMilliseconds);
    }

    private CodeReviewResultDto ParseResponse(string raw, long durationMs)
    {
        try
        {
            // 模型有时会在 JSON 前后输出 markdown 代码块，去掉
            var json = ExtractJson(raw);
            var parsed = JsonSerializer.Deserialize<AiReviewPayload>(json, JsonOpts)
                         ?? throw new JsonException("反序列化结果为 null");

            return new CodeReviewResultDto
            {
                Summary = parsed.Summary,
                Score = Math.Clamp(parsed.Score, 0, 100),
                Issues = parsed.Issues.Select(i => new ReviewIssueDto
                {
                    Severity = i.Severity,
                    Category = i.Category,
                    Line = i.Line,
                    Message = i.Message,
                    Suggestion = i.Suggestion,
                }).ToList(),
                AiProvider = provider.ProviderName,
                AiModel = provider.ModelName,
                DurationMs = (int)durationMs,
            };
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to parse AI response, returning raw as summary");

            return new CodeReviewResultDto
            {
                Summary = raw.Length > 500 ? raw[..500] : raw,
                Score = 0,
                AiProvider = provider.ProviderName,
                AiModel = provider.ModelName,
                DurationMs = (int)durationMs,
            };
        }
    }

    private static string ExtractJson(string text)
    {
        var start = text.IndexOf('{');
        var end = text.LastIndexOf('}');
        if (start < 0 || end < 0 || end <= start)
            throw new JsonException("No JSON object found in response");
        return text[start..(end + 1)];
    }

    // 内部反序列化模型（与 prompt 中要求的 JSON 结构对应）
    private sealed class AiReviewPayload
    {
        public string Summary { get; set; } = string.Empty;
        public int Score { get; set; }
        public List<AiIssue> Issues { get; set; } = [];
    }

    private sealed class AiIssue
    {
        public IssueSeverity Severity { get; set; }
        public IssueCategory Category { get; set; }
        public int? Line { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? Suggestion { get; set; }
    }
}
