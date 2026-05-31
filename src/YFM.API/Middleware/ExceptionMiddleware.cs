using System.Text.Json;
using FluentValidation;
using YFM.Application.Common.Models;

namespace YFM.API.Middleware;

/// <summary>全局异常处理，统一返回 Result 格式</summary>
public class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (ValidationException ex)
        {
            var errors = ex.Errors.Select(e => e.ErrorMessage);
            await WriteErrorAsync(context, 400, string.Join("; ", errors));
        }
        catch (UnauthorizedAccessException)
        {
            await WriteErrorAsync(context, 401, "未授权");
        }
        catch (KeyNotFoundException ex)
        {
            await WriteErrorAsync(context, 404, ex.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception");
            await WriteErrorAsync(context, 500, "服务器内部错误");
        }
    }

    private static async Task WriteErrorAsync(HttpContext context, int code, string message)
    {
        context.Response.StatusCode = code;
        context.Response.ContentType = "application/json";
        var result = Result.Fail(message, code);
        await context.Response.WriteAsync(
            JsonSerializer.Serialize(result, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
    }
}
