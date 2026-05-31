namespace YFM.Infrastructure.Identity;

/// <summary>JWT 配置（从 appsettings 绑定）</summary>
public class JwtSettings
{
    public const string SectionName = "Jwt";

    public string SecretKey { get; set; } = default!;
    public string Issuer { get; set; } = default!;
    public string Audience { get; set; } = default!;
    public int ExpiresMinutes { get; set; } = 480;
}
