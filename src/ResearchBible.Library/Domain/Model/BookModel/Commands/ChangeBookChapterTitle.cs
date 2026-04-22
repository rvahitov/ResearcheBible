using MediatR;

namespace ResearchBible.Library.Domain.Commands;

public sealed class ChangeBookChapterTitle : IRequest
{
    public required BookId BookId { get; init; }
    public required uint ChapterNumber { get; init; }
    public required string? NewTitle { get; init; }
}