using System;
using FluentValidation;

namespace ResearchBible.Library.Service.TextUnit.DTO;

public sealed class GetTextUnitByIdRequest
{
    public required Guid Id { get; init; }
}

public sealed class GetTextUnitByIdRequestValidator : FastEndpoints.Validator<GetTextUnitByIdRequest>
{
    public GetTextUnitByIdRequestValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}