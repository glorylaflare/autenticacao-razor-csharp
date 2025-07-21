
using Microsoft.EntityFrameworkCore.ChangeTracking;
using TelaDeLogin.Models;

namespace TelaDeLogin.Repositories.Implementations;

public interface IUserRepository
{
    Task CreateUserAsync(User user);
    
    Task<User> GetUserAsync(string email);
    
    Task<User> GetUserByIdAsync(int id);
}