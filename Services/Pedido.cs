using EventHandler.Interfaces;
using Microsoft.Extensions.Logging;

namespace EventHandler.Services
{
    public class PedidoService
    {
        private readonly IEventDispatcher _eventDispatcher;
        private readonly ILogger<PedidoService> _logger;
        public PedidoService(IEventDispatcher eventDispatcher, ILogger<PedidoService> logger)
        {
            _eventDispatcher = eventDispatcher;
            _logger = logger;
        }
        public async Task CriarPedidoAsync(int pedidoId, CancellationToken ct)
        {
            _logger.LogInformation("Pedido {PedidoId} criado.", pedidoId);
            var pedidoCriadoEvent = new PedidoCriadoEvent(pedidoId);
            await _eventDispatcher.PublishAsync(pedidoCriadoEvent, ct);
        }
    }
    public record PedidoCriadoEvent(int PedidoId) : IDomainEvent;

    public class EnviarEmailHandler
        : IEventHandler<PedidoCriadoEvent>
    {
        public Task HandleAsync(PedidoCriadoEvent @event, CancellationToken ct)
        {
            throw new Exception("SMTP fora");
        }
    }

    public class AtualizarEstoqueHandler(ILogger<AtualizarEstoqueHandler> logger)
                : IEventHandler<PedidoCriadoEvent>
    {
        private readonly ILogger<AtualizarEstoqueHandler> _logger = logger;

        public Task HandleAsync(PedidoCriadoEvent @event, CancellationToken ct)
        {
            _logger.LogInformation("Estoque atualizado");
            return Task.CompletedTask;
        }
    }
}
