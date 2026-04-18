using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ResearchBible.Library.Domain;
using ResearchBible.Library.Exceptions;

namespace ResearchBible.Library.EntityFramework.Entities;

internal class TextUnitEntity
{
    public required TextUnitId Id { get; set; }
    public required BookId BookId { get; set; }
    public required uint ChapterNumber { get; set; }
    public required uint TextUnitNumber { get; set; }

    [SuppressMessage("ReSharper", "EntityFramework.ModelValidation.UnlimitedStringLength")]
    public required string Text { get; set; }

    public required uint Version { get; set; }

    public void ApplyDomainModel(TextUnit textUnit)
    {
        if (Id != textUnit.Id)
            throw new InvalidOperationException("Cannot apply domain model to entity with different Id.");
        BookId = textUnit.BookId;
        ChapterNumber = textUnit.ChapterNumber;
        TextUnitNumber = textUnit.TextUnitNumber;
        Text = textUnit.Text;
        Version = textUnit.Version;
    }

    public static TextUnitEntity FromDomainModel(TextUnit textUnit)
    {
        return new TextUnitEntity
        {
            Id = textUnit.Id,
            BookId = textUnit.BookId,
            ChapterNumber = textUnit.ChapterNumber,
            TextUnitNumber = textUnit.TextUnitNumber,
            Text = textUnit.Text,
            Version = textUnit.Version
        };
    }

    public TextUnit ToDomainModel() => new(
        Id,
        BookId,
        ChapterNumber,
        TextUnitNumber,
        Text,
        Version
    );

    public TextUnitReadModel ToReadModel() => new()
    {
        Id = Id,
        BookId = BookId,
        ChapterNumber = ChapterNumber,
        TextUnitNumber = TextUnitNumber,
        Text = Text
    };
}

internal sealed class TextUnitConfiguration : IEntityTypeConfiguration<TextUnitEntity>
{
    public void Configure(EntityTypeBuilder<TextUnitEntity> builder)
    {
        builder.ToTable("text_unit");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").HasColumnOrder(0);
        builder.Property(x => x.BookId).HasColumnName("book_id").IsRequired().HasColumnOrder(1);
        builder.Property(x => x.ChapterNumber).HasColumnName("chapter_number").IsRequired().HasColumnOrder(2);
        builder.Property(x => x.TextUnitNumber).HasColumnName("text_unit_number").IsRequired().HasColumnOrder(3);
        builder.Property(x => x.Text).IsRequired().HasColumnName("text_unit_text").HasColumnOrder(4);
        builder.Property(x => x.Version).HasColumnName("text_unit_version").IsRequired().IsConcurrencyToken()
            .HasColumnOrder(5);
    }
}