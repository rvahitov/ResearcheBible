using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using ResearchBible.Library.Domain;
using ResearchBible.Library.Domain.Commands;
using ResearchBible.Library.Domain.Port;
using ResearchBible.Library.Exceptions;

namespace ResearchBible.Library.Application.CommandHandlers;

public sealed class ChangeBookLanguageHandler : IRequestHandler<ChangeBookLanguage>
{
    private readonly IAggregateRootRepository<Book, BookId> _repository;

    public ChangeBookLanguageHandler(IAggregateRootRepository<Book, BookId> repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        _repository = repository;
    }

    public async Task Handle(ChangeBookLanguage request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(request.BookId);
        await using var ouw = await _repository.BeginUnitOfWorkAsync(cancellationToken);
        var book = await _repository.LoadAsync(request.BookId, cancellationToken)
                   ?? throw new BookNotFoundException(request.BookId);
        var version = book.Version;
        book.ChangeLanguage(request.Language);
        // If the version is not changed, the state of the book is not changed
        // so we can skip saving and commiting.
        if (version == book.Version) return;
        await _repository.SaveAsync(book, cancellationToken);
        await ouw.CommitAsync(cancellationToken);
    }
}