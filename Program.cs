using EventHandler.Interfaces;
using EventHandler.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

var serviceProvider = new ServiceCollection()
    .AddLogging(config =>
    {
        config.AddConsole();
        config.SetMinimumLevel(LogLevel.Information);
    })
    .AddScoped<IEventDispatcher, EventDispatcher>()
    .AddScoped<IEventHandler<PedidoCriadoEvent>, EnviarEmailHandler>()
    .AddScoped<IEventHandler<PedidoCriadoEvent>, AtualizarEstoqueHandler>()
    .AddScoped<PedidoService>()
    .BuildServiceProvider();


var pedidoService = serviceProvider
    .GetRequiredService<PedidoService>();
await pedidoService.CriarPedidoAsync(1, CancellationToken.None);



