using System.Diagnostics;
using ElectronicStore.Application.Common.Results;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ElectronicStore.Application.Common.Behaviors;

public sealed class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private static readonly TimeSpan SlowRequestThreshold = TimeSpan.FromMilliseconds(500);

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var startedAt = Stopwatch.GetTimestamp();

        var response = await next();

        var elapsed = Stopwatch.GetElapsedTime(startedAt);
        if (elapsed > SlowRequestThreshold)
            logger.LogWarning("{Request} took {ElapsedMilliseconds} ms", requestName, (long)elapsed.TotalMilliseconds);

        if (response is Result { IsFailure: true } result)
            logger.LogInformation("{Request} failed with {ErrorCode}: {ErrorMessage}", requestName, result.Error.Code, result.Error.Message);

        return response;
    }
}
