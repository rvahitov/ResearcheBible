using System.Threading;
using System.Threading.Tasks;
using FastEndpoints;
using Microsoft.AspNetCore.Http;
using ResearchBible.Library.Exceptions;

namespace ResearchBible.Library.Service.PostProcessors;

public sealed class IllegalStateExceptionProcessor<TRequest, TResponse>
    : IPostProcessor<TRequest, TResponse>
{
    public async Task PostProcessAsync(IPostProcessorContext<TRequest, TResponse> context, CancellationToken ct)
    {
        if (!context.HasExceptionOccurred) return;
        var illegalStateException = context.ExceptionDispatchInfo.SourceException as IllegalStateException;
        if (illegalStateException is null)
            context.ExceptionDispatchInfo.Throw();
        context.MarkExceptionAsHandled();
        await context.HttpContext.Response.SendAsync(
            illegalStateException.Message,
            statusCode: StatusCodes.Status400BadRequest,
            cancellation: ct
        );
    }
}