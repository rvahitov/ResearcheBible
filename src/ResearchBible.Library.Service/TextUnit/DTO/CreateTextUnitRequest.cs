using System;
using FastEndpoints;
using FluentValidation;

namespace ResearchBible.Library.Service.TextUnit.DTO;

public sealed class CreateTextUnitRequest
{
    public required Guid BookId { get; init; }
    public required uint ChapterNumber { get; init; }
    public required uint TextUnitNumber { get; init; }
    public required string Text { get; init; }
}

public sealed class CreateTextUnitRequestValidator : Validator<CreateTextUnitRequest>
{
    public CreateTextUnitRequestValidator()
    {
        RuleFor(x => x.BookId).NotEmpty();
        RuleFor(x => x.ChapterNumber).GreaterThan(0u);
        RuleFor(x => x.TextUnitNumber).GreaterThan(0u);
        RuleFor(x => x.Text).NotEmpty();
    }
}