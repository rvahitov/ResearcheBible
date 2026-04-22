using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ResearchBible.Library.Domain;
using ResearchBible.Library.Domain.Port;
using ResearchBible.Library.EntityFramework.Entities;
using ResearchBible.Library.Exceptions;

namespace ResearchBible.Library.EntityFramework.Port;

internal sealed class BookRepository(LibraryDataContext dataContext)
    : AggregateRootRepository<Book, BookId>(dataContext), IBookRepository
{
    public override async Task<Book?> LoadAsync(BookId id, CancellationToken cancellationToken)
    {
        var bookEntity = await _dataContext.Books
            .Include(b => b.Authors)
            .Include(b => b.Chapters)
            .SingleOrDefaultAsync(b => b.Id == id, cancellationToken);
        return bookEntity?.ToDomainModel();
    }

    public override async Task SaveAsync(Book aggregateRoot, CancellationToken cancellationToken)
    {
        try
        {
            var entity = await _dataContext.Books
                .Include(b => b.Authors)
                .Include(b => b.Chapters)
                .SingleOrDefaultAsync(b => b.Id == aggregateRoot.Id, cancellationToken);
            bool hasChanges;
            if (entity is null)
            {
                entity = BookEntity.FromDomainModel(aggregateRoot);
                await _dataContext.Books.AddAsync(entity, cancellationToken);
                hasChanges = true;
            }
            else
            {
                entity.ApplyDomainModel(aggregateRoot);
                var entry = _dataContext.Entry(entity);
                hasChanges = entry.State == EntityState.Modified;
                var version = entry.Properties.FirstOrDefault(p => p.Metadata.Name == nameof(BookEntity.Version));
                if (version is not { IsModified: true })
                    throw new VersionNotChangedException();
            }

            if (!hasChanges) return;
            await _dataContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException e)
        {
            throw new OptimisticConcurrencyException("Failed to save book due to a concurrency conflict.", e);
        }
    }

    public async Task<BookReadModel?> GetByIdAsync(BookId id, CancellationToken cancellationToken)
    {
        var entity = await _dataContext.Books
            .Include(b => b.Authors)
            .Include(b => b.Chapters)
            .SingleOrDefaultAsync(b => b.Id == id, cancellationToken);
        return entity?.ToReadModel();
    }
}