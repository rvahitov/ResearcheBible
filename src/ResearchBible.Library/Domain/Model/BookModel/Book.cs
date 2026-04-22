using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Runtime.CompilerServices;
using ResearchBible.Library.Domain.ValueObject;
using ResearchBible.Library.Exceptions;

namespace ResearchBible.Library.Domain;

public sealed class Book : AggregateRoot<BookId>
{
    private ImmutableHashSet<string> _authors;
    private ImmutableDictionary<uint, Chapter> _chapters;

    public Book(
        BookId id,
        string title,
        string? language,
        IReadOnlySet<string> authors,
        IReadOnlyCollection<Chapter> chapters,
        uint version
    ) : base(id)
    {
        CheckBookId(id);
        CheckBookTitle(title);
        CheckBookLanguage(language);
        _authors = [];
        foreach (var author in authors)
        {
            CheckBookAuthor(author);
            _authors = _authors.Add(author);
        }

        _chapters = [];
        foreach (var c in chapters)
        {
            CheckChapterNumber(c.ChapterNumber);
            CheckChapterTitle(c.Title);
            CheckChapterDoesNotExist(c.ChapterNumber);
            _chapters = _chapters.Add(c.ChapterNumber, c);
        }

        Title = title;
        Language = language;
        Version = version;
    }

    internal Book() : base(BookId.Empty)
    {
        Title = string.Empty;
        Language = null;
        _authors = [];
        _chapters = [];
    }

    public string Title { get; private set; }
    public string? Language { get; private set; }
    public IReadOnlyCollection<string> Authors => _authors;
    public IReadOnlyCollection<Chapter> Chapters => [.._chapters.Values.OrderBy(c => c.ChapterNumber)];

    public void Create(BookId id, string title, string? language, IReadOnlySet<string> authors)
    {
        CheckIsNew();
        CheckBookId(id);
        CheckBookTitle(title);
        CheckBookLanguage(language);
        _authors = [];
        foreach (var author in authors)
        {
            CheckBookAuthor(author);
            _authors = _authors.Add(author);
        }

        Id = id;
        Title = title;
        Language = language;
        Version = 1;
    }

    public void ChangeLanguage(string? language)
    {
        CheckIsNotNew();
        CheckBookLanguage(language);
        if (string.Equals(Language, language)) return;
        Language = language;
        Version++;
    }

    public void AddAuthor(string author)
    {
        CheckIsNotNew();
        CheckBookAuthor(author);
        if (_authors.Contains(author)) return;
        _authors = _authors.Add(author);
        Version++;
    }

    public void RemoveAuthor(string author)
    {
        CheckIsNotNew();
        if (!_authors.Contains(author)) return;
        _authors = _authors.Remove(author);
        Version++;
    }

    public void AddChapter(Chapter chapter)
    {
        CheckIsNotNew();
        CheckChapterNumber(chapter.ChapterNumber);
        CheckChapterTitle(chapter.Title);
        CheckChapterDoesNotExist(chapter.ChapterNumber);
        _chapters = _chapters.Add(chapter.ChapterNumber, chapter);
        Version++;
    }

    public void ChangeChapterTitle(uint chapterNumber, string? title)
    {
        CheckIsNotNew();
        CheckChapterNumber(chapterNumber);
        CheckChapterTitle(title);
        var chapter = CheckChapterExists(chapterNumber);
        if (string.Equals(chapter.Title, title)) return;
        _chapters = _chapters.SetItem(chapterNumber, chapter with { Title = title });
        Version++;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void CheckIsNotNew()
    {
        if (IsNew) throw new IllegalStateException("Cannot update a book that does not exist.");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void CheckIsNew()
    {
        if (!IsNew) throw new IllegalStateException("Cannot create a book that already exists.");
    }

    private static void CheckBookId(BookId? bookId)
    {
        if (bookId is null) throw new IllegalStateException("Book ID cannot be null.");
        if (bookId == BookId.Empty) throw new IllegalStateException("Book ID cannot be empty.");
    }


    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void CheckBookTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new IllegalStateException("Book title cannot be null or blank.");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void CheckBookLanguage(string? language)
    {
        if (language is null) return;
        if (string.IsNullOrWhiteSpace(language))
            throw new IllegalStateException("Book language cannot be blank.");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void CheckBookAuthor(string author)
    {
        if (string.IsNullOrWhiteSpace(author))
            throw new IllegalStateException("Book author cannot be null or blank.");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void CheckChapterNumber(uint chapterNumber)
    {
        if (chapterNumber == 0) throw new IllegalStateException("Chapter number cannot be 0.");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void CheckChapterTitle(string? chapterTitle)
    {
        if (chapterTitle is null) return;
        if (string.IsNullOrWhiteSpace(chapterTitle)) throw new IllegalStateException("Chapter title cannot be blank.");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void CheckChapterDoesNotExist(uint chapterNumber)
    {
        if (_chapters.ContainsKey(chapterNumber))
            throw new IllegalStateException("Chapter already exists.");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private Chapter CheckChapterExists(uint chapterNumber) =>
        _chapters.TryGetValue(chapterNumber, out var chapter)
            ? chapter
            : throw new IllegalStateException("Chapter does not exist.");
}