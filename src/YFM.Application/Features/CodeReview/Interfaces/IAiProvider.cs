namespace YFM.Application.Features.CodeReview.Interfaces;

/// <summary>AI 大模型抽象接口，新增模型只需实现此接口并注入</summary>
public interface IAiProvider
{
    string ProviderName { get; }
    string ModelName { get; }

    /// <summary>单轮对话，返回模型原始文本响应</summary>
    Task<string> CompleteAsync(string prompt, int maxTokens = 4096, CancellationToken ct = default);
}
