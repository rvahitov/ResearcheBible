using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ResearchBible.Library.Domain;

namespace ResearchBible.Library.EntityFramework.Entities;

public sealed class AuthorEntity
{
    public required BookId BookId { get; set; }
    public required string Author { get; set; }
}

internal sealed class AuthorEntityConfiguration : IEntityTypeConfiguration<AuthorEntity>
{
    public void Configure(EntityTypeBuilder<AuthorEntity> builder)
    {
        builder.ToTable("book_author");
        builder.HasKey(a => new { a.BookId, a.Author });
        builder.Property(a => a.BookId).HasColumnName("book_id").IsRequired();
        builder.Property(a => a.Author).HasColumnName("author").HasMaxLength(255).IsRequired();
    }
}