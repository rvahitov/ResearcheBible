using System.Collections.Immutable;
using System.Threading;
using System.Threading.Tasks;
using FakeItEasy;
using ResearchBible.Library.Application.CommandHandlers;
using ResearchBible.Library.Domain;
using ResearchBible.Library.Domain.Commands;
using ResearchBible.Library.Domain.Port;
using ResearchBible.Library.Exceptions;

namespace ResearchBible.Library.Tests.Application.CommandHandlers;

public sealed class CreateBookHandlerTests
{
    [Fact]
    public async Task HandleShouldSucceed()
    {
        // Arrange
        var uow = A.Fake<IUnitOfWork>();
        var repository = A.Fake<IAggregateRootRepository<Book, BookId>>();
        A.CallTo(() => repository.BeginUnitOfWorkAsync(A<CancellationToken>.Ignored)).Returns(uow);
        var bookId = BookId.Factory.NewDeterministic("book");
        var command = new CreateBook
        {
            BookId = bookId,
            Title = "book",
            Language = null,
            Authors = ImmutableHashSet<string>.Empty
        };
        var handler = new CreateBookHandler(repository);
        // Act
        await handler.Handle(command, CancellationToken.None);
        // Assert
        A.CallTo(() => repository.BeginUnitOfWorkAsync(A<CancellationToken>.Ignored))
            .MustHaveHappenedOnceExactly();
        A.CallTo(() => repository.SaveAsync(
                A<Book>.That.Matches(b => b.Id == bookId && b.Title == "book"),
                A<CancellationToken>.Ignored)
            )
            .MustHaveHappenedOnceExactly();
        A.CallTo(() => uow.CommitAsync(A<CancellationToken>.Ignored))
            .MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task WhenBeginUnitOfWorkFailsHandleShouldFail()
    {
        // Arrange
        var repository = A.Fake<IAggregateRootRepository<Book, BookId>>();
        A.CallTo(() => repository.BeginUnitOfWorkAsync(A<CancellationToken>.Ignored))
            .Throws<TestCommandHandlerException>();

        var bookId = BookId.Factory.NewDeterministic("book");
        var command = new CreateBook
        {
            BookId = bookId,
            Title = "book",
            Language = null,
            Authors = ImmutableHashSet<string>.Empty
        };
        var handler = new CreateBookHandler(repository);
        // Act & Assert
        await Assert.ThrowsAsync<TestCommandHandlerException>(() => handler.Handle(command, CancellationToken.None));
        A.CallTo(() => repository.BeginUnitOfWorkAsync(A<CancellationToken>.Ignored))
            .MustHaveHappenedOnceExactly();
        A.CallTo(() => repository.SaveAsync(
                A<Book>.Ignored,
                A<CancellationToken>.Ignored)
            )
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task WhenBookCreateFailsHandleShouldNotCallSaveAsync()
    {
        // Arrange
        var uow = A.Fake<IUnitOfWork>();
        var repository = A.Fake<IAggregateRootRepository<Book, BookId>>();
        A.CallTo(() => repository.BeginUnitOfWorkAsync(A<CancellationToken>.Ignored)).Returns(uow);
        var bookId = BookId.Factory.NewDeterministic("book");
        var command = new CreateBook
        {
            BookId = bookId,
            Title = string.Empty,
            Language = null,
            Authors = ImmutableHashSet<string>.Empty
        };
        var handler = new CreateBookHandler(repository);
        // Act & Assert
        await Assert.ThrowsAsync<IllegalStateException>(() => handler.Handle(command, CancellationToken.None));
        A.CallTo(() => repository.BeginUnitOfWorkAsync(A<CancellationToken>.Ignored))
            .MustNotHaveHappened();
        A.CallTo(() => repository.SaveAsync(
                A<Book>.Ignored,
                A<CancellationToken>.Ignored)
            )
            .MustNotHaveHappened();
        A.CallTo(() => uow.CommitAsync(A<CancellationToken>.Ignored))
            .MustNotHaveHappened();
    }
}