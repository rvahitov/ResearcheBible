using System;
using System.Threading;
using System.Threading.Tasks;
using FastEndpoints;
using MediatR;
using Microsoft.AspNetCore.Http;
using ResearchBible.Library.Domain;
using ResearchBible.Library.Domain.Commands;
using ResearchBible.Library.Service.PostProcessors;
using ResearchBible.Library.Service.TextUnit.DTO;

namespace ResearchBible.Library.Service.TextUnit.Endpoints;

public sealed class CreateTextUnitEndpoint : Ep.Req<CreateTextUnitRequest>.NoRes
{
    private readonly IMediator _mediator;

    public CreateTextUnitEndpoint(IMediator mediator)
    {
        ArgumentNullException.ThrowIfNull(mediator);
        _mediator = mediator;
    }

    public override void Configure()
    {
        Post("/api/textunit");
        Description(b =>
        {
            b.Produces(StatusCodes.Status201Created);
            b.ProducesProblem(StatusCodes.Status400BadRequest);
            b.WithTags("TextUnit");
        });
        Summary(new Summary());
        AllowAnonymous();
        PostProcessor<IllegalStateExceptionProcessor<CreateTextUnitRequest, object?>>();
    }

    public override async Task HandleAsync(CreateTextUnitRequest req, CancellationToken ct)
    {
        var cmd = new CreateTextUnit
        {
            BookId = new BookId(req.BookId),
            ChapterNumber = req.ChapterNumber,
            TextUnitNumber = req.TextUnitNumber,
            Text = req.Text
        };
        var textUnitId = await _mediator.Send(cmd, ct);
        await Send.CreatedAtAsync<GetTextUnitEndpoint>(new { Id = textUnitId.Value }, cancellation: ct);
    }
}

file sealed class Summary : EndpointSummary<CreateTextUnitRequest>
{
    public Summary()
    {
        Summary = "Creates a new text unit.";
        ExampleRequest = Examples.CreateTextUnitRequest;
    }
}