using MediatR;

namespace ResearchBible.Library.Domain.Commands;

public sealed class AddBookAuthor : IRequest
{
    public required BookId BookId { get; init; }
    public required string Author { get; init; }
}