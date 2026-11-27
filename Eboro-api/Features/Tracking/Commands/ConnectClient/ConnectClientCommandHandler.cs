using System.Text.Json;
using Eboro_api.Features.Tracking.Domain.Contracts;
using Eboro_api.Shared.Abstractions;
using Eboro_api.Infrastructure.Persistence.Contexts;

namespace Eboro_api.Features.Tracking.Commands.ConnectClient
{
    public class ConnectClientCommandHandler : ICommandHandler<ConnectClientCommand>
    {
        private readonly IWebSocketRegistry _registry;
        private readonly BoroContext _context;

        public ConnectClientCommandHandler(IWebSocketRegistry registry, BoroContext context)
        {
            _registry = registry;
            _context = context;
        }

        public async Task<CommandResult> Handle(ConnectClientCommand command, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(command.Role))
                return CommandResult.Fail("El role es requerido.");

            var ok = await _registry.RegisterAsync(command.Role, command.Socket, cancellationToken);
            if (!ok)
                return CommandResult.Fail($"No se pudo registrar el role {command.Role}.");

            // Si es Oficial, notificar a Gerentes que este empleado se conectó (intentar obtener nombre desde DB si UserId está presente)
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
                catch { /* ignore DB errors */ }

                var notification = new
                {
                    type = "notification",
                    fromRole = "System",
                    payload = new
                    {
                        eventType = "connected",
                        role = "Oficial",
                        userId = command.UserId,
                        name = employeeName,
                        message = string.IsNullOrWhiteSpace(employeeName) ? "Un Oficial se ha conectado." : $"El Oficial {employeeName} se ha conectado."
                    }
                };

                var json = JsonSerializer.Serialize(notification);
                try
                {
                    await _registry.SendAsync("Gerente", json, cancellationToken);
                }
                catch { /* ignore notification errors */ }
            }

            return CommandResult.Ok($"Conectado: {command.Role}");
        }
    }
}
