using TelaDeLogin.Data;
using TelaDeLogin.Repositories.Implementations;
using TelaDeLogin.Repositories.Interfaces;

namespace TelaDeLogin.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly TelaDeLoginContext _context;
    public IUserRepository Users { get; }

    public UnitOfWork(TelaDeLoginContext context)
    {
        _context = context;
        Users = new UserRepository(_context);
    }

    public async Task<int> CommitAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}