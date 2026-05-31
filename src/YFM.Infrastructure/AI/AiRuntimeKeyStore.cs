namespace YFM.Infrastructure.AI;

/// <summary>运行时可热更新的 AI API Key 存储（单例）</summary>
public class AiRuntimeKeyStore
{
    private volatile string _apiKey = string.Empty;

    public string ApiKey => _apiKey;
    public bool HasKey => !string.IsNullOrWhiteSpace(_apiKey);

    public void SetApiKey(string key) => _apiKey = key?.Trim() ?? string.Empty;

    /// <summary>返回脱敏 Key（前4位 + *** + 后4位）</summary>
    public string MaskedKey()
    {
        if (!HasKey) return string.Empty;
        return _apiKey.Length <= 8
            ? new string('*', _apiKey.Length)
            : $"{_apiKey[..4]}{"*".PadRight(_apiKey.Length - 8, '*')}{_apiKey[^4..]}";
    }
}
