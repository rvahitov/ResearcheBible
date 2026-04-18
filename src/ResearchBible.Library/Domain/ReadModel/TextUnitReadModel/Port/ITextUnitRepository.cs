using System.Threading;
using System.Threading.Tasks;

namespace ResearchBible.Library.Domain.Port;

public interface ITextUnitRepository
{
    public Task<TextUnitReadModel?> GetByIdAsync(TextUnitId id, CancellationToken token);
}