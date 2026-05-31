using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using YFM.Application.Common.Interfaces;

namespace YFM.Infrastructure.Services;

/// <summary>从 JWT Claims 提取当前用户信息</summary>
public class CurrentUserService(IHttpContextAccessor accessor) : ICurrentUser
{
    private ClaimsPrincipal? User => accessor.HttpContext?.User;

    public string UserId => User?.FindFirstValue(ClaimTypes.NameIdentifier) ?? "system";
    public string UserName => User?.FindFirstValue(ClaimTypes.Name) ?? "system";
    public string TenantCode => User?.FindFirstValue("tenant_code") ?? "default";
    public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;
}
