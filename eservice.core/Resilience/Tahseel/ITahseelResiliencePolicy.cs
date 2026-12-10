using Polly.Retry;

namespace core.Resilience.Tahseel;

public interface ITahseelResiliencePolicy
{
    AsyncRetryPolicy GetAsyncRetryPolicy<TException>(int retryCount)
        where TException : Exception;
}
