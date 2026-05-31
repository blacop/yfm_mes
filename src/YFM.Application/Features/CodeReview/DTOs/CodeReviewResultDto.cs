namespace YFM.Application.Features.CodeReview.DTOs;

public class CodeReviewResultDto
{
    public string Summary { get; set; } = default!;

    /// <summary>综合评分 0-100</summary>
    public int Score { get; set; }

    public List<ReviewIssueDto> Issues { get; set; } = [];

    public string AiProvider { get; set; } = default!;
    public string AiModel { get; set; } = default!;
    public int DurationMs { get; set; }

    public int CriticalCount => Issues.Count(i => i.Severity == IssueSeverity.Critical);
    public int WarningCount  => Issues.Count(i => i.Severity == IssueSeverity.Warning);
    public int InfoCount     => Issues.Count(i => i.Severity == IssueSeverity.Info);
}

public class ReviewIssueDto
{
    public IssueSeverity Severity { get; set; }
    public IssueCategory Category { get; set; }
    public int? Line { get; set; }
    public string Message { get; set; } = default!;
    public string? Suggestion { get; set; }
}

public enum IssueSeverity { Critical, Warning, Info }
public enum IssueCategory  { Security, Architecture, Logic, Performance, Style, NullSafety, Other }
