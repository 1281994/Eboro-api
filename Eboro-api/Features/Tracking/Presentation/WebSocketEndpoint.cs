using Eboro_api.Features.Tracking.Commands.ConnectClient;
using Eboro_api.Features.Tracking.Commands.DisconnectClient;
using Eboro_api.Features.Tracking.Commands.SendToRole;
using Eboro_api.Features.Tracking.Domain.Contracts;
using Eboro_api.Shared.Abstractions;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using Eboro_api.Infrastructure.Persistence.Contexts;

namespace Eboro_api.Features.Tracking.Presentation
{
    /// <summary>
    /// Middleware endpoint that accepts WebSocket connections for real-time tracking and forwards messages between roles.
    /// </summary>
    public class WebSocketEndpoint : IMiddleware
    {
        private readonly ICommandHandler<ConnectClientCommand> _connectHandler;
        private readonly ICommandHandler<SendToRoleCommand> _sendHandler;
        private readonly ICommandHandler<DisconnectClientCommand> _disconnect_handler;
        private readonly BoroContext _context;

        public WebSocketEndpoint(
            ICommandHandler<ConnectClientCommand> connectHandler,
            ICommandHandler<SendToRoleCommand> sendHandler,
            ICommandHandler<DisconnectClientCommand> disconnectHandler,
            BoroContext context)
        {
            _connectHandler = connectHandler;
            _sendHandler = sendHandler;
            _disconnect_handler = disconnectHandler;
            _context = context;
        }
        private static readonly JsonSerializerOptions JsonOpts = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        };

