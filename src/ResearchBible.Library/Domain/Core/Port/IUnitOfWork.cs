using System;
using System.Threading;
using System.Threading.Tasks;

namespace ResearchBible.Library.Domain.Port;

public interface IUnitOfWork : IAsyncDisposable
{
    Task CommitAsync(CancellationToken cancellationToken);
}