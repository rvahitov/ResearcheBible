using ResearchBible.Library.Exceptions;

namespace ResearchBible.Library.Domain;

public sealed class TextUnit : AggregateRoot<TextUnitId>
{
    internal TextUnit() : base(TextUnitId.Empty)
    {
    }

    public TextUnit(
        TextUnitId id,
        BookId bookId,
        uint chapterNumber,
        uint textUnitNumber,
        string text,
        uint version
    ) : base(id)
    {
        if (bookId is null || bookId == BookId.Empty)
            throw new IllegalStateException("Book ID cannot be null or empty.");
        if (chapterNumber == 0)
            throw new IllegalStateException("Chapter number cannot be 0.");
        if (textUnitNumber == 0)
            throw new IllegalStateException("Text unit number cannot be 0.");
        if (string.IsNullOrWhiteSpace(text))
            throw new IllegalStateException("Text unit text cannot be null or whitespace.");
        if (id != TextUnitId.Factory.NewDeterministic(bookId, chapterNumber, textUnitNumber))
            throw new IllegalStateException(
                "Text unit ID does not match the book ID, chapter number, and text unit number."
            );
        if (version == 0)
            throw new IllegalStateException("Text unit version cannot be 0.");
        BookId = bookId;
        ChapterNumber = chapterNumber;
        TextUnitNumber = textUnitNumber;
        Text = text;
        Version = version;
    }

    public BookId BookId { get; private set; } = BookId.Empty;
    public uint ChapterNumber { get; private set; }
    public uint TextUnitNumber { get; private set; }
    public string Text { get; private set; } = string.Empty;

    public void Create(BookId bookId, uint chapterNumber, uint textUnitNumber, string text)
    {
        if (!IsNew) throw new IllegalStateException("Cannot create a text unit that already exists.");
        if (bookId is null || bookId == BookId.Empty)
            throw new IllegalStateException("Book ID cannot be null or empty.");
        if (chapterNumber == 0)
            throw new IllegalStateException("Chapter number cannot be 0.");
        if (textUnitNumber == 0)
            throw new IllegalStateException("Text unit number cannot be 0.");
        if (string.IsNullOrWhiteSpace(text))
            throw new IllegalStateException("Text unit text cannot be null or whitespace.");
        Id = TextUnitId.Factory.NewDeterministic(bookId, chapterNumber, textUnitNumber);
        BookId = bookId;
        ChapterNumber = chapterNumber;
        TextUnitNumber = textUnitNumber;
        Text = text;
        Version = 1;
    }

    public void ChangeText(string newText)
    {
        if (IsNew) throw new IllegalStateException("Cannot change text of a text unit that does not exist.");
        if (string.IsNullOrWhiteSpace(newText))
            throw new IllegalStateException("Text unit text cannot be null or whitespace.");
        if (Text == newText) return;
        Text = newText;
        Version++;
    }
}