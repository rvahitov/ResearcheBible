using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Storage;
using ResearchBible.Library.Domain.Port;

namespace ResearchBible.Library.EntityFramework.Port;

internal sealed class UnitOfWork : IUnitOfWork
{
    private bool _disposed;
    private readonly IDbContextTransaction _transaction;

    public UnitOfWork(IDbContextTransaction transaction)
    {
        ArgumentNullException.ThrowIfNull(transaction);
        _transaction = transaction;
    }

    public async ValueTask DisposeAsync()
    {
        if (!_disposed) return;
        _disposed = true;
        await _transaction.DisposeAsync();
    }

    public Task CommitAsync(CancellationToken cancellationToken)
    {
        return _disposed
            ? throw new ObjectDisposedException(nameof(UnitOfWork))
            : _transaction.CommitAsync(cancellationToken);
    }
}