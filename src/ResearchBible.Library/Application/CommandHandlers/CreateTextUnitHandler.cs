using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using ResearchBible.Library.Domain;
using ResearchBible.Library.Domain.Commands;
using ResearchBible.Library.Domain.Port;

namespace ResearchBible.Library.Application.CommandHandlers;

public sealed class CreateTextUnitHandler : IRequestHandler<CreateTextUnit, TextUnitId>
{
    private readonly IAggregateRootRepository<TextUnit, TextUnitId> _repository;

    public CreateTextUnitHandler(IAggregateRootRepository<TextUnit, TextUnitId> repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        _repository = repository;
    }

    public async Task<TextUnitId> Handle(CreateTextUnit request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var textUnit = new TextUnit();
        textUnit.Create(request.BookId, request.ChapterNumber, request.TextUnitNumber, request.Text);
        await using var unitOfWork = await _repository.StartUnitOfWorkAsync(cancellationToken);
        await _repository.SaveAsync(textUnit, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);
        return textUnit.Id;
    }
}