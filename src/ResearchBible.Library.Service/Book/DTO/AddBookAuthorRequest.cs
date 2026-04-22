using System;
using FastEndpoints;
using FluentValidation;

namespace ResearchBible.Library.Service.Book.DTO;

public sealed class AddBookAuthorRequest
{
    public required Guid Id { get; init; }
    public required string Author { get; init; }
}

public sealed class AddAuthorRequestValidator : Validator<AddBookAuthorRequest>
{
    public AddAuthorRequestValidator()
    {
        RuleFor(r => r.Id).NotEmpty();
        RuleFor(r => r.Author).NotEmpty().MaximumLength(255);
    }
}