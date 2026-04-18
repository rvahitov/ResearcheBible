using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using ResearchBible.Library.Domain;
using ResearchBible.Library.Domain.Port;
using ResearchBible.Library.Domain.Queries;

namespace ResearchBible.Library.Application.QueryHandlers;

public sealed class GetTextUnitByIdHandler : IRequestHandler<GetTextUnitById, TextUnitReadModel?>
{
    private readonly ITextUnitRepository _repository;

    public GetTextUnitByIdHandler(ITextUnitRepository repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        _repository = repository;
    }

    public Task<TextUnitReadModel?> Handle(GetTextUnitById request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(request.TextUnitId);
        return _repository.GetByIdAsync(request.TextUnitId, cancellationToken);
    }
}