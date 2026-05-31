namespace YFM.Infrastructure.AI;

/// <summary>AI 服务配置（从 appsettings 绑定）</summary>
public class AiSettings
{
    public const string SectionName = "Ai";

    /// <summary>当前激活的 Provider，可选值: DashScope | Claude | AzureOpenAi | Ollama</summary>
    public string ActiveProvider { get; set; } = "DashScope";

    public DashScopeOptions DashScope { get; set; } = new();
    public ClaudeOptions Claude { get; set; } = new();
    public AzureOpenAiOptions AzureOpenAi { get; set; } = new();
    public OllamaOptions Ollama { get; set; } = new();
}

public class DashScopeOptions
{
    /// <summary>API Key（可留空，在前端页面输入后通过运行时接口注入）</summary>
    public string ApiKey { get; set; } = string.Empty;
    /// <summary>模型名称，推荐 qwen-max / qwen-plus / qwen-turbo</summary>
    public string Model { get; set; } = "qwen-max";
    public string BaseUrl { get; set; } = "https://dashscope.aliyuncs.com";
}

public class ClaudeOptions
{
    public string ApiKey { get; set; } = string.Empty;
    public string Model { get; set; } = "claude-sonnet-4-6";
    public string BaseUrl { get; set; } = "https://api.anthropic.com";
    public string ApiVersion { get; set; } = "2023-06-01";
}

public class AzureOpenAiOptions
{
    public string Endpoint { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
    public string DeploymentName { get; set; } = "gpt-4";
}

public class OllamaOptions
{
    public string BaseUrl { get; set; } = "http://localhost:11434";
    public string Model { get; set; } = "deepseek-coder";
}
