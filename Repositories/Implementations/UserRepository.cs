using Microsoft.EntityFrameworkCore;
using TelaDeLogin.Data;
using TelaDeLogin.Models;
using TelaDeLogin.Repositories.Implementations;

namespace TelaDeLogin.Repositories.Interfaces;

public class UserRepository : IUserRepository
{
    private readonly TelaDeLoginContext _context;

    public UserRepository(TelaDeLoginContext context)
    {
        _context = context;
    }
    
    public async Task CreateUserAsync(User user)
    {
        await _context.User.AddAsync(user);
    }

    public async Task<User?> GetUserAsync(string email)
    {
        return await _context.User.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<User?> GetUserByIdAsync(int id)
    {
        return await _context.User.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id);
    }
}