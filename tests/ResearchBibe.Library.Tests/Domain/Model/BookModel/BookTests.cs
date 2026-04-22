using System;
using System.Collections.Immutable;
using ResearchBible.Library.Domain;
using ResearchBible.Library.Domain.ValueObject;
using ResearchBible.Library.Exceptions;

namespace ResearchBible.Library.Tests.Domain;

public sealed class BookTests
{
    [Fact]
    public void CreateShouldFailWhenBookIdIsNull()
    {
        // Arrange
        var book = new Book();
        // Act & Assert
        var exception =
            Assert.Throws<IllegalStateException>(() =>
                book.Create(null!, "title", null, ImmutableHashSet<string>.Empty));
        Assert.Equal("Book ID cannot be null.", exception.Message);
    }

    [Fact]
    public void CreateShouldFailWhenBookIdIsEmpty()
    {
        // Arrange
        var book = new Book();
        // Act & Assert
        var exception =
            Assert.Throws<IllegalStateException>(() =>
                book.Create(BookId.Empty, "title", null, ImmutableHashSet<string>.Empty));
        Assert.Equal("Book ID cannot be empty.", exception.Message);
    }

    [Fact]
    public void CreateShouldFailWhenBookTitleIsNull()
    {
        // Arrange
        var book = new Book();
        var bookId = BookId.Factory.NewDeterministic("book");
        // Act & Assert
        var exception =
            Assert.Throws<IllegalStateException>(() =>
                book.Create(bookId, null!, null, ImmutableHashSet<string>.Empty));
        Assert.Equal("Book title cannot be null or blank.", exception.Message);
    }

    [Fact]
    public void CreateShouldFailWhenBookTitleIsEmpty()
    {
        // Arrange
        var book = new Book();
        var bookId = BookId.Factory.NewDeterministic("book");
        // Act & Assert
        var exception =
            Assert.Throws<IllegalStateException>(() =>
                book.Create(bookId, string.Empty, null, ImmutableHashSet<string>.Empty));
        Assert.Equal("Book title cannot be null or blank.", exception.Message);
    }

    [Fact]
    public void CreateShouldFailWhenBookTitleIsWhitespaces()
    {
        // Arrange
        var book = new Book();
        var bookId = BookId.Factory.NewDeterministic("book");
        // Act & Assert
        var exception =
            Assert.Throws<IllegalStateException>(() =>
                book.Create(bookId, "  ", null, ImmutableHashSet<string>.Empty));
        Assert.Equal("Book title cannot be null or blank.", exception.Message);
    }

    [Fact]
    public void CreateShouldFailWhenBookLanguageIsEmpty()
    {
        // Arrange
        var book = new Book();
        var bookId = BookId.Factory.NewDeterministic("book");
        // Act & Assert
        var exception =
            Assert.Throws<IllegalStateException>(() =>
                book.Create(bookId, "title", string.Empty, ImmutableHashSet<string>.Empty));
        Assert.Equal("Book language cannot be blank.", exception.Message);
    }

    [Fact]
    public void CreateShouldFailWhenBookLanguageIsWhitespaces()
    {
        // Arrange
        var book = new Book();
        var bookId = BookId.Factory.NewDeterministic("book");
        // Act & Assert
        var exception =
            Assert.Throws<IllegalStateException>(() =>
                book.Create(bookId, "title", "   ", ImmutableHashSet<string>.Empty));
        Assert.Equal("Book language cannot be blank.", exception.Message);
    }

    [Fact]
    public void CreateShouldFailWhenBookAuthorIsNull()
    {
        // Arrange
        var book = new Book();
        var bookId = BookId.Factory.NewDeterministic("book");
        var authors = ImmutableHashSet.Create((string)null!);
        // Act & Assert
        var exception =
            Assert.Throws<IllegalStateException>(() =>
                book.Create(bookId, "title", null, authors));
        Assert.Equal("Book author cannot be null or blank.", exception.Message);
    }

    [Fact]
    public void CreateShouldFailWhenBookAuthorIsEmpty()
    {
        // Arrange
        var book = new Book();
        var bookId = BookId.Factory.NewDeterministic("book");
        var authors = ImmutableHashSet.Create(string.Empty);
        // Act & Assert
        var exception =
            Assert.Throws<IllegalStateException>(() =>
                book.Create(bookId, "title", null, authors));
        Assert.Equal("Book author cannot be null or blank.", exception.Message);
    }

