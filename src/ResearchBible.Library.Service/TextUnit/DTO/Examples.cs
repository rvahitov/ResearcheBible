using System;
using ResearchBible.Library.Domain;

namespace ResearchBible.Library.Service.TextUnit.DTO;

public static class Examples
{
    public static readonly Guid BookId = Guid.Parse("6044353B-06E8-4460-8EE1-B225303AF904");
    public const uint ChapterNumber = 1u;
    public const uint TextUnitNumber = 1u;
    public const string Text = "some awesome text";
    public const string NewText = "very awesome new text";

    public static readonly Guid TextUnitId = Domain.TextUnitId.Factory.NewDeterministic(
        new BookId(BookId), ChapterNumber, TextUnitNumber
    ).Value;

    public static readonly CreateTextUnitRequest CreateTextUnitRequest = new()
    {
        BookId = BookId,
        ChapterNumber = ChapterNumber,
        TextUnitNumber = TextUnitNumber,
        Text = Text
    };

    public static readonly ChangeTextUnitTextRequest ChangeTextUnitTextRequest = new()
    {
        Id = TextUnitId,
        NewText = NewText
    };
}