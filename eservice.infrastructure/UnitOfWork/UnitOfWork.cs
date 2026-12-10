using System.Data;
using Infrastructure.Interfaces;
using Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Infrastructure.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    readonly ApplicationDBContext _context;

    public UnitOfWork(ApplicationDBContext context) => _context = context;

    public void SaveChanges() => _context.SaveChanges();

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);

    public Task<int> SaveChangesAsyncForServicesMigrate(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsyncForServicesMigrate(cancellationToken);

    public Task<IDbContextTransaction> BeginTransactionAsync(
        IsolationLevel isolationLevel,
        CancellationToken cancellationToken = default
    ) => _context.Database.BeginTransactionAsync(IsolationLevel.Snapshot, cancellationToken);

    public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default) =>
        _context.Database.BeginTransactionAsync(cancellationToken);

    public void Dispose() => _context.Dispose();

    public ValueTask DisposeAsync() => _context.DisposeAsync();

    public async Task<bool> SaveChangesAsync(int modifiedRows, CancellationToken cancellationToken = default) =>
        (modifiedRows == (await _context.SaveChangesAsync(cancellationToken)));
}
