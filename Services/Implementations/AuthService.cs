using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using TelaDeLogin.Models;
using TelaDeLogin.Services.Interfaces;

namespace TelaDeLogin.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuthService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task AuthenticateUserAsync(User user)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email)
        };
        
        var identity = new ClaimsIdentity(claims, "LoginCookie");
        var principal = new ClaimsPrincipal(identity);

        await _httpContextAccessor.HttpContext.SignInAsync("LoginCookie", principal);
    }
}