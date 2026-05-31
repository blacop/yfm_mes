using System.ComponentModel.DataAnnotations;

namespace YFM.Application.Features.CodeReview.DTOs;

public class CodeReviewRequestDto
{
    [Required]
    [MinLength(10, ErrorMessage = "代码内容过短")]
    public string Code { get; set; } = default!;

    /// <summary>编程语言，默认 csharp</summary>
    public string Language { get; set; } = "csharp";

    /// <summary>补充背景（如所在模块、审查重点）</summary>
    public string? Context { get; set; }
}
