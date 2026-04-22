using System;
using FastEndpoints;
using FluentValidation;

namespace ResearchBible.Library.Service.Book.DTO;

public sealed class GetBookByIdRequest
{
    public required Guid Id { get; init; }
}

public sealed class GetBookByIdRequestValidator : Validator<GetBookByIdRequest>
{
    public GetBookByIdRequestValidator()
    {
        RuleFor(r => r.Id).NotEmpty();
    }
}