using MediatR;

namespace ResearchBible.Library.Domain.Commands;

public sealed class CreateTextUnit : IRequest<TextUnitId>
{
    public required BookId BookId { get; init; }
    public required uint ChapterNumber { get; init; }
    public required uint TextUnitNumber { get; init; }
    public required string Text { get; init; }
}