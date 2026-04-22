using System.Collections.Generic;
using ResearchBible.Library.Domain.ValueObject;

namespace ResearchBible.Library.Domain;

public sealed class BookReadModel
{
    public required BookId Id { get; init; }
    public required string Title { get; init; }
    public required string? Language { get; init; }
    public required IReadOnlyCollection<string> Authors { get; init; }
    public required IReadOnlyCollection<Chapter> Chapters { get; init; }
}