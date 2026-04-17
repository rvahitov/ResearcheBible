using ResearchBible.Library.Domain;
using ResearchBible.Library.Exceptions;

namespace ResearchBible.Library.Tests.Domain;

public sealed class TextUnitTests
{
    [Fact]
    public void CreateShouldFailWhenBookIdIsNull()
    {
        // Arrange
        var textUnit = new TextUnit();
        // Act & Assert
        Assert.Throws<IllegalStateException>(() => textUnit.Create(null!, 1, 1, "text"));
        Assert.Equal(TextUnitId.Empty, textUnit.Id);
        Assert.Equal(BookId.Empty, textUnit.BookId);
        Assert.Equal(0u, textUnit.ChapterNumber);
        Assert.Equal(0u, textUnit.TextUnitNumber);
        Assert.Empty(textUnit.Text);
        Assert.Equal(0u, textUnit.Version);
    }

    [Fact]
    public void CreateShouldFailWhenBookIdIsEmpty()
    {
        // Arrange
        var textUnit = new TextUnit();
        // Act & Assert
        Assert.Throws<IllegalStateException>(() => textUnit.Create(BookId.Empty, 1, 1, "text"));
        Assert.Equal(TextUnitId.Empty, textUnit.Id);
        Assert.Equal(BookId.Empty, textUnit.BookId);
        Assert.Equal(0u, textUnit.ChapterNumber);
        Assert.Equal(0u, textUnit.TextUnitNumber);
        Assert.Empty(textUnit.Text);
        Assert.Equal(0u, textUnit.Version);
    }

    [Fact]
    public void CreateShouldFailWhenChapterNumberIsZero()
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        var textUnit = new TextUnit();
        // Act & Assert
        Assert.Throws<IllegalStateException>(() => textUnit.Create(bookId, 0, 1, "text"));
        Assert.Equal(TextUnitId.Empty, textUnit.Id);
        Assert.Equal(BookId.Empty, textUnit.BookId);
        Assert.Equal(0u, textUnit.ChapterNumber);
        Assert.Equal(0u, textUnit.TextUnitNumber);
        Assert.Empty(textUnit.Text);
        Assert.Equal(0u, textUnit.Version);
    }

    [Fact]
    public void CreateShouldFailWhenTextUnitNumberIsZero()
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        var textUnit = new TextUnit();
        // Act & Assert
        Assert.Throws<IllegalStateException>(() => textUnit.Create(bookId, 1, 0, "text"));
        Assert.Equal(TextUnitId.Empty, textUnit.Id);
        Assert.Equal(BookId.Empty, textUnit.BookId);
        Assert.Equal(0u, textUnit.ChapterNumber);
        Assert.Equal(0u, textUnit.TextUnitNumber);
        Assert.Empty(textUnit.Text);
        Assert.Equal(0u, textUnit.Version);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void CreateShouldFailWhetTextIsInvalid(string? text)
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        var textUnit = new TextUnit();
        // Act & Assert
        Assert.Throws<IllegalStateException>(() => textUnit.Create(bookId, 1, 0, text!));
        Assert.Equal(TextUnitId.Empty, textUnit.Id);
        Assert.Equal(BookId.Empty, textUnit.BookId);
        Assert.Equal(0u, textUnit.ChapterNumber);
        Assert.Equal(0u, textUnit.TextUnitNumber);
        Assert.Empty(textUnit.Text);
        Assert.Equal(0u, textUnit.Version);
    }

    [Fact]
    public void CreateShouldSucceed()
    {
        // Arrange
        var bookId = BookId.Factory.NewDeterministic("book");
        var textUnit = new TextUnit();

        // Act
        textUnit.Create(bookId, 1, 1, "text");

        // Assert
        Assert.Equal(TextUnitId.Factory.NewDeterministic(bookId, 1, 1), textUnit.Id);
        Assert.Equal(bookId, textUnit.BookId);
        Assert.Equal(1u, textUnit.ChapterNumber);
        Assert.Equal(1u, textUnit.TextUnitNumber);
        Assert.Equal("text", textUnit.Text);
        Assert.Equal(1u, textUnit.Version);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void ChangeTextShouldFailWhenTextIsInvalid(string? text)
    {
        var bookId = BookId.Factory.NewDeterministic("book");
        var textUnitId = TextUnitId.Factory.NewDeterministic(bookId, 1, 1);
        var textUnit = new TextUnit(textUnitId, bookId, 1, 1, "text", 1);
        Assert.Throws<IllegalStateException>(() => textUnit.ChangeText(text!));
        Assert.Equal(textUnitId, textUnit.Id);
        Assert.Equal(bookId, textUnit.BookId);
        Assert.Equal(1u, textUnit.ChapterNumber);
        Assert.Equal(1u, textUnit.TextUnitNumber);
        Assert.Equal("text", textUnit.Text);
        Assert.Equal(1u, textUnit.Version);
    }

    [Fact]
    public void ChangeTextShouldSucceed()
    {
        var bookId = BookId.Factory.NewDeterministic("book");
        var textUnitId = TextUnitId.Factory.NewDeterministic(bookId, 1, 1);
        var textUnit = new TextUnit(textUnitId, bookId, 1, 1, "text", 1);
        textUnit.ChangeText("new text");
        Assert.Equal(textUnitId, textUnit.Id);
        Assert.Equal(bookId, textUnit.BookId);
        Assert.Equal(1u, textUnit.ChapterNumber);
        Assert.Equal(1u, textUnit.TextUnitNumber);
        Assert.Equal("new text", textUnit.Text);
        Assert.Equal(2u, textUnit.Version);
    }

    [Fact]
    public void ChangeTextShouldNotChangeVersionWhenTextIsTheSame()
    {
        var bookId = BookId.Factory.NewDeterministic("book");
        var textUnitId = TextUnitId.Factory.NewDeterministic(bookId, 1, 1);
        var textUnit = new TextUnit(textUnitId, bookId, 1, 1, "text", 1);
        textUnit.ChangeText("text");
        Assert.Equal(textUnitId, textUnit.Id);
        Assert.Equal(bookId, textUnit.BookId);
        Assert.Equal(1u, textUnit.ChapterNumber);
        Assert.Equal(1u, textUnit.TextUnitNumber);
        Assert.Equal("text", textUnit.Text);
        Assert.Equal(1u, textUnit.Version);
    }
}