    [Fact]
    public void CreateShouldFailWhenBookAuthorIsWhitespaces()
    {
        // Arrange
        var book = new Book();
        var bookId = BookId.Factory.NewDeterministic("book");
        var authors = ImmutableHashSet.Create("   ");
        // Act & Assert
        var exception =
            Assert.Throws<IllegalStateException>(() =>
                book.Create(bookId, "title", null, authors));
        Assert.Equal("Book author cannot be null or blank.", exception.Message);
    }

    [Fact]
    public void CreateShouldSucceed()
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        const string title = "book";
        const string language = "ENG";
        const string author = "author";
        var authors = ImmutableHashSet.Create(author);
        var book = new Book();
        var bookVersion = book.Version;
        // Act
        book.Create(bookId, title, language, authors);
        // Assert
        Assert.Equal(bookId, book.Id);
        Assert.Equal(title, book.Title);
        Assert.Equal(language, book.Language);
        Assert.Single(book.Authors);
        Assert.Contains(author, book.Authors);
        Assert.Empty(book.Chapters);
        Assert.Equal(bookVersion + 1, book.Version);
    }

    [Fact]
    public void ConstructorShouldFailWhenBookIdIsNull()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            new Book(null!, "title", null, ImmutableHashSet<string>.Empty, [], 1)
        );
    }

    [Fact]
    public void ConstructorShouldFailWhenBookIdIsEmpty()
    {
        // Act & Assert
        var exception =
            Assert.Throws<IllegalStateException>(() =>
                new Book(BookId.Empty, "title", null, ImmutableHashSet<string>.Empty, [], 1)
            );
        Assert.Equal("Book ID cannot be empty.", exception.Message);
    }

    [Fact]
    public void ConstructorShouldFailWhenBookTitleIsNull()
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        // Act & Assert
        var exception =
            Assert.Throws<IllegalStateException>(() =>
                new Book(bookId, null!, null, ImmutableHashSet<string>.Empty, [], 1)
            );
        Assert.Equal("Book title cannot be null or blank.", exception.Message);
    }

    [Fact]
    public void ConstructorShouldFailWhenBookTitleIsEmpty()
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        // Act & Assert
        var exception =
            Assert.Throws<IllegalStateException>(() =>
                new Book(bookId, string.Empty, null, ImmutableHashSet<string>.Empty, [], 1)
            );
        Assert.Equal("Book title cannot be null or blank.", exception.Message);
    }

    [Fact]
    public void ConstructorShouldFailWhenBookTitleIsWhitespaces()
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        // Act & Assert
        var exception =
            Assert.Throws<IllegalStateException>(() =>
                new Book(bookId, "  ", null, ImmutableHashSet<string>.Empty, [], 1)
            );
        Assert.Equal("Book title cannot be null or blank.", exception.Message);
    }

    [Fact]
    public void ConstructorShouldFailWhenBookLanguageIsEmpty()
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        // Act & Assert
        var exception =
            Assert.Throws<IllegalStateException>(() =>
                new Book(bookId, "title", string.Empty, ImmutableHashSet<string>.Empty, [], 1)
            );
        Assert.Equal("Book language cannot be blank.", exception.Message);
    }

    [Fact]
    public void ConstructorShouldFailWhenBookLanguageIsWhitespaces()
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        // Act & Assert
        var exception =
            Assert.Throws<IllegalStateException>(() =>
                new Book(bookId, "title", "  ", ImmutableHashSet<string>.Empty, [], 1)
            );
        Assert.Equal("Book language cannot be blank.", exception.Message);
    }

    [Fact]
    public void ConstructorShouldFailWhenBookAuthorIsNull()
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        var authors = ImmutableHashSet.Create((string)null!);
        // Act & Assert
        var exception =
            Assert.Throws<IllegalStateException>(() =>
                new Book(bookId, "title", null, authors, [], 1)
            );
        Assert.Equal("Book author cannot be null or blank.", exception.Message);
    }

    [Fact]
    public void ConstructorShouldFailWhenBookAuthorIsEmpty()
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        var authors = ImmutableHashSet.Create(string.Empty);
        // Act & Assert
        var exception =
            Assert.Throws<IllegalStateException>(() =>
                new Book(bookId, "title", null, authors, [], 1)
            );
        Assert.Equal("Book author cannot be null or blank.", exception.Message);
    }

    [Fact]
    public void ConstructorShouldFailWhenBookAuthorIsWhitespaces()
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        var authors = ImmutableHashSet.Create("   ");
        // Act & Assert
        var exception =
            Assert.Throws<IllegalStateException>(() =>
                new Book(bookId, "title", null, authors, [], 1)
            );
        Assert.Equal("Book author cannot be null or blank.", exception.Message);
    }

    [Fact]
    public void ConstructorShouldFailWhenChapterNumberIsZero()
    {
        var bookId = BookId.Factory.NewDeterministic("book");
        var chapters = ImmutableList.Create(new Chapter(0, null));
        var authors = ImmutableHashSet<string>.Empty;
        // Act & Assert
        var exception =
            Assert.Throws<IllegalStateException>(() =>
                new Book(bookId, "title", null, authors, chapters, 1)
            );
        Assert.Equal("Chapter number cannot be 0.", exception.Message);
    }

    [Fact]
    public void ConstructorShouldFailWhenChapterTitleIsEmpty()
    {
        var bookId = BookId.Factory.NewDeterministic("book");
        var chapters = ImmutableList.Create(new Chapter(1, string.Empty));
        var authors = ImmutableHashSet<string>.Empty;
        // Act & Assert
        var exception =
            Assert.Throws<IllegalStateException>(() =>
                new Book(bookId, "title", null, authors, chapters, 1)
            );
        Assert.Equal("Chapter title cannot be blank.", exception.Message);
    }


    [Fact]
    public void ConstructorShouldFailWhenChapterTitleIsWhitespaces()
    {
        var bookId = BookId.Factory.NewDeterministic("book");
        var chapters = ImmutableList.Create(new Chapter(1, "   "));
        var authors = ImmutableHashSet<string>.Empty;
        // Act & Assert
        var exception =
            Assert.Throws<IllegalStateException>(() =>
                new Book(bookId, "title", null, authors, chapters, 1)
            );
        Assert.Equal("Chapter title cannot be blank.", exception.Message);
    }

    [Fact]
    public void ConstructorShouldSucceed()
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        const string title = "book";
        const string language = "ENG";
        const string author = "author";
        var authors = ImmutableHashSet.Create(author);
        // Act
        var book = new Book(bookId, title, language, authors, [], 1);
        // Assert
        Assert.Equal(bookId, book.Id);
        Assert.Equal(title, book.Title);
        Assert.Equal(language, book.Language);
        Assert.Single(book.Authors);
        Assert.Contains(author, book.Authors);
        Assert.Empty(book.Chapters);
        Assert.Equal(1u, book.Version);
    }

    [Fact]
    public void ChangeLanguageShouldFailWhenLanguageIsEmpty()
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        var book = new Book(bookId, "title", "ENG", ImmutableHashSet<string>.Empty, [], 1);
        // Act & Assert
        var exception =
            Assert.Throws<IllegalStateException>(() => book.ChangeLanguage(string.Empty));
        Assert.Equal("Book language cannot be blank.", exception.Message);
    }

    [Fact]
    public void ChangeLanguageShouldFailWhenLanguageIsWhitespaces()
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        var book = new Book(bookId, "title", "ENG", ImmutableHashSet<string>.Empty, [], 1);
        // Act & Assert
        var exception =
            Assert.Throws<IllegalStateException>(() => book.ChangeLanguage("  "));
        Assert.Equal("Book language cannot be blank.", exception.Message);
    }

    [Fact]
    public void ChangeLanguageShouldFailWhenBookIsNew()
    {
        // Arrange
        var book = new Book();
        // Act && Assert
        var exception = Assert.Throws<IllegalStateException>(() => book.ChangeLanguage("ENG"));
        Assert.Equal("Cannot update a book that does not exist.", exception.Message);
    }

    [Fact]
    public void ChangeLanguageShouldSucceed()
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        var book = new Book(bookId, "title", "ENG", ImmutableHashSet<string>.Empty, [], 1);
        // Act
        book.ChangeLanguage("RUS");
        Assert.Equal("RUS", book.Language);
        Assert.Equal(2u, book.Version);
    }

    [Fact]
    public void ChangeLanguageShouldNotChangeVersionWhenLanguageIsTheSame()
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        var book = new Book(bookId, "title", "ENG", ImmutableHashSet<string>.Empty, [], 1);
        // Act
        book.ChangeLanguage("ENG");
        Assert.Equal("ENG", book.Language);
        Assert.Equal(1u, book.Version);
    }

    [Fact]
    public void AddAuthorShouldFailWhenAuthorIsNull()
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        var book = new Book(bookId, "title", "ENG", ImmutableHashSet<string>.Empty, [], 1);
        // Act && Assert
        var exception = Assert.Throws<IllegalStateException>(() => book.AddAuthor(null!));
        Assert.Equal("Book author cannot be null or blank.", exception.Message);
    }

    [Fact]
    public void AddAuthorShouldFailWhenAuthorIsEmpty()
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        var book = new Book(bookId, "title", "ENG", ImmutableHashSet<string>.Empty, [], 1);
        // Act && Assert
        var exception = Assert.Throws<IllegalStateException>(() => book.AddAuthor(string.Empty));
        Assert.Equal("Book author cannot be null or blank.", exception.Message);
    }

    [Fact]
    public void AddAuthorShouldFailWhenAuthorIsWhitespaces()
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        var book = new Book(bookId, "title", "ENG", ImmutableHashSet<string>.Empty, [], 1);
        // Act && Assert
        var exception = Assert.Throws<IllegalStateException>(() => book.AddAuthor("   "));
        Assert.Equal("Book author cannot be null or blank.", exception.Message);
    }

    [Fact]
    public void AddAuthorShouldFailWhenBookIsNew()
    {
        // Arrange
        var book = new Book();
        // Act & Assert
        var exception = Assert.Throws<IllegalStateException>(() => book.AddAuthor("author"));
        Assert.Equal("Cannot update a book that does not exist.", exception.Message);
    }

    [Fact]
    public void AddAuthorShouldSucceed()
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        var book = new Book(bookId, "title", "ENG", ImmutableHashSet<string>.Empty, [], 1);
        // Act
        book.AddAuthor("author");
        // Assert
        var author = Assert.Single(book.Authors);
        Assert.Equal("author", author);
        Assert.Equal(2u, book.Version);
    }

    [Fact]
    public void AddAuthorShouldNotChangeVersionWhenAuthorExists()
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        var authors = ImmutableHashSet.Create("author");
        var book = new Book(bookId, "title", "ENG", authors, [], 1);
        // Act
        book.AddAuthor("author");
        // Assert
        var author = Assert.Single(book.Authors);
        Assert.Equal("author", author);
        Assert.Equal(1u, book.Version);
    }

    [Fact]
    public void RemoveAuthorShouldFailWhenBookIsNew()
    {
        // Arrange
        var book = new Book();
        // Act & Assert
        var exception = Assert.Throws<IllegalStateException>(() => book.RemoveAuthor("author"));
        Assert.Equal("Cannot update a book that does not exist.", exception.Message);
    }

    [Fact]
    public void RemoveAuthorShouldSucceed()
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        var authors = ImmutableHashSet.Create("author");
        var book = new Book(bookId, "title", "ENG", authors, [], 1);
        // Act
        book.RemoveAuthor("author");
        // Assert
        Assert.Empty(book.Authors);
        Assert.Equal(2u, book.Version);
    }

    [Fact]
    public void RemoveAuthorShouldNotChangeVersionWhenAuthorDoesNotExist()
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        var authors = ImmutableHashSet.Create("author");
        var book = new Book(bookId, "title", "ENG", authors, [], 1);
        // Act
        book.RemoveAuthor("author-2");
        // Assert
        var author = Assert.Single(book.Authors);
        Assert.Equal("author", author);
        Assert.Equal(1u, book.Version);
    }

    [Fact]
    public void AddChapterShouldFailWhenBookIsNew()
    {
        // Arrange
        var book = new Book();
        var chapter = new Chapter(0, null);
        // Act & Assert
        var exception = Assert.Throws<IllegalStateException>(() => book.AddChapter(chapter));
        Assert.Equal("Cannot update a book that does not exist.", exception.Message);
    }

    [Fact]
    public void AddChapterShouldFailWhenChapterNumberIsZero()
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        var book = new Book(bookId, "title", "ENG", ImmutableHashSet<string>.Empty, [], 1);
        var chapter = new Chapter(0, string.Empty);
        // Act & Assert
        var exception = Assert.Throws<IllegalStateException>(() => book.AddChapter(chapter));
        Assert.Equal("Chapter number cannot be 0.", exception.Message);
    }

    [Fact]
    public void AddChapterShouldFailWhenChapterTitleIsEmpty()
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        var book = new Book(bookId, "title", "ENG", ImmutableHashSet<string>.Empty, [], 1);
        var chapter = new Chapter(1, string.Empty);
        // Act & Assert
        var exception = Assert.Throws<IllegalStateException>(() => book.AddChapter(chapter));
        Assert.Equal("Chapter title cannot be blank.", exception.Message);
    }

    [Fact]
    public void AddChapterShouldFailWhenChapterTitleIsWhitespaces()
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        var book = new Book(bookId, "title", "ENG", ImmutableHashSet<string>.Empty, [], 1);
        var chapter = new Chapter(1, "   ");
        // Act & Assert
        var exception = Assert.Throws<IllegalStateException>(() => book.AddChapter(chapter));
        Assert.Equal("Chapter title cannot be blank.", exception.Message);
    }

    [Fact]
    public void ChangeChapterTitleShouldFailWhenBookIsNew()
    {
        // Arrange
        var book = new Book();
        // Act & Assert
        var exception = Assert.Throws<IllegalStateException>(() => book.ChangeChapterTitle(0, null));
        Assert.Equal("Cannot update a book that does not exist.", exception.Message);
    }

    [Fact]
    public void ChangeChapterTitleShouldFailWhenChapterNumberIsZero()
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        var book = new Book(bookId, "title", "ENG", ImmutableHashSet<string>.Empty, [], 1);
        // Act & Assert
        var exception = Assert.Throws<IllegalStateException>(() => book.ChangeChapterTitle(0, null));
        Assert.Equal("Chapter number cannot be 0.", exception.Message);
    }

    [Fact]
    public void ChangeChapterTitleShouldFailWhenTitleIsEmpty()
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        var book = new Book(bookId, "title", "ENG", ImmutableHashSet<string>.Empty, [], 1);
        // Act & Assert
        var exception = Assert.Throws<IllegalStateException>(() => book.ChangeChapterTitle(1, string.Empty));
        Assert.Equal("Chapter title cannot be blank.", exception.Message);
    }

    [Fact]
    public void ChangeChapterTitleShouldFailWhenTitleIsWhitespaces()
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        var book = new Book(bookId, "title", "ENG", ImmutableHashSet<string>.Empty, [], 1);
        // Act & Assert
        var exception = Assert.Throws<IllegalStateException>(() => book.ChangeChapterTitle(1, "  "));
        Assert.Equal("Chapter title cannot be blank.", exception.Message);
    }

    [Fact]
    public void ChangeChapterTitleShouldFailWhenChapterDoesNotExist()
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        var book = new Book(bookId, "title", "ENG", ImmutableHashSet<string>.Empty, [], 1);
        // Act & Assert
        var exception = Assert.Throws<IllegalStateException>(() => book.ChangeChapterTitle(1, "chapter 1"));
        Assert.Equal("Chapter does not exist.", exception.Message);
    }

    [Fact]
    public void ChangeChapterTitleShouldSucceed()
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        var chapters = ImmutableList.Create(new Chapter(1, null));
        var book = new Book(bookId, "title", "ENG", ImmutableHashSet<string>.Empty, chapters, 1);
        // Act
        book.ChangeChapterTitle(1, "chapter 1");
        // Assert
        var chapter = Assert.Single(book.Chapters);
        Assert.Equal(1u, chapter.ChapterNumber);
        Assert.Equal("chapter 1", chapter.Title);
        Assert.Equal(2u, book.Version);
    }

    [Fact]
    public void ChangeChapterTitleShouldNotChangeVersionWhenChapterTitleIsTheSame()
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        var chapters = ImmutableList.Create(new Chapter(1, "chapter 1"));
        var book = new Book(bookId, "title", "ENG", ImmutableHashSet<string>.Empty, chapters, 1);
        // Act
        book.ChangeChapterTitle(1, "chapter 1");
        // Assert
        var chapter = Assert.Single(book.Chapters);
        Assert.Equal(1u, chapter.ChapterNumber);
        Assert.Equal("chapter 1", chapter.Title);
        Assert.Equal(1u, book.Version);
    }
}