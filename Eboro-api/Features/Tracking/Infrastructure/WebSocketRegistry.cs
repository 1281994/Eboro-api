using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using Eboro_api.Features.Tracking.Domain.Contracts;

namespace Eboro_api.Features.Tracking.Infrastructure
{
    public class WebSocketRegistry : IWebSocketRegistry
    {
        // role -> (connectionId -> socket)
        private readonly ConcurrentDictionary<string, ConcurrentDictionary<string, WebSocket>> _clients
            = new(StringComparer.OrdinalIgnoreCase);

        // reverse mapping to locate role + id by socket instance
        private readonly ConcurrentDictionary<WebSocket, (string Role, string Id)> _reverse
            = new();

        public Task<bool> RegisterAsync(string role, WebSocket socket, CancellationToken ct)
        {
            // Clean up closed sockets for the role
            var roleDict = _clients.GetOrAdd(role, _ => new ConcurrentDictionary<string, WebSocket>());

            // Add a new connection id for this socket
            var id = Guid.NewGuid().ToString("N");
            roleDict[id] = socket;
            _reverse[socket] = (role, id);

            return Task.FromResult(true);
        }

        public Task<WebSocket?> GetAsync(string role)
        {
            if (_clients.TryGetValue(role, out var roleDict))
            {
                foreach (var kv in roleDict)
                {
                    var ws = kv.Value;
                    if (ws != null && ws.State == WebSocketState.Open)
                        return Task.FromResult<WebSocket?>(ws);

                    // remove closed
                    roleDict.TryRemove(kv.Key, out _);
                    if (ws != null) _reverse.TryRemove(ws, out _);
                }

                // if empty remove role
                if (roleDict.IsEmpty)
                    _clients.TryRemove(role, out _);
            }

            return Task.FromResult<WebSocket?>(null);
        }

        public Task<IReadOnlyDictionary<string, WebSocket>> GetAllAsync()
        {
            var flat = new ConcurrentDictionary<string, WebSocket>(StringComparer.OrdinalIgnoreCase);

            foreach (var roleEntry in _clients)
            {
                var role = roleEntry.Key;
                var dict = roleEntry.Value;

                foreach (var kv in dict)
                {
                    var id = kv.Key;
                    var ws = kv.Value;
                    if (ws == null || ws.State != WebSocketState.Open)
                    {
                        dict.TryRemove(id, out _);
                        if (ws != null) _reverse.TryRemove(ws, out _);
                        continue;
                    }

                    // Key format: "role:id" to allow multiple entries per role
                    flat[$"{role}:{id}"] = ws;
                }

                if (dict.IsEmpty)
                    _clients.TryRemove(role, out _);
            }

            return Task.FromResult((IReadOnlyDictionary<string, WebSocket>)flat);
        }

        public Task<bool> RemoveAsync(string role, WebSocket? socket = null)
        {
            // If a socket is provided, remove only that specific connection.
            if (socket != null)
            {
                if (_reverse.TryRemove(socket, out var info))
                {
                    if (_clients.TryGetValue(info.Role, out var dict))
                    {
                        dict.TryRemove(info.Id, out _);
                        if (dict.IsEmpty)
                            _clients.TryRemove(info.Role, out _);
                    }

                    try
                    {
                        if (socket.State == WebSocketState.Open)
                            socket.Abort();
                    }
                    catch { /* ignore */ }

                    return Task.FromResult(true);
                }

                // If reverse lookup didn't find it, try removing by role scanning
                if (_clients.TryGetValue(role, out var roleDict))
                {
                    foreach (var kv in roleDict)
                    {
                        if (ReferenceEquals(kv.Value, socket))
                        {
                            roleDict.TryRemove(kv.Key, out _);
                            _reverse.TryRemove(socket, out _);
                            if (roleDict.IsEmpty) _clients.TryRemove(role, out _);
                            try
                            {
                                if (socket.State == WebSocketState.Open)
                                    socket.Abort();
                            }
                            catch { /* ignore */ }

                            return Task.FromResult(true);
                        }
                    }
                }

                return Task.FromResult(false);
            }

            // If socket is null, remove all connections for the role
            if (_clients.TryRemove(role, out var removed))
            {
                foreach (var kv in removed)
                {
                    var ws = kv.Value;
                    if (ws != null)
                    {
                        _reverse.TryRemove(ws, out _);
                        try
                        {
                            if (ws.State == WebSocketState.Open)
                                ws.Abort();
                        }
                        catch { /* ignore */ }
                    }
                }

                return Task.FromResult(true);
            }

            return Task.FromResult(false);
        }

        public async Task<bool> SendAsync(string toRole, string message, CancellationToken ct)
        {
            if (!_clients.TryGetValue(toRole, out var roleDict))
                return false;

            var bytes = Encoding.UTF8.GetBytes(message);
            var sentAtLeastOne = false;
            var tasks = new List<Task>();

            foreach (var kv in roleDict)
            {
                var id = kv.Key;
                var ws = kv.Value;
                if (ws == null) continue;

                if (ws.State != WebSocketState.Open)
                {
                    roleDict.TryRemove(id, out _);
                    _reverse.TryRemove(ws, out _);
                    continue;
                }

                try
                {
                    tasks.Add(ws.SendAsync(bytes, WebSocketMessageType.Text, true, ct)
                        .ContinueWith(t =>
                        {
                            if (t.IsCompletedSuccessfully) sentAtLeastOne = true;
                            else
                            {
                                // if failed, try remove the socket
                                roleDict.TryRemove(id, out _);
                                _reverse.TryRemove(ws, out _);
                            }
                        }, ct));
                }
                catch
                {
                    roleDict.TryRemove(id, out _);
                    _reverse.TryRemove(ws, out _);
                }
            }

            if (tasks.Count > 0)
            {
                try { await Task.WhenAll(tasks); } catch { /* ignore individual send errors */ }
            }

            // clean role dict if empty
            if (roleDict.IsEmpty)
                _clients.TryRemove(toRole, out _);

            return sentAtLeastOne;
        }

        public Task<int> CountAsync()
        {
            var total = 0;
            foreach (var roleDict in _clients.Values)
            {
                total += roleDict.Count;
            }
            return Task.FromResult(total);
        }
    }
}