using FluentMigrator;

namespace ResearchBible.Library.EntityFramework.Migrations;

[Migration(4)]
public sealed class BookChapterTable: AutoReversingMigration
{
    public override void Up()
    {
        Create.Table("book_chapter")
            .WithColumn("book_id").AsGuid().NotNullable()
            .WithColumn("number").AsInt64().NotNullable()
            .WithColumn("title").AsString(255).Nullable();
        Create.PrimaryKey("pk_book_chapter").OnTable("book_chapter").Columns("book_id", "number");
        Create.ForeignKey("fk_book_chapter_book")
            .FromTable("book_chapter").ForeignColumn("book_id")
            .ToTable("book").PrimaryColumn("id").OnDeleteOrUpdate(System.Data.Rule.Cascade);
    }
}