namespace YFM.Domain.Entities.AI;

/// <summary>AI 代码审查历史记录</summary>
public class CodeReviewRecord : BaseEntity
{
    public string Language { get; set; } = default!;
    public string CodeSnippet { get; set; } = default!;
    public string? Context { get; set; }
    public string AiProvider { get; set; } = default!;
    public string AiModel { get; set; } = default!;
    public int Score { get; set; }
    public string Summary { get; set; } = default!;
    public string IssuesJson { get; set; } = default!;  // 序列化后的 issue 列表
    public int CriticalCount { get; set; }
    public int WarningCount { get; set; }
    public int InfoCount { get; set; }
    public int DurationMs { get; set; }
}
