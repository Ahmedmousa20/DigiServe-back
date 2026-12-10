using System.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace Infrastructure.Interfaces;

public interface IUnitOfWork : IDisposable, IAsyncDisposable
{
    void SaveChanges();
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task<IDbContextTransaction> BeginTransactionAsync(
        IsolationLevel isolationLevel,
        CancellationToken cancellationn = default
    );

    Task<int> SaveChangesAsyncForServicesMigrate(CancellationToken cancellationToken = default);
    Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationn = default);

    Task<bool> SaveChangesAsync(int modifiedRows, CancellationToken cancellationToken = default);
}
