namespace YFM.Infrastructure.AI.Prompts;

/// <summary>代码审查 Prompt 模板</summary>
public static class CodeReviewPrompt
{
    public static string Build(string code, string language, string? context)
    {
        var contextBlock = string.IsNullOrWhiteSpace(context)
            ? string.Empty
            : $"\n\n**审查背景**：{context}";

        // $$""" 使用双大括号 {{expr}} 做插值，单个 { } 作为字面量
        return $$"""
            你是一名资深 {{language}} 代码审查专家。请对以下代码进行全面审查，重点关注：
            1. 安全漏洞（SQL 注入、XSS、权限绕过等）
            2. 架构合规性（SOLID 原则、分层规范）
            3. 业务逻辑错误（空指针、边界条件、并发问题）
            4. 性能问题（N+1 查询、不必要的循环、内存泄漏）
            5. 代码规范（命名、注释、魔法值）{{contextBlock}}

            **待审查代码**（{{language}}）：
            ```{{language}}
            {{code}}
            ```

            请严格按照以下 JSON 格式返回审查结果，不要输出任何 JSON 以外的内容：
            {
              "summary": "整体评价（1-2句话）",
              "score": <0-100的整数评分>,
              "issues": [
                {
                  "severity": "Critical|Warning|Info",
                  "category": "Security|Architecture|Logic|Performance|Style|NullSafety|Other",
                  "line": <行号或null>,
                  "message": "问题描述",
                  "suggestion": "修改建议"
                }
              ]
            }

            severity 说明：
            - Critical：必须修复，存在安全或重大逻辑缺陷
            - Warning：建议修复，影响质量或可维护性
            - Info：可选优化，轻微规范问题
            """;
    }
}
