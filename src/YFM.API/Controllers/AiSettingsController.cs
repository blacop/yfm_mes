using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using YFM.Application.Common.Models;
using YFM.Infrastructure.AI;

namespace YFM.API.Controllers;

/// <summary>AI 服务运行时配置（API Key 热更新）</summary>
[Microsoft.AspNetCore.Mvc.Route("api/ai-settings")]
public class AiSettingsController(
    AiRuntimeKeyStore keyStore,
    IOptions<AiSettings> options) : BaseController(null!)
{
    /// <summary>获取当前 AI 配置状态（Key 脱敏显示）</summary>
    [HttpGet]
    public Result<AiStatusDto> GetStatus()
    {
        var ai = options.Value;
        return Result<AiStatusDto>.Ok(new AiStatusDto
        {
            ActiveProvider = ai.ActiveProvider,
            Model = ai.DashScope.Model,
            HasKey = keyStore.HasKey || !string.IsNullOrWhiteSpace(ai.DashScope.ApiKey),
            MaskedKey = keyStore.HasKey
                ? keyStore.MaskedKey()
                : (string.IsNullOrWhiteSpace(ai.DashScope.ApiKey) ? string.Empty
                    : new string('*', Math.Min(ai.DashScope.ApiKey.Length, 8))),
        });
    }

    /// <summary>设置运行时 API Key（立即生效，重启后失效，需重新输入）</summary>
    [HttpPut("api-key")]
    public Result SetApiKey([FromBody] SetApiKeyRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.ApiKey))
            return Result.Fail("API Key 不能为空");

        keyStore.SetApiKey(request.ApiKey);
        return Result.Ok("API Key 已更新，即刻生效");
    }
}

public class AiStatusDto
{
    public string ActiveProvider { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public bool HasKey { get; set; }
    public string MaskedKey { get; set; } = string.Empty;
}

public class SetApiKeyRequest
{
    public string ApiKey { get; set; } = string.Empty;
}
