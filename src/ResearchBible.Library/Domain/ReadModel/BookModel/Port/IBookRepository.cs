using System.Threading;
using System.Threading.Tasks;

namespace ResearchBible.Library.Domain.Port;

public interface IBookRepository
{
    Task<BookReadModel?> GetByIdAsync(BookId id, CancellationToken cancellationToken);
}