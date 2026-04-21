using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using ResearchBible.Library.Domain.ValueObject;
using ResearchBible.Library.Exceptions;

namespace ResearchBible.Library.Domain;

public sealed class Book : AggregateRoot<BookId>
{
    private ImmutableHashSet<string> _authors;
    private ImmutableList<Chapter> _chapters;

    public Book(
        BookId id,
        string title,
        string? language,
        IReadOnlyCollection<string> authors,
        IReadOnlyCollection<Chapter> chapters,
        uint version
    ) : base(id)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new IllegalStateException("Book title cannot be null or whitespace.");
        if (language is not null && string.IsNullOrWhiteSpace(language))
            throw new IllegalStateException("Book language cannot be whitespace.");
        if (authors.Any(string.IsNullOrWhiteSpace))
        {
            throw new IllegalStateException("Book author cannot be null or whitespace.");
        }

        Title = title;
        Language = language;
        _authors = [..authors];
        _chapters = [..chapters];
        Version = version;
    }

    public Book() : base(BookId.Empty)
    {
        Title = string.Empty;
        Language = null;
        _authors = [];
        _chapters = [];
    }

    public string Title { get; private set; }
    public string? Language { get; private set; }
    public IReadOnlyCollection<string> Authors => _authors;
    public IReadOnlyCollection<Chapter> Chapters => _chapters;
}