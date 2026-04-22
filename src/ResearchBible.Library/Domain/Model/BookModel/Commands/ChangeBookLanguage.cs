using MediatR;

namespace ResearchBible.Library.Domain.Commands;

public sealed class ChangeBookLanguage : IRequest
{
    public required BookId BookId { get; init; }
    public required string? Language { get; init; }
}