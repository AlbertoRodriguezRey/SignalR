using Microsoft.AspNetCore.SignalR;
using SignalR.Hubs;

namespace SignalR.Services
{
    /// <summary>
    /// BackgroundService que envía métricas del servidor cada 2 segundos.
    /// Demuestra el patrón "Server Push" - el servidor envía sin que el cliente pida.
    /// </summary>
    public class ServerMonitorService : BackgroundService
    {
        private readonly IHubContext<DashboardHub> _hubContext;
        private readonly ILogger<ServerMonitorService> _logger;

        public ServerMonitorService(
            IHubContext<DashboardHub> hubContext,
            ILogger<ServerMonitorService> logger)
        {
            _hubContext = hubContext;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var random = new Random();

            // Esperar 2 segundos para que los clientes se conecten
            await Task.Delay(2000, stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    // Simular métricas del servidor
                    int cpu = random.Next(10, 95);
                    int ram = random.Next(30, 80);
                    int disk = random.Next(20, 90);
                    int network = random.Next(5, 100);

                    // PUSH: Enviar a todos los clientes en el grupo "ActiveMonitors"
                    await _hubContext.Clients.Group("ActiveMonitors")
                        .SendAsync("ReceiveMetrics", cpu, ram, disk, network, cancellationToken: stoppingToken);

                    // Alertas cuando hay valores críticos
                    if (cpu > 85)
                    {
                        await _hubContext.Clients.Group("ActiveMonitors")
                            .SendAsync("ReceiveAlert", $"⚠️ CPU al {cpu}%", cancellationToken: stoppingToken);
                    }

                    // Esperar 2 segundos
                    await Task.Delay(2000, stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al enviar métricas");
                }
            }
        }
    }
}
