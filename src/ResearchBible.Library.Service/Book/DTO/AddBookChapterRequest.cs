using System;
using FastEndpoints;
using FluentValidation;

namespace ResearchBible.Library.Service.Book.DTO;

public sealed class AddBookChapterRequest
{
    public required Guid BookId { get; init; }
    public required ChapterInfo Chapter { get; init; }
}

public sealed class AddBookChapterRequestValidator : Validator<AddBookChapterRequest>
{
    public AddBookChapterRequestValidator()
    {
        RuleFor(r => r.BookId).NotEmpty();
        RuleFor(r => r.Chapter).NotNull();
        RuleFor(r => r.Chapter.Number).GreaterThan(0u);
        RuleFor(r => r.Chapter.Title).NotEmpty();
    }
}