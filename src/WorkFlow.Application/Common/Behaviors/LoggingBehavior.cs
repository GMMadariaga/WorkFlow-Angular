using MediatR;
using Microsoft.Extensions.Logging;

namespace WorkFlow.Application.Common.Behaviors;

/// <summary>
/// Logs each command/query request and its duration.
/// Useful for performance monitoring without touching business logic.
/// </summary>
public sealed class LoggingBehavior<TRequest, TResponse>(
    ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;

        logger.LogInformation("Handling {RequestName}", requestName);

        var start = DateTime.UtcNow;
        var response = await next();
        var elapsed = (DateTime.UtcNow - start).TotalMilliseconds;

        logger.LogInformation("Handled {RequestName} in {ElapsedMs}ms", requestName, elapsed);

        return response;
    }
}
