using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ResearchBible.Library.Domain;
using ResearchBible.Library.Domain.ValueObject;

namespace ResearchBible.Library.EntityFramework.Entities;

public sealed class BookEntity
{
    public required BookId Id { get; set; }
    public required string Title { get; set; }
    public string? Language { get; set; }
    public required uint Version { get; set; }
    public IList<AuthorEntity> Authors { get; set; } = [];
    public IList<ChapterEntity> Chapters { get; set; } = [];

    public static BookEntity FromDomainModel(Book book)
    {
        var entity = new BookEntity
        {
            Id = book.Id,
            Title = book.Title,
            Language = book.Language,
            Version = book.Version
        };
        var authors = book.Authors.Select(a => new AuthorEntity
            {
                BookId = book.Id,
                Author = a
            })
            .ToList();
        var chapters = book.Chapters.Select(c => ChapterEntity.FromDomainModel(book.Id, c)).ToList();
        entity.Authors = authors;
        entity.Chapters = chapters;
        return entity;
    }

    public void ApplyDomainModel(Book book)
    {
        if (Id != book.Id)
            throw new InvalidOperationException("Cannot apply domain model to entity with different Id.");
        Title = book.Title;
        Language = book.Language;
        Version = book.Version;
        var authors = Authors.Select(a => a.Author).ToImmutableHashSet();
        var authorsFromModel = book.Authors.ToImmutableHashSet();
        var commonAuthors = authorsFromModel.Intersect(authors);
        var authorsToAdd = authorsFromModel.Except(commonAuthors);
        var authorsToRemove = authors.Except(commonAuthors);
        foreach (var author in authorsToAdd)
        {
            Authors.Add(new AuthorEntity { BookId = Id, Author = author });
        }

        foreach (var author in authorsToRemove)
        {
            foreach (var authorEntity in Authors.Where(a => a.Author == author).ToList())
            {
                Authors.Remove(authorEntity);
            }
        }

        var modelChapterNumbers = book.Chapters.Select(c => c.ChapterNumber).ToImmutableHashSet();
        var entityChapterNumbers = Chapters.Select(c => c.Number).ToImmutableHashSet();
        var commonChapterNumbers = modelChapterNumbers.Intersect(entityChapterNumbers);
        var chapterNumbersToAdd = modelChapterNumbers.Except(commonChapterNumbers);
        var chapterNumbersToRemove = entityChapterNumbers.Except(commonChapterNumbers);

        foreach (var chapterNumber in chapterNumbersToRemove)
        {
            foreach (var chapterEntity in Chapters.Where(c => c.Number == chapterNumber).ToList())
            {
                Chapters.Remove(chapterEntity);
            }
        }

        foreach (var chapterNumber in chapterNumbersToAdd)
        {
            var modelChapter = book.Chapters.First(c => c.ChapterNumber == chapterNumber);
            Chapters.Add(new ChapterEntity
            {
                BookId = Id,
                Number = modelChapter.ChapterNumber,
                Title = modelChapter.Title
            });
        }

        foreach (var chapterNumber in commonChapterNumbers)
        {
            var modelChapter = book.Chapters.First(c => c.ChapterNumber == chapterNumber);
            var entityChapter = Chapters.First(c => c.Number == chapterNumber);
            if (string.Equals(modelChapter.Title, entityChapter.Title)) continue;
            entityChapter.Title = modelChapter.Title;
        }
    }

    public Book ToDomainModel()
    {
        var authors = Authors.Select(a => a.Author).ToImmutableHashSet();
        var chapters = Chapters.Select(c => new Chapter(c.Number, c.Title)).ToImmutableList();
        return new Book(Id, Title, Language, authors, chapters, Version);
    }

    public BookReadModel ToReadModel() =>
        new()
        {
            Id = Id,
            Title = Title,
            Language = Language,
            Authors = [..Authors.Select(a => a.Author)],
            Chapters = [..Chapters.Select(c => new Chapter(c.Number, c.Title))]
        };
}

internal sealed class BookEntityConfiguration : IEntityTypeConfiguration<BookEntity>
{
    public void Configure(EntityTypeBuilder<BookEntity> builder)
    {
        builder.ToTable("book");
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id).HasColumnName("id").IsRequired();
        builder.Property(b => b.Title).HasColumnName("title").HasMaxLength(255).IsRequired();
        builder.Property(b => b.Language).HasColumnName("language").HasMaxLength(10);
        builder.Property(b => b.Version).HasColumnName("book_version").IsConcurrencyToken().IsRequired();
        builder.HasMany(b => b.Authors).WithOne().HasForeignKey(a => a.BookId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(b => b.Chapters).WithOne().HasForeignKey(c => c.BookId).OnDelete(DeleteBehavior.Cascade);
    }
}