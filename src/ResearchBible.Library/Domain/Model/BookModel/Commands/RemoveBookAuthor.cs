using MediatR;

namespace ResearchBible.Library.Domain.Commands;

public sealed class RemoveBookAuthor : IRequest
{
    public required BookId BookId { get; init; }
    public required string Author { get; init; }
}