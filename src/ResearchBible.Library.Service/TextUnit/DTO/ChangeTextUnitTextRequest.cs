using System;
using FastEndpoints;
using FluentValidation;

namespace ResearchBible.Library.Service.TextUnit.DTO;

public sealed class ChangeTextUnitTextRequest
{
    public Guid Id { get; init; }
    public required string NewText { get; init; }
}

public sealed class ChangeTextUnitTextRequestValidator : Validator<ChangeTextUnitTextRequest>
{
    public ChangeTextUnitTextRequestValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.NewText).NotEmpty();
    }
}