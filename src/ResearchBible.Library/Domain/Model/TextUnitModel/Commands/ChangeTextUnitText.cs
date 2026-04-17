using MediatR;

namespace ResearchBible.Library.Domain.Commands;

public sealed class ChangeTextUnitText : IRequest
{
    public required TextUnitId TextUnitId { get; init; }
    public required string NewText { get; init; }
}