namespace QA_Automation.Core.Utilities
{
    /// <summary>
    /// Provides retry logic with configurable delay and backoff for flaky operations.
    /// </summary>
    public static class RetryHelper
    {
        public static T Execute<T>(Func<T> action, int maxRetries = 3, TimeSpan? delay = null)
        {
            var retryDelay = delay ?? TimeSpan.FromSeconds(1);
            Exception? lastException = null;

            for (int attempt = 0; attempt <= maxRetries; attempt++)
            {
                try
                {
                    return action();
                }
                catch (Exception ex)
                {
                    lastException = ex;
                    if (attempt < maxRetries)
                    {
                        Logger.Instance.Warning("Retry {Attempt}/{MaxRetries} failed: {Message}", attempt + 1, maxRetries, ex.Message);
                        Thread.Sleep(retryDelay);
                    }
                }
            }

            throw new AggregateException($"Action failed after {maxRetries + 1} attempts.", lastException!);
        }

        public static void Execute(Action action, int maxRetries = 3, TimeSpan? delay = null)
        {
            Execute(() => { action(); return true; }, maxRetries, delay);
        }

        public static async Task<T> ExecuteAsync<T>(Func<Task<T>> action, int maxRetries = 3, TimeSpan? delay = null)
        {
            var retryDelay = delay ?? TimeSpan.FromSeconds(1);
            Exception? lastException = null;

            for (int attempt = 0; attempt <= maxRetries; attempt++)
            {
                try
                {
                    return await action().ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    lastException = ex;
                    if (attempt < maxRetries)
                    {
                        Logger.Instance.Warning("Retry {Attempt}/{MaxRetries} failed: {Message}", attempt + 1, maxRetries, ex.Message);
                        await Task.Delay(retryDelay).ConfigureAwait(false);
                    }
                }
            }

            throw new AggregateException($"Action failed after {maxRetries + 1} attempts.", lastException!);
        }

        public static async Task ExecuteAsync(Func<Task> action, int maxRetries = 3, TimeSpan? delay = null)
        {
            await ExecuteAsync(async () => { await action().ConfigureAwait(false); return true; }, maxRetries, delay).ConfigureAwait(false);
        }
    }
}
