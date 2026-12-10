using Polly;
using Polly.Retry;

namespace core.Resilience.Tahseel;

public sealed class TahseelResiliencePolicy : ITahseelResiliencePolicy
{
    public AsyncRetryPolicy GetAsyncRetryPolicy<TException>(int retryCount)
        where TException : Exception
    {
        return Policy
            .Handle<TException>()
            .WaitAndRetryAsync(
                retryCount,
                retryAttempt => TimeSpan.FromMinutes(retryAttempt),
                (exception, timespan, currentRetryCount, context) =>
                {
                    Console.WriteLine($"Retry number {currentRetryCount} for tahseel api call..");
                    if (currentRetryCount == retryCount)
                    {
                        throw exception;
                    }
                }
            );
    }
}
