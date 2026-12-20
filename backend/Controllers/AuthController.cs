using System.Security.Claims;
using LabAccess.Api.Dtos;
using LabAccess.Api.Models;
using LabAccess.Api.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LabAccess.Api.Controllers;

// Вход (ЛР11). Способ один: HTTP cookie. Сервер после проверки пароля выдаёт cookie сессии,
// браузер сам присылает её в следующих запросах. JWT не используем.
[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly AuthService _auth;

    public AuthController(AuthService auth)
    {
        _auth = auth;
    }

    // POST /api/auth/login -> 200 и cookie, или 401
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(CurrentUserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<CurrentUserResponse>> Login([FromBody] LoginRequest dto)
    {
        var user = await _auth.CheckPasswordAsync(dto.Login!.Trim(), dto.Password!);
        if (user == null)
            return Problem(statusCode: 401, title: "Неверный логин или пароль");

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Login),
            new(ClaimTypes.Role, Lookup.RoleCode(user.RoleId)),   // код роли из справочника roles
            new("full_name", user.FullName)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

        return Ok(new CurrentUserResponse { Id = user.Id, Login = user.Login, FullName = user.FullName, Role = Lookup.RoleCode(user.RoleId) });
    }

    // POST /api/auth/logout -> 204, cookie удалена
    [HttpPost("logout")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return NoContent();
    }

    // GET /api/auth/me -> кто сейчас вошёл, или 401
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(CurrentUserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<CurrentUserResponse> Me()
    {
        var current = this.GetCurrentUser();
        return Ok(new CurrentUserResponse
        {
            Id = current.Id,
            Login = User.FindFirstValue(ClaimTypes.Name) ?? "",
            FullName = User.FindFirstValue("full_name") ?? "",
            Role = current.Role
        });
    }
}
