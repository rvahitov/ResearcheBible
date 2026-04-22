using System;
using FastEndpoints;
using FluentValidation;

namespace ResearchBible.Library.Service.Book.DTO;

public sealed class AddBookAuthorRequest
{
    public required Guid BookId { get; init; }
    public required string Author { get; init; }
}

public sealed class AddBookAuthorRequestValidator : Validator<AddBookAuthorRequest>
{
    public AddBookAuthorRequestValidator()
    {
        RuleFor(r => r.BookId).NotEmpty();
        RuleFor(r => r.Author).NotEmpty().MaximumLength(255);
    }
}