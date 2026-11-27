using Eboro_api.Features.Tracking.Domain.Contracts;
using Eboro_api.Shared.Abstractions;

namespace Eboro_api.Features.Tracking.Commands.SendToRole
{
    public class SendToRoleCommandHandler : ICommandHandler<SendToRoleCommand>
    {
        private readonly IWebSocketRegistry _registry;

        public SendToRoleCommandHandler(IWebSocketRegistry registry)
        {
            _registry = registry;
        }

        public async Task<CommandResult> Handle(SendToRoleCommand command, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(command.ToRole))
                return CommandResult.Fail("ToRole es requerido.");

            var ok = await _registry.SendAsync(command.ToRole, command.Message, cancellationToken);
            return ok
                ? CommandResult.Ok($"Mensaje enviado a {command.ToRole}", new { command.FromRole })
                : CommandResult.Fail($"El role destino {command.ToRole} no está conectado.");
        }
    }
}