        /// <summary>
        /// Handles the lifecycle of a WebSocket request, wiring connect, message routing, and disconnect logic.
        /// </summary>
        /// <param name="context">Current HTTP context.</param>
        /// <param name="next">Delegate for downstream request processing (unused for sockets).</param>
        /// <returns>Awaitable task representing the socket session.</returns>
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            if (!context.WebSockets.IsWebSocketRequest)
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync("WebSocket expected.");
                return;
            }

            using var ws = await context.WebSockets.AcceptWebSocketAsync();
            var role = (string?)context.Request.Query["role"];
            // Accept userId from querystring (optional)
            var userId = (string?)context.Request.Query["userId"];

            // Sugerencia: evita espacios/acentos en el role del querystring
            // role=Oficial o role=Gerente (y mapear internamente si necesitas mostrar "Oficial de crédito")
            role = string.IsNullOrWhiteSpace(role) ? "Unknown" : role;

            var connectResult = await _connectHandler.Handle(new ConnectClientCommand(role, ws, userId), context.RequestAborted);
            if (!connectResult.Success)
            {
                await ws.CloseAsync(WebSocketCloseStatus.PolicyViolation, connectResult.Message, context.RequestAborted);
                return;
            }

            // Mantener el último fromId recibido por este socket (se usa al desconectar)
            string? lastFromId = userId;

            // Flag para notificar a gerentes la primera vez que este socket envía coords
            bool coordsStartedNotified = false;

            try
            {
                while (ws.State == WebSocketState.Open && !context.RequestAborted.IsCancellationRequested)
                {
                    var text = await ReceiveTextMessageAsync(ws, context.RequestAborted);
                    if (text == null) break;

                    // Intenta deserializar de forma flexible
                    WsEnvelope<JsonElement>? raw = null;
                    try
                    {
                        raw = JsonSerializer.Deserialize<WsEnvelope<JsonElement>>(text, JsonOpts);
                    }
                    catch (Exception ex)
                    {
                        
                        continue;
                    }
                    if (raw == null || string.IsNullOrWhiteSpace(raw.Type)) continue;

                    // Guardar id del remitente si viene en el envelope o dentro del payload (coords tienen userId en el payload)
                    if (!string.IsNullOrWhiteSpace(raw.FromId))
                    {
                        lastFromId = raw.FromId;
                    }
                    else
                    {
                        try
                        {
                            if (raw.Payload.ValueKind == JsonValueKind.Object)
                            {
                                if (raw.Payload.TryGetProperty("userId", out var pid) && pid.ValueKind != JsonValueKind.Null)
                                {
                                    lastFromId = pid.ValueKind == JsonValueKind.String ? pid.GetString() : pid.ToString();
                                }
                                else if (raw.Payload.TryGetProperty("fromId", out var pf) && pf.ValueKind != JsonValueKind.Null)
                                {
                                    lastFromId = pf.ValueKind == JsonValueKind.String ? pf.GetString() : pf.ToString();
                                }
                            }
                        }
                        catch { /* ignore malformed payload */ }
                    }

                    // Normaliza roles por si llegan con acentos/espacios
                    string normalize(string? r) =>
                        string.IsNullOrWhiteSpace(r) ? "" :
                        r.Trim().ToLowerInvariant() switch
                        {
                            "oficial" or "oficial de credito" or "oficial de crédito" => "Oficial",
                            "gerente" => "Gerente",
                            _ => r.Trim()
                        };

                    var fromRole = normalize(raw.FromRole);
                    var toRole = normalize(raw.ToRole);

                    // Regla por defecto: si viene del Oficial y no trae toRole, se envía al Gerente
                    if (string.IsNullOrEmpty(toRole) && fromRole == "Oficial")
                        toRole = "Gerente";

                    // Prepare the text that will be forwarded (may be modified for coords)
                    string? toSend = text;

                    if (raw.Type.Equals("coords", StringComparison.OrdinalIgnoreCase))
                    {
                        // (Opcional) Validar payload coords and enrich with employee info
                        try
                        {
                            var env = JsonSerializer.Deserialize<WsEnvelope<CoordPayload>>(text, JsonOpts);
                            if (env == null) continue;

                            if (env.Payload.Lat is < -90 or > 90 || env.Payload.Lng is < -180 or > 180)
                            {
                                continue;
                            }

                            // Ensure EmployeeId in payload (prefer payload value, then lastFromId)
                            if (string.IsNullOrWhiteSpace(env.Payload.EmployeeId) && !string.IsNullOrWhiteSpace(lastFromId))
                                env.Payload.EmployeeId = lastFromId;

                            // If we have an EmployeeId and no name, try to fetch full name from DB
                            if (string.IsNullOrWhiteSpace(env.Payload.EmployeeName) && !string.IsNullOrWhiteSpace(env.Payload.EmployeeId))
                            {
                                if (int.TryParse(env.Payload.EmployeeId, out var empId))
                                {
                                    try
                                    {
                                        var emp = await _context.Employees.FindAsync(new object[] { empId }, context.RequestAborted);
                                        if (emp != null)
                                        {
                                            env.Payload.EmployeeName = $"{emp.Names} {emp.Surname}".Trim();
                                        }
                                    }
                                    catch { /* ignore DB errors */ }
                                }
                            }

                            // Enviar notificación a Gerentes la primera vez que este socket envía coords (si es Oficial)
                            if (!coordsStartedNotified && fromRole == "Oficial")
                            {
                                coordsStartedNotified = true;
                                try
                                {
                                    var nameToSend = env.Payload.EmployeeName;
                                    if (string.IsNullOrWhiteSpace(nameToSend) && !string.IsNullOrWhiteSpace(env.Payload.EmployeeId))
                                    {
                                        nameToSend = env.Payload.EmployeeId; // fallback to id
                                    }

                                    var notification = new
                                    {
                                        type = "notification",
                                        fromRole = "System",
                                        payload = new
                                        {
                                            eventType = "coords_started",
                                            role = "Oficial",
                                            userId = env.Payload.EmployeeId,
                                            name = nameToSend,
                                            message = string.IsNullOrWhiteSpace(nameToSend) ? "Un Usuario empezó a enviar coordenadas." : $"El usuario {nameToSend} comenzó a enviar coordenadas."
                                        }
                                    };

                                    var jsonNotif = JsonSerializer.Serialize(notification, JsonOpts);
                                    await _sendHandler.Handle(new SendToRoleCommand("Gerente", jsonNotif, FromRole: "System"), context.RequestAborted);
                                }
                                catch { /* ignore notification errors */ }
                            }

                            // Serialize the enriched envelope back to text
                            toSend = JsonSerializer.Serialize(env, JsonOpts);
                        }
                        catch
                        {
                            continue;
                        }
                    }

                    // Handle status messages (e.g. locationEnabled changed)
                    if (raw.Type.Equals("status", StringComparison.OrdinalIgnoreCase))
                    {
                        try
                        {
                            var env = JsonSerializer.Deserialize<WsEnvelope<StatusPayload>>(text, JsonOpts);
                            if (env == null) { toSend = null; continue; }

                            // Ensure employee id in payload (prefer payload value, then lastFromId)
                            if (string.IsNullOrWhiteSpace(env.Payload.EmployeeId) && !string.IsNullOrWhiteSpace(lastFromId))
                                env.Payload.EmployeeId = lastFromId;

                            // Try to enrich with employee name from DB if missing
                            if (string.IsNullOrWhiteSpace(env.Payload.EmployeeName) && !string.IsNullOrWhiteSpace(env.Payload.EmployeeId))
                            {
                                if (int.TryParse(env.Payload.EmployeeId, out var empId))
                                {
                                    try
                                    {
                                        var emp = await _context.Employees.FindAsync(new object[] { empId }, context.RequestAborted);
                                        if (emp != null)
                                        {
                                            env.Payload.EmployeeName = $"{emp.Names} {emp.Surname}".Trim();
                                        }
                                    }
                                    catch { /* ignore DB errors */ }
                                }
                            }

                            // If device disabled location, notify Gerentes
                            if (env.Payload.LocationEnabled.HasValue && env.Payload.LocationEnabled.Value == false && fromRole == "Oficial")
                            {
                                try
                                {
                                    var nameToSend = env.Payload.EmployeeName;
                                    if (string.IsNullOrWhiteSpace(nameToSend) && !string.IsNullOrWhiteSpace(env.Payload.EmployeeId))
                                        nameToSend = env.Payload.EmployeeId;

                                    var notification = new
                                    {
                                        type = "notification",
                                        fromRole = "System",
                                        payload = new
                                        {
                                            eventType = "location_disabled",
                                            role = "Oficial",
                                            userId = env.Payload.EmployeeId,
                                            name = nameToSend,
                                            message = string.IsNullOrWhiteSpace(nameToSend) ? "Un usuario desactivó la ubicación en su dispositivo." : $"El usuario {nameToSend} desactivó la ubicación en su dispositivo."
                                        }
                                    };

                                    var jsonNotif = JsonSerializer.Serialize(notification, JsonOpts);
                                    await _sendHandler.Handle(new SendToRoleCommand("Gerente", jsonNotif, FromRole: "System"), context.RequestAborted);
                                }
                                catch { /* ignore notification errors */ }

                                // We've already sent the notification for this status change.
                                // Do not forward the original 'status' envelope.
                                toSend = null;
                                continue;
                            }

                            // If status didn't trigger a notification (e.g., locationEnabled is true), we still must *not* forward the raw status envelope.
                            toSend = null;
                            continue;
                        }
                        catch
                        {
                            // ignore malformed status payloads
                            toSend = null;
                            continue;
                        }
                    }

                    // Forward only if there is a target role AND there's something to send (avoids forwarding raw status)
                    if (!string.IsNullOrEmpty(toRole) && !string.IsNullOrEmpty(toSend))
                    {
                        // Reenvía el mismo texto al destino (ahora puede haber múltiples sockets por rol)
                        var sendResult = await _sendHandler.Handle(
                            new SendToRoleCommand(toRole, toSend, FromRole: fromRole),
                            context.RequestAborted);

                        Console.WriteLine(sendResult.Success
                            ? $"[{fromRole}] -> [{toRole}] type={raw.Type}"
                            : $"No se pudo reenviar a [{toRole}]: {sendResult.Message}");
                    }
                }
            }
            finally
            {
                // Unregister this exact websocket connection (so other employees with the same role remain connected)
                await _disconnect_handler.Handle(new DisconnectClientCommand(role, ws, lastFromId), CancellationToken.None);
            }

        }

        /// <summary>
        /// Reads text frames from the WebSocket until a full message is assembled or the socket closes.
        /// </summary>
        /// <param name="ws">Connected WebSocket.</param>
        /// <param name="ct">Cancellation token tied to the request.</param>
        /// <returns>The received text payload, or null if the socket closed.</returns>
        private static async Task<string?> ReceiveTextMessageAsync(WebSocket ws, CancellationToken ct)
        {
            var buffer = new byte[4 * 1024];
            var sb = new StringBuilder();

            try
            {
                while (true)
                {
                    WebSocketReceiveResult result;
                    try
                    {
                        result = await ws.ReceiveAsync(new ArraySegment<byte>(buffer), ct);
                    }
                    catch (OperationCanceledException)
                    {
                        return null;
                    }
                    catch (WebSocketException)
                    {
                        return null;
                    }
                    catch (ObjectDisposedException)
                    {
                        return null;
                    }

                    if (result.MessageType == WebSocketMessageType.Close)
                    {
                        try { await ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closing", CancellationToken.None); } catch { }
                        return null;
                    }

                    if (result.MessageType != WebSocketMessageType.Text)
                        continue;

                    sb.Append(Encoding.UTF8.GetString(buffer, 0, result.Count));

                    if (result.EndOfMessage)
                        return sb.ToString();
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
 }
