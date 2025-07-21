using TelaDeLogin.Dtos;
using TelaDeLogin.Models;

namespace TelaDeLogin.Services.Interfaces;

public interface IUserService
{
    Task CreateAccountAsync(UserCreateDto dto);
    
    Task<User?> ValidateAsync(UserReadDto dto);
    
    Task<User?> GetByIdAsync(int id); 
}