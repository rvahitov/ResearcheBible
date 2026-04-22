using FluentMigrator;

namespace ResearchBible.Library.EntityFramework.Migrations;

[Migration(3)]
public sealed class BookAuthorTable: AutoReversingMigration
{
    public override void Up()
    {
        Create.Table("book_author")
            .WithColumn("book_id").AsGuid().NotNullable()
            .WithColumn("author").AsString(255).NotNullable();
        Create.PrimaryKey("pk_book_author").OnTable("book_author").Columns("book_id", "author");
        Create.ForeignKey("fk_book_author_book")
            .FromTable("book_author").ForeignColumn("book_id")
            .ToTable("book").PrimaryColumn("id").OnDeleteOrUpdate(System.Data.Rule.Cascade);
    }
}