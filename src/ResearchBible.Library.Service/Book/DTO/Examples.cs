using System;

namespace ResearchBible.Library.Service.Book.DTO;

public sealed class Examples
{
    public static readonly Guid BookId = TextUnit.DTO.Examples.BookId;
    public const string Title = "The Book of Example";
    public const string Language = "EN";
    public const string Author = "John Doe";
    public const string AddedAuthor = "Unknown";
    public const uint ChapterNumber = 1;
    public const string ChapterTitle = "Chapter 1";
    public const string NewChapterTitle = "The Chapter of Example";

    public static readonly CreateBookRequest CreateBookRequest = new()
    {
        BookId = BookId,
        Title = Title,
        Language = Language,
        Authors = [Author]
    };

    public static readonly GetBookByIdRequest GetBookByIdRequest = new()
    {
        Id = BookId
    };

    public static readonly AddBookAuthorRequest AddBookAuthorRequest = new()
    {
        BookId = BookId,
        Author = AddedAuthor
    };

    public static readonly RemoveBookAuthorRequest RemoveBookAuthorRequest = new()
    {
        BookId = BookId,
        Author = AddedAuthor
    };

    public static readonly AddBookChapterRequest AddBookChapterRequest = new()
    {
        BookId = BookId,
        Chapter = new ChapterInfo
        {
            Number = ChapterNumber,
            Title = ChapterTitle
        }
    };

    public static readonly ChangeBookChapterTitleRequest ChangeBookChapterTitleRequest = new()
    {
        BookId = BookId,
        ChapterNumber = ChapterNumber,
        NewTitle = NewChapterTitle
    };
}