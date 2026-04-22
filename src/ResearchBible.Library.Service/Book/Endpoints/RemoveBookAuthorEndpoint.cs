using System;
using System.Threading;
using System.Threading.Tasks;
using FastEndpoints;
using MediatR;
using Microsoft.AspNetCore.Http;
using ResearchBible.Library.Domain;
using ResearchBible.Library.Domain.Commands;
using ResearchBible.Library.Service.Book.DTO;
using ResearchBible.Library.Service.PostProcessors;

namespace ResearchBible.Library.Service.Book.Endpoints;

public sealed class RemoveBookAuthorEndpoint : Ep.Req<RemoveBookAuthorRequest>.NoRes
{
    private readonly IMediator _mediator;

    public RemoveBookAuthorEndpoint(IMediator mediator)
    {
        ArgumentNullException.ThrowIfNull(mediator);
        _mediator = mediator;
    }

    public override void Configure()
    {
        Post("/api/book/authors/remove");
        AllowAnonymous();
        Description(b =>
        {
            b.Produces(StatusCodes.Status204NoContent);
            b.ProducesProblem(StatusCodes.Status400BadRequest);
            b.WithTags("Book");
        });
        Summary(new Summary());
        PostProcessors(
            new IllegalStateExceptionProcessor<RemoveBookAuthorRequest, object?>(),
            new OptimisticConcurrencyExceptionProcessor<RemoveBookAuthorRequest, object?>()
        );
    }

    public override async Task HandleAsync(RemoveBookAuthorRequest req, CancellationToken ct)
    {
        var command = new RemoveBookAuthor
        {
            BookId = new BookId(req.BookId),
            Author = req.Author
        };
        await _mediator.Send(command, ct);
    }
}

file sealed class Summary : EndpointSummary<RemoveBookAuthorRequest>
{
    public Summary()
    {
        Summary = "Removes the author from the book.";
        ExampleRequest = Examples.RemoveBookAuthorRequest;
    }
}