using Microsoft.AspNetCore.SignalR;

namespace SignalR.Hubs
{
    /// <summary>
    /// Hub de Dashboard - Demuestra Server Push con BackgroundService.
    /// - El servidor envía métricas automáticamente cada 2 segundos.
    /// - Los clientes solo escuchan, no hacen polling.
    /// </summary>
    public class DashboardHub : Hub
    {
        /// <summary>
        /// Al conectarse, el cliente se une al grupo de monitoreo.
        /// El BackgroundService envía métricas solo a este grupo.
        /// </summary>
        public override async Task OnConnectedAsync()
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, "ActiveMonitors");
            await base.OnConnectedAsync();
        }

        /// <summary>
        /// Permite al cliente solicitar una actualización inmediata.
        /// Demuestra que también hay comunicación Cliente -> Servidor.
        /// </summary>
        public async Task RequestUpdate()
        {
            var random = new Random();
            int cpu = random.Next(10, 95);
            int ram = random.Next(30, 80);
            int disk = random.Next(20, 90);
            int network = random.Next(5, 100);

            await Clients.Caller.SendAsync("ReceiveMetrics", cpu, ram, disk, network);
        }
    }
}