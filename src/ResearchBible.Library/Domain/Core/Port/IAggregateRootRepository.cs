using System.Threading;
using System.Threading.Tasks;

namespace ResearchBible.Library.Domain.Port;

public interface IAggregateRootRepository<TAggregateRoot, in TId>
    where TId : Identity
    where TAggregateRoot : AggregateRoot<TId>
{
    Task<IUnitOfWork> BeginUnitOfWorkAsync(CancellationToken cancellationToken); 
    Task<TAggregateRoot?> LoadAsync(TId id, CancellationToken cancellationToken);
    Task SaveAsync(TAggregateRoot aggregateRoot, CancellationToken cancellationToken);
}