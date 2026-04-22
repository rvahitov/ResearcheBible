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

public sealed class AddBookAuthorEndpoint : Ep.Req<AddBookAuthorRequest>.NoRes
{
    private readonly IMediator _mediator;

    public AddBookAuthorEndpoint(IMediator mediator)
    {
        ArgumentNullException.ThrowIfNull(mediator);
        _mediator = mediator;
    }

    public override void Configure()
    {
        Post("/api/book/authors/add");
        Description(b =>
        {
            b.Produces(StatusCodes.Status204NoContent);
            b.ProducesProblem(StatusCodes.Status400BadRequest);
            b.WithTags("Book");
        });
        Summary(new Summary());
        AllowAnonymous();
        PostProcessors(
            new IllegalStateExceptionProcessor<AddBookAuthorRequest, object?>(),
            new OptimisticConcurrencyExceptionProcessor<AddBookAuthorRequest, object?>()
        );
    }

    public override async Task HandleAsync(AddBookAuthorRequest req, CancellationToken ct)
    {
        var command = new AddBookAuthor
        {
            BookId = new BookId(req.Id),
            Author = req.Author
        };
        await _mediator.Send(command, ct);
    }
}

file sealed class Summary : EndpointSummary<AddBookAuthorRequest>
{
    public Summary()
    {
        Summary = "Adds an author to a book.";
        ExampleRequest = new AddBookAuthorRequest
        {
            Id = Guid.Parse("09976A79-35E6-4379-B3CA-8084CED35963"),
            Author = "Unknown"
        };
    }
}