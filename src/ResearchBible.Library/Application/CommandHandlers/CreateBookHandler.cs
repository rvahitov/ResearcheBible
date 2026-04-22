using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using ResearchBible.Library.Domain;
using ResearchBible.Library.Domain.Commands;
using ResearchBible.Library.Domain.Port;

namespace ResearchBible.Library.Application.CommandHandlers;

public sealed class CreateBookHandler : IRequestHandler<CreateBook>
{
    private readonly IAggregateRootRepository<Book, BookId> _repository;

    public CreateBookHandler(IAggregateRootRepository<Book, BookId> repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        _repository = repository;
    }

    public async Task Handle(CreateBook request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(request.BookId);
        var book = new Book();
        book.Create(request.BookId, request.Title, request.Language, request.Authors);
        await using var uow = await _repository.BeginUnitOfWorkAsync(cancellationToken);
        await _repository.SaveAsync(book, cancellationToken);
        await uow.CommitAsync(cancellationToken);
    }
}