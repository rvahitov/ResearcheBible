using System.Threading;
using System.Threading.Tasks;
using FastEndpoints;
using Microsoft.AspNetCore.Http;
using ResearchBible.Library.Exceptions;

namespace ResearchBible.Library.Service.PostProcessors;

public sealed class OptimisticConcurrencyExceptionProcessor<TRequest, TResponse>
    : IPostProcessor<TRequest, TResponse>
{
    public async Task PostProcessAsync(IPostProcessorContext<TRequest, TResponse> context, CancellationToken ct)
    {
        if (!context.HasExceptionOccurred) return;
        var optimisticConcurrencyException =
            context.ExceptionDispatchInfo.SourceException as OptimisticConcurrencyException;
        if (optimisticConcurrencyException is null)
            context.ExceptionDispatchInfo.Throw();
        context.MarkExceptionAsHandled();
        await context.HttpContext.Response.SendAsync(
            optimisticConcurrencyException.Message,
            statusCode: StatusCodes.Status409Conflict,
            cancellation: ct
        );
    }
}