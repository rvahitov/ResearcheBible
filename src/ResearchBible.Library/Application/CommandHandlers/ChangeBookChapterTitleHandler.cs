using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using ResearchBible.Library.Domain;
using ResearchBible.Library.Domain.Commands;
using ResearchBible.Library.Domain.Port;
using ResearchBible.Library.Exceptions;

namespace ResearchBible.Library.Application.CommandHandlers;

public sealed class ChangeBookChapterTitleHandler : IRequestHandler<ChangeBookChapterTitle>
{
    private readonly IAggregateRootRepository<Book, BookId> _repository;

    public ChangeBookChapterTitleHandler(IAggregateRootRepository<Book, BookId> repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        _repository = repository;
    }

    public async Task Handle(ChangeBookChapterTitle request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(request.BookId);
        await using var uow = await _repository.BeginUnitOfWorkAsync(cancellationToken);
        var book = await _repository.LoadAsync(request.BookId, cancellationToken)
                   ?? throw new BookNotFoundException(request.BookId);
        var version = book.Version;
        book.ChangeChapterTitle(request.ChapterNumber, request.NewTitle);
        // If the version is not changed, the state of the book is not changed
        // so we can skip saving and commiting.
        if (version == book.Version) return;
        await _repository.SaveAsync(book, cancellationToken);
        await uow.CommitAsync(cancellationToken);
    }
}