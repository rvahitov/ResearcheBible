using Microsoft.EntityFrameworkCore;
using ResearchBible.Library.Domain;
using ResearchBible.Library.EntityFramework.Converters;
using ResearchBible.Library.EntityFramework.Entities;

namespace ResearchBible.Library.EntityFramework;

public sealed class LibraryDataContext(DbContextOptions<LibraryDataContext> options) : DbContext(options)
{
    internal DbSet<TextUnitEntity> TextUnits { get; set; }
    internal DbSet<BookEntity> Books { get; set; }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder
            .Properties<BookId>()
            .HaveConversion<BookIdConverter>();
        configurationBuilder
            .Properties<TextUnitId>()
            .HaveConversion<TextUnitIdConverter>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LibraryDataContext).Assembly);
    }
}