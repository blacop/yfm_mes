namespace YFM.API.Middleware;

/// <summary>多租户中间件：从 Header X-Tenant-Code 或 JWT claim 注入租户上下文（仅日志用，实际值由 CurrentUserService 从 JWT 读）</summary>
public class TenantMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.Headers.TryGetValue("X-Tenant-Code", out var tenantCode))
        {
            context.Items["TenantCode"] = tenantCode.ToString();
        }
        await next(context);
    }
}
