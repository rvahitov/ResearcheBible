using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FastEndpoints;
using MediatR;
using Microsoft.AspNetCore.Http;
using ResearchBible.Library.Domain;
using ResearchBible.Library.Domain.Queries;
using ResearchBible.Library.Service.Book.DTO;

namespace ResearchBible.Library.Service.Book.Endpoints;

public sealed class GetBookByIdEndpoint : Ep.Req<GetBookByIdRequest>.Res<FullBookInfo>
{
    private readonly IMediator _mediator;

    public GetBookByIdEndpoint(IMediator mediator)
    {
        ArgumentNullException.ThrowIfNull(mediator);
        _mediator = mediator;
    }

    public override void Configure()
    {
        Get("/api/book/{Id}");
        Description(b =>
        {
            b.Produces(StatusCodes.Status200OK, contentType: "application/json");
            b.ProducesProblem(StatusCodes.Status404NotFound);
            b.ProducesProblem(StatusCodes.Status400BadRequest);
            b.WithTags("Book");
        });
        Summary(new Summary());
        AllowAnonymous();
    }

    public override async Task HandleAsync(GetBookByIdRequest req, CancellationToken ct)
    {
        var request = new GetBookById { BookId = new BookId(req.Id) };
        var book = await _mediator.Send(request, ct);
        if (book == null)
        {
            await Send.NotFoundAsync(cancellation: ct);
            return;
        }

        var dto = new FullBookInfo
        {
            Id = book.Id.Value,
            Title = book.Title,
            Language = book.Language,
            Authors = [..book.Authors],
            Chapters = [..book.Chapters.Select(c => new ChapterInfo { Number = c.ChapterNumber, Title = c.Title })]
        };
        await Send.OkAsync(dto, ct);
    }
}

file sealed class Summary : EndpointSummary<GetBookByIdRequest>
{
    public Summary()
    {
        Summary = "Gets a book by its ID.";
        var id = Guid.Parse("09976A79-35E6-4379-B3CA-8084CED35963");
        ExampleRequest = new GetBookByIdRequest
        {
            Id = id
        };
        ResponseExamples = new Dictionary<int, object>
        {
            [200] =
                new FullBookInfo
                {
                    Id = id,
                    Title = "My awesome book",
                    Language = "ENG",
                    Authors = ["John Doe"],
                    Chapters = []
                }
        };
    }
}