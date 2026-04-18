using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ResearchBible.Library.Domain;
using ResearchBible.Library.Domain.Port;
using ResearchBible.Library.EntityFramework.Entities;
using ResearchBible.Library.Exceptions;

namespace ResearchBible.Library.EntityFramework.Port;

internal sealed class TextUnitRepository :
    IAggregateRootRepository<TextUnit, TextUnitId>,
    ITextUnitRepository
{
    private readonly LibraryDataContext _dataContext;

    public TextUnitRepository(LibraryDataContext dataContext)
    {
        ArgumentNullException.ThrowIfNull(dataContext);
        _dataContext = dataContext;
    }

    public async Task<IUnitOfWork> StartUnitOfWorkAsync(CancellationToken cancellationToken)
    {
        var transaction = await _dataContext.Database.BeginTransactionAsync(cancellationToken);
        return new UnitOfWork(transaction);
    }

    public async Task<TextUnit?> LoadAsync(TextUnitId id, CancellationToken cancellationToken)
    {
        var entity = await _dataContext.TextUnits.FindAsync([id], cancellationToken);
        return entity?.ToDomainModel();
    }

    public async Task SaveAsync(TextUnit aggregateRoot, CancellationToken cancellationToken)
    {
        try
        {
            var entity = await _dataContext.TextUnits.FindAsync([aggregateRoot.Id], cancellationToken);
            bool hasChanges;
            if (entity is null)
            {
                entity = TextUnitEntity.FromDomainModel(aggregateRoot);
                _dataContext.TextUnits.Add(entity);
                hasChanges = true;
            }
            else
            {
                entity.ApplyDomainModel(aggregateRoot);
                var entry = _dataContext.Entry(entity);
                hasChanges = entry.State == EntityState.Modified;
                var version = entry.Properties.FirstOrDefault(p => p.Metadata.Name == nameof(TextUnitEntity.Version));
                if (version is not { IsModified: true })
                    throw new VersionNotChangedException();
            }

            if (!hasChanges) return;
            await _dataContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException e)
        {
            throw new OptimisticConcurrencyException("Failed to save text unit due to a concurrency conflict.", e);
        }
    }

    public async Task<TextUnitReadModel?> GetByIdAsync(TextUnitId id, CancellationToken token)
    {
        var entity = await _dataContext.TextUnits
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, token);
        return entity?.ToReadModel();
    }
}