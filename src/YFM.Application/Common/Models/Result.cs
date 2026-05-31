namespace YFM.Application.Common.Models;

/// <summary>统一 API 响应包装</summary>
public class Result<T>
{
    public bool Success { get; private init; }
    public string? Message { get; private init; }
    public T? Data { get; private init; }
    public int Code { get; private init; }

    public static Result<T> Ok(T data, string? message = null) =>
        new() { Success = true, Data = data, Code = 200, Message = message };

    public static Result<T> Fail(string message, int code = 400) =>
        new() { Success = false, Message = message, Code = code };
}

public class Result
{
    public bool Success { get; private init; }
    public string? Message { get; private init; }
    public int Code { get; private init; }

    public static Result Ok(string? message = null) =>
        new() { Success = true, Code = 200, Message = message };

    public static Result Fail(string message, int code = 400) =>
        new() { Success = false, Message = message, Code = code };
}
