using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace EventHandler.Interfaces
{
    public interface IEventDispatcher
    {
        Task PublishAsync<TEvent>(TEvent @event, CancellationToken ct = default)
            where TEvent : IDomainEvent;
    }

    public class EventDispatcher(
        IServiceProvider provider,
        ILogger<EventDispatcher> logger) : IEventDispatcher
    {
        private readonly IServiceProvider _provider = provider;
        private readonly ILogger<EventDispatcher> _logger = logger;

        public async Task PublishAsync<TEvent>(
            TEvent @event,
            CancellationToken ct = default)
            where TEvent : IDomainEvent
        {
            var handlers = _provider
                .GetServices<IEventHandler<TEvent>>();

            var tasks = handlers.Select(handler =>
                Task.Run(async () =>
                {
                    try
                    {
                        await RetryPolicy.ExecuteAsync(
                            () => handler.HandleAsync(@event, ct)
                        );
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex,
                            "Erro no handler {Handler}",
                            handler.GetType().Name);
                    }
                }, ct)
            );

            await Task.WhenAll(tasks);
        }
    }


}
