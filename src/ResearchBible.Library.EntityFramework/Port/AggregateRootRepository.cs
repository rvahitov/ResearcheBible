using System;
using System.Threading;
using System.Threading.Tasks;
using ResearchBible.Library.Domain;
using ResearchBible.Library.Domain.Port;

namespace ResearchBible.Library.EntityFramework.Port;

internal abstract class AggregateRootRepository<TAggregateRoot, TId> :
    IAggregateRootRepository<TAggregateRoot, TId>
    where TId : Identity
    where TAggregateRoot : AggregateRoot<TId>
{
    protected readonly LibraryDataContext _dataContext;

    protected AggregateRootRepository(LibraryDataContext dataContext)
    {
        ArgumentNullException.ThrowIfNull(dataContext);
        _dataContext = dataContext;
    }

    public virtual async Task<IUnitOfWork> BeginUnitOfWorkAsync(CancellationToken cancellationToken)
    {
        var transaction = await _dataContext.Database.BeginTransactionAsync(cancellationToken);
        return new UnitOfWork(transaction);
    }

    public abstract Task<TAggregateRoot?> LoadAsync(TId id, CancellationToken cancellationToken);
    public abstract Task SaveAsync(TAggregateRoot aggregateRoot, CancellationToken cancellationToken);
}