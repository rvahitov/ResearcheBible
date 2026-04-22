using System;
using FastEndpoints;
using FluentValidation;

namespace ResearchBible.Library.Service.Book.DTO;

public sealed class RemoveBookAuthorRequest
{
    public required Guid BookId { get; init; }
    public required string Author { get; init; }
}

public sealed class RemoveBookAuthorRequestValidator : Validator<RemoveBookAuthorRequest>
{
    public RemoveBookAuthorRequestValidator()
    {
        RuleFor(r => r.BookId).NotEmpty();
        RuleFor(r => r.Author).NotEmpty();
    }
}