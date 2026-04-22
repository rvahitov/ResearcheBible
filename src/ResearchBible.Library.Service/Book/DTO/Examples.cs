using System;

namespace ResearchBible.Library.Service.Book.DTO;

public sealed class Examples
{
    public static readonly Guid BookId = TextUnit.DTO.Examples.BookId;
    public const string Title = "The Book of Example";
    public const string Language = "EN";
    public const string Author = "John Doe";
    public const string AddedAuthor = "Unknown";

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
}