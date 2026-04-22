using System;
using FastEndpoints;
using FluentValidation;

namespace ResearchBible.Library.Service.Book.DTO;

public sealed class CreateBookRequest
{
    public required Guid BookId { get; init; }
    public required string Title { get; init; }
    public string? Language { get; init; }
    public required string[] Authors { get; init; }
}

public sealed class CreateBookRequestValidator : Validator<CreateBookRequest>
{
    public CreateBookRequestValidator()
    {
        RuleFor(r => r.BookId).NotEmpty().WithMessage("BookId is required.");
        RuleFor(r => r.Title).NotEmpty().WithMessage("Title is required.")
            .MaximumLength(255);
        RuleFor(r => r.Language).NotEmpty().When(r => r.Language is not null)
            .WithMessage("Language should be null or non blank.")
            .MaximumLength(10);
        RuleForEach(r => r.Authors).NotEmpty().WithMessage("Author names cannot be empty.")
            .MaximumLength(255);
    }
}