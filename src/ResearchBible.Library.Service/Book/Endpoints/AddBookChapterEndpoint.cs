using System;
using System.Threading;
using System.Threading.Tasks;
using FastEndpoints;
using MediatR;
using Microsoft.AspNetCore.Http;
using ResearchBible.Library.Domain;
using ResearchBible.Library.Domain.Commands;
using ResearchBible.Library.Domain.ValueObject;
using ResearchBible.Library.Service.Book.DTO;
using ResearchBible.Library.Service.PostProcessors;

namespace ResearchBible.Library.Service.Book.Endpoints;

public sealed class AddBookChapterEndpoint : Ep.Req<AddBookChapterRequest>.NoRes
{
    private readonly IMediator _mediator;

    public AddBookChapterEndpoint(IMediator mediator)
    {
        ArgumentNullException.ThrowIfNull(mediator);
        _mediator = mediator;
    }

    public override void Configure()
    {
        Post("/api/book/chapters/add");
        AllowAnonymous();
        Description(b =>
        {
            b.Produces(StatusCodes.Status204NoContent);
            b.ProducesProblem(StatusCodes.Status400BadRequest);
            b.WithTags("Book");
        });
        Summary(new Summary());

        PostProcessors(
            new IllegalStateExceptionProcessor<AddBookChapterRequest, object?>(),
            new OptimisticConcurrencyExceptionProcessor<AddBookChapterRequest, object?>()
        );
    }

    public override async Task HandleAsync(AddBookChapterRequest req, CancellationToken ct)
    {
        var command = new AddBookChapter
        {
            BookId = new BookId(req.BookId),
            Chapter = new Chapter(req.Chapter.Number, req.Chapter.Title)
        };
        await _mediator.Send(command, ct);
    }
}

file sealed class Summary : EndpointSummary<AddBookChapterRequest>
{
    public Summary()
    {
        Summary = "Adds a chapter to the book.";
        ExampleRequest = Examples.AddBookChapterRequest;
    }
}