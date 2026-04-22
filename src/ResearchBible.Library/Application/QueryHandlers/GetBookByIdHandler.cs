using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using ResearchBible.Library.Domain;
using ResearchBible.Library.Domain.Port;
using ResearchBible.Library.Domain.Queries;

namespace ResearchBible.Library.Application.QueryHandlers;

public sealed class GetBookByIdHandler : IRequestHandler<GetBookById, BookReadModel?>
{
    private readonly IBookRepository _repository;

    public GetBookByIdHandler(IBookRepository repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        _repository = repository;
    }

    public Task<BookReadModel?> Handle(GetBookById request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(request.BookId);
        return _repository.GetByIdAsync(request.BookId, cancellationToken);
    }
}