using TelaDeLogin.Models;

namespace TelaDeLogin.Services.Interfaces;

public interface IAuthService
{
    Task AuthenticateUserAsync(User user);
}