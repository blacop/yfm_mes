using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using YFM.Application.Features.CodeReview.Interfaces;

namespace YFM.Infrastructure.AI.Providers;

/// <summary>Ollama 本地模型实现（备用，数据不出内网）</summary>
public class OllamaProvider(HttpClient httpClient, IOptions<AiSettings> options) : IAiProvider
{
    private readonly OllamaOptions _opts = options.Value.Ollama;

    public string ProviderName => "Ollama";
    public string ModelName => _opts.Model;

    public async Task<string> CompleteAsync(string prompt, int maxTokens = 4096, CancellationToken ct = default)
    {
        var requestBody = new
        {
            model = _opts.Model,
            prompt,
            stream = false,
            options = new { num_predict = maxTokens }
        };

        using var response = await httpClient.PostAsJsonAsync("/api/generate", requestBody, ct);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(ct);
        var doc = JsonDocument.Parse(json);
        return doc.RootElement.GetProperty("response").GetString() ?? string.Empty;
    }
}
