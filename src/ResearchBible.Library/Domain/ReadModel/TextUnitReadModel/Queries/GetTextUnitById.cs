using MediatR;

namespace ResearchBible.Library.Domain.Queries;

public sealed class GetTextUnitById : IRequest<TextUnitReadModel?>
{
    public required TextUnitId TextUnitId { get; init; }
}