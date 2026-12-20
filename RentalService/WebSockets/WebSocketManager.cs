using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using RentalService.Services;

namespace RentalService.WebSockets
{
    public class WebSocketManager
    {
        private class ClientInfo
        {
            public string ResourceId { get; set; } = "";
            public SemaphoreSlim SendLock { get; } = new(1, 1);
        }

        private readonly ConcurrentDictionary<WebSocket, ClientInfo>
            _clients = new();

        public async Task HandleClientAsync(WebSocket socket)
        {
            var client = new ClientInfo();
            _clients.TryAdd(socket, client);

            var buffer = new byte[4096];

            try
            {
                while (socket.State == WebSocketState.Open)
                {
                    using var messageStream = new MemoryStream();

                    WebSocketReceiveResult result;

                    do
                    {
                        result = await socket.ReceiveAsync(
                            new ArraySegment<byte>(buffer),
                            CancellationToken.None);

                        if (result.MessageType == WebSocketMessageType.Close)
                            return;

                        messageStream.Write(buffer, 0, result.Count);

                    } while (!result.EndOfMessage);

                    string message = Encoding.UTF8.GetString(
                        messageStream.ToArray());

                    await ProcessMessageAsync(socket, client, message);
                }
            }
            catch (WebSocketException)
            {
                // Client disconnected.
            }
            finally
            {
                _clients.TryRemove(socket, out _);

                if (socket.State == WebSocketState.Open ||
                    socket.State == WebSocketState.CloseReceived)
                {
                    await socket.CloseAsync(
                        WebSocketCloseStatus.NormalClosure,
                        "Connection closed",
                        CancellationToken.None);
                }
            }
        }

        private async Task ProcessMessageAsync(
            WebSocket socket,
            ClientInfo client,
            string message)
        {
            try
            {
                using JsonDocument document = JsonDocument.Parse(message);

                string action = document.RootElement
                    .GetProperty("action").GetString() ?? "";

                if (action.ToLower() != "subscribe")
                {
                    await SendAsync(socket, client, new
                    {
                        type = "error",
                        message = "Unsupported action."
                    });

                    return;
                }

                string resourceId = document.RootElement
                    .GetProperty("resourceId").GetString() ?? "";

                if (!RentalValidator.IsValidResourceId(resourceId))
                {
                    await SendAsync(socket, client, new
                    {
                        type = "error",
                        message = "Invalid Resource ID."
                    });

                    return;
                }

                client.ResourceId = resourceId;

                await SendAsync(socket, client, new
                {
                    type = "ack",
                    message = "Subscribed successfully.",
                    resourceId = resourceId
                });
            }
            catch
            {
                await SendAsync(socket, client, new
                {
                    type = "error",
                    message = "Invalid JSON message."
                });
            }
        }

        public async Task NotifyAsync(
            string transactionId,
            string resourceId,
            string eventType,
            int remainingCredits)
        {
            var notification = new
            {
                transactionId,
                resourceId,
                eventType,
                remainingCredits
            };

            foreach (var item in _clients)
            {
                if (item.Value.ResourceId == resourceId &&
                    item.Key.State == WebSocketState.Open)
                {
                    await SendAsync(
                        item.Key,
                        item.Value,
                        notification);
                }
            }
        }

        private static async Task SendAsync(
            WebSocket socket,
            ClientInfo client,
            object data)
        {
            if (socket.State != WebSocketState.Open)
                return;

            string json = JsonSerializer.Serialize(data);
            byte[] bytes = Encoding.UTF8.GetBytes(json);

            await client.SendLock.WaitAsync();

            try
            {
                if (socket.State == WebSocketState.Open)
                {
                    await socket.SendAsync(
                        new ArraySegment<byte>(bytes),
                        WebSocketMessageType.Text,
                        true,
                        CancellationToken.None);
                }
            }
            finally
            {
                client.SendLock.Release();
            }
        }
    }
}