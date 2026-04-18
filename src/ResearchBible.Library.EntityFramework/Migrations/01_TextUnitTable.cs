using FluentMigrator;

namespace ResearchBible.Library.EntityFramework.Migrations;

[Migration(1)]
public sealed class TextUnitTable : AutoReversingMigration
{
    public override void Up()
    {
        Create.Table("text_unit")
            .WithColumn("id").AsGuid().PrimaryKey().NotNullable()
            .WithColumn("book_id").AsGuid().NotNullable()
            .WithColumn("chapter_number").AsInt64().NotNullable()
            .WithColumn("text_unit_number").AsInt64().NotNullable()
            .WithColumn("text_unit_text").AsString(int.MaxValue).NotNullable()
            .WithColumn("text_unit_version").AsInt64().NotNullable().Indexed();
    }
}