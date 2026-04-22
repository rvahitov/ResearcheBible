using FluentMigrator;

namespace ResearchBible.Library.EntityFramework.Migrations;

[Migration(2)]
public sealed class BookTable : AutoReversingMigration
{
    public override void Up()
    {
        Create.Table("book")
            .WithColumn("id").AsGuid().NotNullable().PrimaryKey()
            .WithColumn("title").AsString(255).NotNullable()
            .WithColumn("language").AsString(10).Nullable()
            .WithColumn("book_version").AsInt64().NotNullable().Indexed();
    }
}