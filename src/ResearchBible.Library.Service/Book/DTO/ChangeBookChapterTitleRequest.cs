using System;
using FastEndpoints;
using FluentValidation;

namespace ResearchBible.Library.Service.Book.DTO;

public sealed class ChangeBookChapterTitleRequest
{
    public required Guid BookId { get; init; }
    public required uint ChapterNumber { get; init; }
    public required string NewTitle { get; init; }
}

public sealed class ChangeBookChapterTitleRequestValidator : Validator<ChangeBookChapterTitleRequest>
{
    public ChangeBookChapterTitleRequestValidator()
    {
        RuleFor(r => r.BookId).NotEmpty();
        RuleFor(r => r.ChapterNumber).GreaterThan(0u);
        RuleFor(r => r.NewTitle).NotEmpty();
    }
}