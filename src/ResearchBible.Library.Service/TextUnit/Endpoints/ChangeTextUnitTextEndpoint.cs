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

public sealed class ChangeTextUnitTextEndpoint : Ep.Req<ChangeTextUnitTextRequest>.NoRes
{
    private readonly IMediator _mediator;

    public ChangeTextUnitTextEndpoint(IMediator mediator)
    {
        ArgumentNullException.ThrowIfNull(mediator);
        _mediator = mediator;
    }

    public override void Configure()
    {
        Post("/api/textunit/{Id}");
        Description(b =>
        {
            b.Produces(StatusCodes.Status204NoContent);
            b.ProducesProblem(StatusCodes.Status400BadRequest);
            b.ProducesProblem(StatusCodes.Status409Conflict);
            b.WithTags("TextUnit");
        });
        Summary(new Summary());
        PostProcessors(
            new IllegalStateExceptionProcessor<ChangeTextUnitTextRequest, object?>(),
            new OptimisticConcurrencyExceptionProcessor<ChangeTextUnitTextRequest, object?>()
        );
        AllowAnonymous();
    }

    public override async Task HandleAsync(ChangeTextUnitTextRequest req, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(req);
        var cmd = new ChangeTextUnitText
        {
            TextUnitId = new TextUnitId(req.Id),
            NewText = req.NewText,
        };
        await _mediator.Send(cmd, ct);
        await Send.NoContentAsync(cancellation: ct);
    }
}

file sealed class Summary : EndpointSummary<ChangeTextUnitTextRequest>
{
    public Summary()
    {
        Summary = "Changes the text of a text unit.";
        ExampleRequest = Examples.ChangeTextUnitTextRequest;
    }
}