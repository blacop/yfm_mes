using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using YFM.Application.Features.CodeReview.Interfaces;

namespace YFM.Infrastructure.AI.Providers;

/// <summary>
/// 阿里云百炼 DashScope Provider
/// 使用 OpenAI 兼容模式：https://dashscope.aliyuncs.com/compatible-mode/v1/chat/completions
/// </summary>
public class DashScopeProvider(
    HttpClient httpClient,
    IOptions<AiSettings> options,
    AiRuntimeKeyStore keyStore) : IAiProvider
{
    private readonly DashScopeOptions _opts = options.Value.DashScope;

    public string ProviderName => "阿里云百炼";
    public string ModelName => _opts.Model;

    public async Task<string> CompleteAsync(string prompt, int maxTokens = 4096, CancellationToken ct = default)
    {
        var apiKey = keyStore.HasKey ? keyStore.ApiKey : _opts.ApiKey;

        if (string.IsNullOrWhiteSpace(apiKey))
            throw new InvalidOperationException("DashScope API Key 未配置，请在代码审查页面输入 API Key。");

        var requestBody = new
        {
            model = _opts.Model,
            max_tokens = maxTokens,
            messages = new[] { new { role = "user", content = prompt } }
        };

        using var req = new HttpRequestMessage(HttpMethod.Post, "/compatible-mode/v1/chat/completions")
        {
            Content = JsonContent.Create(requestBody)
        };
        req.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);

        using var response = await httpClient.SendAsync(req, ct);

        if (!response.IsSuccessStatusCode)
        {
            var err = await response.Content.ReadAsStringAsync(ct);
            throw new HttpRequestException($"DashScope 请求失败 ({(int)response.StatusCode}): {err}");
        }

        var json = await response.Content.ReadAsStringAsync(ct);
        var doc = JsonDocument.Parse(json);

        return doc.RootElement
                  .GetProperty("choices")[0]
                  .GetProperty("message")
                  .GetProperty("content")
                  .GetString() ?? string.Empty;
    }
}
