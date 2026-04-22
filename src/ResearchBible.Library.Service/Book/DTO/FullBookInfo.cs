using System;

namespace ResearchBible.Library.Service.Book.DTO;

public sealed class FullBookInfo
{
    public required Guid Id { get; init; }
    public required string Title { get; init; }
    public required string? Language { get; init; }
    public required string[] Authors { get; init; }
    public required ChapterInfo[] Chapters { get; init; }
}