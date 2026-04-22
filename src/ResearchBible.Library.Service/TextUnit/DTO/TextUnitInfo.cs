using System;

namespace ResearchBible.Library.Service.TextUnit.DTO;

public sealed class TextUnitInfo
{
    public required Guid Id { get; init; }
    public required Guid BookId { get; init; }
    public required uint ChapterNumber { get; init; }
    public required uint TextUnitNumber { get; init; }
    public required string Text { get; init; }
}