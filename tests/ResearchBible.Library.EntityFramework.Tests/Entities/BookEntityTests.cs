using System;
using System.Collections.Immutable;
using ResearchBible.Library.Domain;
using ResearchBible.Library.Domain.ValueObject;
using ResearchBible.Library.EntityFramework.Entities;

namespace ResearchBible.Library.EntityFramework.Tests.Entities;

public sealed class BookEntityTests
{
    [Fact]
    public void FromDomainModelShouldSucceed()
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        const string title = "title";
        const string language = "ENG";
        var authors = ImmutableHashSet.Create("author");
        var chapters = ImmutableList.Create(new Chapter(1, "chapter title"));
        var book = new Book(bookId, title, language, authors, chapters, 1);
        // Act
        var entity = BookEntity.FromDomainModel(book);
        // Assert
        Assert.Equal(bookId, entity.Id);
        Assert.Equal(title, entity.Title);
        Assert.Equal(language, entity.Language);
        var authorEntity = Assert.Single(entity.Authors);
        Assert.Equal(bookId, authorEntity.BookId);
        Assert.Equal("author", authorEntity.Author);

        var chapterEntity = Assert.Single(entity.Chapters);
        Assert.Equal(bookId, chapterEntity.BookId);
        Assert.Equal(1u, chapterEntity.Number);
        Assert.Equal("chapter title", chapterEntity.Title);
    }

    [Fact]
    public void ApplyFromDomainShouldFailWhenBookIdDifferent()
    {
        // Arrange
        var entityBookId = BookId.Factory.NewDeterministic("entity-book");
        var modelBookId = BookId.Factory.NewDeterministic("model-book");
        var entity = new BookEntity
        {
            Id = entityBookId,
            Title = "title",
            Language = "ENG",
            Version = 1
        };
        var model = new Book(modelBookId, "title", "ENG", ImmutableHashSet.Create("author"),
            ImmutableList.Create(new Chapter(1, "chapter title")), 2);
        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => entity.ApplyDomainModel(model));
    }

    [Fact]
    public void WhenAuthorAddedBookEntityShouldHaveNewAuthor()
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        const string title = "title";
        const string language = "ENG";
        var authors = ImmutableHashSet.Create("author");
        var chapters = ImmutableList.Create(new Chapter(1, "chapter title"));
        var book = new Book(bookId, title, language, authors, chapters, 1);
        var entity = BookEntity.FromDomainModel(book);
        // Act
        book.AddAuthor("new author");
        entity.ApplyDomainModel(book);
        // Assert
        Assert.Equal(2, entity.Authors.Count);
        Assert.Contains(entity.Authors, a => a.Author == "new author");
    }

    [Fact]
    public void WhenAuthorRemovedBookEntityShouldNotHaveRemovedAuthor()
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        const string title = "title";
        const string language = "ENG";
        var authors = ImmutableHashSet.Create("author1", "author2");
        var chapters = ImmutableList.Create(new Chapter(1, "chapter title"));
        var book = new Book(bookId, title, language, authors, chapters, 1);
        var entity = BookEntity.FromDomainModel(book);
        // Act
        book.RemoveAuthor("author2");
        entity.ApplyDomainModel(book);
        // Assert
        var authorEntity = Assert.Single(entity.Authors);
        Assert.Equal("author1", authorEntity.Author);
    }

    [Fact]
    public void WhenChapterAddedBookEntityShouldHaveAddedChapter()
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        const string title = "title";
        const string language = "ENG";
        var authors = ImmutableHashSet.Create("author1");
        var chapters = ImmutableList.Create(new Chapter(1, "chapter 1"));
        var book = new Book(bookId, title, language, authors, chapters, 1);
        var entity = BookEntity.FromDomainModel(book);
        // Act
        book.AddChapter(new Chapter(2, "chapter 2"));
        entity.ApplyDomainModel(book);
        // Assert
        Assert.Equal(2, entity.Chapters.Count);
        Assert.Contains(entity.Chapters, c => c is { Number: 2, Title: "chapter 2" });
    }

    [Fact]
    public void WhenChapterTitleChangedBookEntityShouldHaveChapterWithChangedTitle()
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        const string title = "title";
        const string language = "ENG";
        var authors = ImmutableHashSet.Create("author1");
        var chapters = ImmutableList.Create(new Chapter(1, "chapter 1"), new Chapter(2, "chapter 2"));
        var book = new Book(bookId, title, language, authors, chapters, 1);
        var entity = BookEntity.FromDomainModel(book);
        // Act
        book.ChangeChapterTitle(2, "Chapter 2");
        entity.ApplyDomainModel(book);
        // Assert
        Assert.Equal(2, entity.Chapters.Count);
        Assert.Contains(entity.Chapters, c => c is { Number: 1, Title: "chapter 1" });
        Assert.Contains(entity.Chapters, c => c is { Number: 2, Title: "Chapter 2" });
    }
}