using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YFM.Application.Common.Models;
using YFM.Infrastructure.Identity;

namespace YFM.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(JwtService jwtService) : ControllerBase
{
    private static readonly Dictionary<string, (string PasswordHash, string Name, string TenantCode)> Users = new()
    {
        ["admin"] = (BCrypt.Net.BCrypt.HashPassword("admin123"), "管理员", "100.02"),
    };

    [AllowAnonymous]
    [HttpPost("login")]
    public Result<LoginResultDto> Login([FromBody] LoginDto dto)
    {
        if (!Users.TryGetValue(dto.UserName, out var user))
            return Result<LoginResultDto>.Fail("用户名或密码错误");

        if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            return Result<LoginResultDto>.Fail("用户名或密码错误");

        var token = jwtService.GenerateToken(dto.UserName, user.Name, user.TenantCode);
        return Result<LoginResultDto>.Ok(new LoginResultDto
        {
            Token = token,
            UserName = user.Name,
            TenantCode = user.TenantCode,
        });
    }

    [HttpGet("me")]
    public IActionResult Me() => Ok(new
    {
        User.Identity!.Name,
        Claims = User.Claims.Select(c => new { c.Type, c.Value }),
    });
}

public class LoginDto
{
    public string UserName { get; set; } = default!;
    public string Password { get; set; } = default!;
}

public class LoginResultDto
{
    public string Token { get; set; } = default!;
    public string UserName { get; set; } = default!;
    public string TenantCode { get; set; } = default!;
}
