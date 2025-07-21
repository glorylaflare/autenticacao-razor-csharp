using TelaDeLogin.Repositories.Implementations;

namespace TelaDeLogin.Repositories;

public interface IUnitOfWork : IDisposable
{
    IUserRepository Users { get; }

    Task<int> CommitAsync();
}