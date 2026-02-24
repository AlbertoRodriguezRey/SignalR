using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;

namespace SignalR.Hubs
{
    /// <summary>
    /// Hub de Chat - Demuestra comunicación bidireccional en tiempo real.
    /// - Clientes invocan métodos del servidor: connection.invoke("SendMessage", ...)
    /// - Servidor envía a clientes: Clients.All.SendAsync("ReceiveMessage", ...)
    /// </summary>
    public class ChatHub : Hub
    {
        // Usuarios conectados (ConnectionId -> Username)
        private static readonly ConcurrentDictionary<string, string> _users = new();

        /// <summary>
        /// Unirse al chat con un nombre de usuario.
        /// </summary>
        public async Task JoinChat(string username)
        {
            _users[Context.ConnectionId] = username;

            // Notificar a TODOS los clientes
            await Clients.All.SendAsync("ReceiveMessage", "Sistema", $"{username} se ha unido al chat");

            // Actualizar lista de usuarios
            await BroadcastUserList();
        }

        /// <summary>
        /// Enviar mensaje a todos los clientes conectados.
        /// </summary>
        public async Task SendMessage(string username, string message)
        {
            // Clients.All = Todos los clientes conectados a este hub
            await Clients.All.SendAsync("ReceiveMessage", username, message);
        }

        /// <summary>
        /// Notificar que un usuario está escribiendo.
        /// </summary>
        public async Task UserTyping(string username)
        {
            // Clients.Others = Todos excepto el que llama
            await Clients.Others.SendAsync("UserIsTyping", username);
        }

        /// <summary>
        /// Cuando un usuario se desconecta.
        /// </summary>
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            if (_users.TryRemove(Context.ConnectionId, out var username))
            {
                await Clients.All.SendAsync("ReceiveMessage", "Sistema", $"{username} ha salido del chat");
                await BroadcastUserList();
            }
            await base.OnDisconnectedAsync(exception);
        }

        private async Task BroadcastUserList()
        {
            var users = _users.Values.Distinct().ToList();
            await Clients.All.SendAsync("UpdateUserList", users);
        }
    }
}
