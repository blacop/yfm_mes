using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using YFM.Application.Features.CodeReview.Interfaces;

namespace YFM.Infrastructure.AI.Providers;

/// <summary>Claude API (Anthropic) 实现</summary>
public class ClaudeProvider(HttpClient httpClient, IOptions<AiSettings> options) : IAiProvider
{
    private readonly ClaudeOptions _opts = options.Value.Claude;

    public string ProviderName => "Claude";
    public string ModelName => _opts.Model;

    public async Task<string> CompleteAsync(string prompt, int maxTokens = 4096, CancellationToken ct = default)
    {
        var requestBody = new
        {
            model = _opts.Model,
            max_tokens = maxTokens,
            messages = new[] { new { role = "user", content = prompt } }
        };

        using var req = new HttpRequestMessage(HttpMethod.Post, "/v1/messages")
        {
            Content = JsonContent.Create(requestBody)
        };
        req.Headers.Add("x-api-key", _opts.ApiKey);
        req.Headers.Add("anthropic-version", _opts.ApiVersion);

        using var response = await httpClient.SendAsync(req, ct);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(ct);
        var doc = JsonDocument.Parse(json);

        return doc.RootElement
                  .GetProperty("content")[0]
                  .GetProperty("text")
                  .GetString() ?? string.Empty;
    }
}
