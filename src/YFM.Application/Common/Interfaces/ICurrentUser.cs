namespace YFM.Application.Common.Interfaces;

/// <summary>当前登录用户上下文</summary>
public interface ICurrentUser
{
    string UserId { get; }
    string UserName { get; }
    string TenantCode { get; }
    bool IsAuthenticated { get; }
}
