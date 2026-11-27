using System.Text.Json;
using Eboro_api.Features.Tracking.Domain.Contracts;
using Eboro_api.Shared.Abstractions;
using Eboro_api.Infrastructure.Persistence.Contexts;

namespace Eboro_api.Features.Tracking.Commands.DisconnectClient
{
    public class DisconnectClientCommandHandler : ICommandHandler<DisconnectClientCommand>
    {
        private readonly IWebSocketRegistry _registry;
        private readonly BoroContext _context;

        public DisconnectClientCommandHandler(IWebSocketRegistry registry, BoroContext context)
        {
            _registry = registry;
            _context = context;
        }

        public async Task<CommandResult> Handle(DisconnectClientCommand command, CancellationToken cancellationToken = default)
        {
            var ok = await _registry.RemoveAsync(command.Role, command.Socket);
            if (!ok)
                return CommandResult.Fail($"No se encontró el role {command.Role} para desconectar.");

            // Si el role desconectado es un Oficial, notificar a los Gerentes conectados
            if (!string.IsNullOrWhiteSpace(command.Role) &&
                string.Equals(command.Role, "Oficial", StringComparison.OrdinalIgnoreCase))
            {
                string? employeeName = null;
                try
                {
                    if (!string.IsNullOrWhiteSpace(command.UserId) && int.TryParse(command.UserId, out var empId))
                    {
                        var emp = await _context.Employees.FindAsync(new object[] { empId }, cancellationToken);
                        if (emp != null)
                            employeeName = $"{emp.Names} {emp.Surname}".Trim();
                    }
                }
                catch
                {
                    // ignore DB errors
                }

                var notification = new
                {
                    type = "notification",
                    fromRole = "System",
                    payload = new
                    {
                        eventType = "disconnected",
                        role = "Oficial",
                        userId = command.UserId,
                        name = employeeName,
                        message = string.IsNullOrWhiteSpace(employeeName)
                            ? (string.IsNullOrWhiteSpace(command.UserId) ? "Un Oficial se ha desconectado." : $"El Oficial (id={command.UserId}) se ha desconectado.")
                            : $"El Oficial {employeeName} se ha desconectado."
                    }
                };

                var json = JsonSerializer.Serialize(notification);
                try
                {
                    await _registry.SendAsync("Gerente", json, cancellationToken);
                }
                catch
                {
                    // Ignorar errores de notificación para no impactar la desconexión
                }
            }

            return CommandResult.Ok($"Desconectado: {command.Role}");
        }
    }
}