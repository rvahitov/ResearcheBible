using System.Collections.Generic;
using MediatR;

namespace ResearchBible.Library.Domain.Commands;

public sealed class CreateBook : IRequest
{
    public required BookId BookId { get; init; }
    public required string Title { get; init; }
    public string? Language { get; init; }
    public required IReadOnlySet<string> Authors { get; init; }
}