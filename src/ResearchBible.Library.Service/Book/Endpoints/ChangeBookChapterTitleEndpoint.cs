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

public sealed class ChangeBookChapterTitleEndpoint : Ep.Req<ChangeBookChapterTitleRequest>.NoRes
{
    private readonly IMediator _mediator;

    public ChangeBookChapterTitleEndpoint(IMediator mediator)
    {
        ArgumentNullException.ThrowIfNull(mediator);
        _mediator = mediator;
    }

    public override void Configure()
    {
        Post("/api/book/chapters/title");
        AllowAnonymous();
        Description(b =>
        {
            b.Produces(StatusCodes.Status204NoContent);
            b.ProducesProblem(StatusCodes.Status400BadRequest);
            b.WithTags("Book");
        });
        Summary(new Summary());

        PostProcessors(
            new IllegalStateExceptionProcessor<ChangeBookChapterTitleRequest, object?>(),
            new OptimisticConcurrencyExceptionProcessor<ChangeBookChapterTitleRequest, object?>()
        );
    }

    public override async Task HandleAsync(ChangeBookChapterTitleRequest req, CancellationToken ct)
    {
        var command = new ChangeBookChapterTitle
        {
            BookId = new BookId(req.BookId),
            ChapterNumber = req.ChapterNumber,
            NewTitle = req.NewTitle
        };
        await _mediator.Send(command, ct);
    }
}

file sealed class Summary : EndpointSummary<ChangeBookChapterTitleRequest>
{
    public Summary()
    {
        Summary = "Changes the title of a chapter in the book.";
        ExampleRequest = Examples.ChangeBookChapterTitleRequest;
    }
}