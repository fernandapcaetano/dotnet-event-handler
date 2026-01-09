namespace EventHandler.Interfaces
{
    public static class RetryPolicy
    {
        public static async Task ExecuteAsync(
            Func<Task> action,
            int maxRetries = 3,
            int delayMs = 200)
        {
            for (int attempt = 1; attempt <= maxRetries; attempt++)
            {
                try
                {
                    await action();
                    return;
                }
                catch when (attempt < maxRetries)
                {
                    await Task.Delay(delayMs * attempt);
                }
            }
        }
    }

}
