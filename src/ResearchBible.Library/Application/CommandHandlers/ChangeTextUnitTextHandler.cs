using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using ResearchBible.Library.Domain;
using ResearchBible.Library.Domain.Commands;
using ResearchBible.Library.Domain.Port;
using ResearchBible.Library.Exceptions;

namespace ResearchBible.Library.Application.CommandHandlers;

public sealed class ChangeTextUnitTextHandler : IRequestHandler<ChangeTextUnitText>
{
    private readonly IAggregateRootRepository<TextUnit, TextUnitId> _repository;

    public ChangeTextUnitTextHandler(IAggregateRootRepository<TextUnit, TextUnitId> repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        _repository = repository;
    }

    public async Task Handle(ChangeTextUnitText request, CancellationToken cancellationToken)
    {
        await using var unitOfWork = await _repository.BeginUnitOfWorkAsync(cancellationToken);
        var textUnit = await _repository.LoadAsync(request.TextUnitId, cancellationToken)
                       ?? throw new TextUnitNotFoundException(request.TextUnitId);
        textUnit.ChangeText(request.NewText);
        await _repository.SaveAsync(textUnit, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);
    }
}