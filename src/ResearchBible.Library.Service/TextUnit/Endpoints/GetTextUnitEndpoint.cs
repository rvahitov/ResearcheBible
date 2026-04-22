using System;
using System.Threading;
using System.Threading.Tasks;
using FastEndpoints;
using MediatR;
using Microsoft.AspNetCore.Http;
using ResearchBible.Library.Domain;
using ResearchBible.Library.Domain.Queries;
using ResearchBible.Library.Service.TextUnit.DTO;

namespace ResearchBible.Library.Service.TextUnit.Endpoints;

public sealed class GetTextUnitEndpoint : Ep.Req<GetTextUnitByIdRequest>.Res<TextUnitInfo>
{
    private readonly IMediator _mediator;

    public GetTextUnitEndpoint(IMediator mediator)
    {
        ArgumentNullException.ThrowIfNull(mediator);
        _mediator = mediator;
    }

    public override void Configure()
    {
        Get("/api/textunit/{Id}");
        Description(b =>
        {
            b.Produces(StatusCodes.Status200OK);
            b.Produces(StatusCodes.Status404NotFound);
            b.Produces(StatusCodes.Status400BadRequest);
            b.Produces(StatusCodes.Status500InternalServerError);
            b.WithTags("TextUnit");
        });
        Summary(new Summary());
        AllowAnonymous();
    }

    public override async Task HandleAsync(GetTextUnitByIdRequest req, CancellationToken ct)
    {
        var textUnitId = new TextUnitId(req.Id);
        var query = new GetTextUnitById { TextUnitId = textUnitId };
        var readModel = await _mediator.Send(query, ct);
        if (readModel == null)
        {
            await Send.NotFoundAsync(cancellation: ct);
            return;
        }

        var dto = new TextUnitInfo
        {
            Id = readModel.Id.Value,
            BookId = readModel.BookId.Value,
            ChapterNumber = readModel.ChapterNumber,
            TextUnitNumber = readModel.TextUnitNumber,
            Text = readModel.Text
        };
        await Send.OkAsync(dto, cancellation: ct);
    }
}

file sealed class Summary : EndpointSummary<GetTextUnitByIdRequest>
{
    public Summary()
    {
        Summary = "Gets a text unit by its ID.";
        ExampleRequest = new GetTextUnitByIdRequest { Id = Examples.TextUnitId };
    }
}