using System;
using System.Collections.Immutable;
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

public sealed class CreateBookEndpoint : Ep.Req<CreateBookRequest>.NoRes
{
    private readonly IMediator _mediator;

    public CreateBookEndpoint(IMediator mediator)
    {
        ArgumentNullException.ThrowIfNull(mediator);
        _mediator = mediator;
    }

    public override void Configure()
    {
        Post("/api/book");
        Description(b =>
        {
            b.Produces(StatusCodes.Status201Created);
            b.ProducesProblem(StatusCodes.Status400BadRequest);
            b.WithTags("Book");
        });
        Summary(new Summary());
        AllowAnonymous();
        PostProcessor<IllegalStateExceptionProcessor<CreateBookRequest, object?>>();
    }

    public override async Task HandleAsync(CreateBookRequest req, CancellationToken ct)
    {
        var command = new CreateBook
        {
            BookId = new BookId(req.BookId),
            Title = req.Title,
            Language = req.Language,
            Authors = ImmutableHashSet.Create(req.Authors)
        };
        await _mediator.Send(command, ct);
        await Send.CreatedAtAsync<GetBookByIdEndpoint>(new { Id = req.BookId }, cancellation: ct);
    }
}

file sealed class Summary : EndpointSummary<CreateBookRequest>
{
    public Summary()
    {
        Summary = "Creates a new book.";
        ExampleRequest = new CreateBookRequest
        {
            BookId = Guid.Parse("09976A79-35E6-4379-B3CA-8084CED35963"),
            Title = "My awesome book",
            Language = "ENG",
            Authors = ["John Doe"]
        };
    }
}