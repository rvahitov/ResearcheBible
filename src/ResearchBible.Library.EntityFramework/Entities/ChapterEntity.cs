using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ResearchBible.Library.Domain;
using ResearchBible.Library.Domain.ValueObject;

namespace ResearchBible.Library.EntityFramework.Entities;

public class ChapterEntity
{
    public required BookId BookId { get; set; }
    public required uint Number { get; set; }
    public string? Title { get; set; }

    public static ChapterEntity FromDomainModel(BookId bookId, Chapter chapter) => new()
    {
        BookId = bookId,
        Number = chapter.ChapterNumber,
        Title = chapter.Title
    };
}

internal sealed class ChapterEntityConfiguration : IEntityTypeConfiguration<ChapterEntity>
{
    public void Configure(EntityTypeBuilder<ChapterEntity> builder)
    {
        builder.ToTable("book_chapter");
        builder.HasKey(c => new { c.BookId, c.Number });
        builder.Property(c => c.BookId).HasColumnName("book_id").IsRequired();
        builder.Property(c => c.Number).HasColumnName("number").IsRequired();
        builder.Property(c => c.Title).HasColumnName("title").HasMaxLength(255);
    }
}