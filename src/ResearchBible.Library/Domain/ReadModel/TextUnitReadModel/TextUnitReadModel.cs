namespace ResearchBible.Library.Domain;

public sealed class TextUnitReadModel
{
    public required TextUnitId Id { get; init; }
    public required BookId BookId { get; init; }
    public required uint ChapterNumber { get; init; }
    public required uint TextUnitNumber { get; init; }
    public required string Text { get; init; }
}