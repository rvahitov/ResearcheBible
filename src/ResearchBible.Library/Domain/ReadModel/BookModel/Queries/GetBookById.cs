using MediatR;

namespace ResearchBible.Library.Domain.Queries;

public sealed class GetBookById : IRequest<BookReadModel?>
{
    public required BookId BookId { get; init; }
}