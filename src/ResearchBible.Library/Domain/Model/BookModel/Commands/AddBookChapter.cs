using MediatR;
using ResearchBible.Library.Domain.ValueObject;

namespace ResearchBible.Library.Domain.Commands;

public sealed class AddBookChapter : IRequest
{
    public required BookId BookId { get; init; }
    public required Chapter Chapter { get; init; }
}