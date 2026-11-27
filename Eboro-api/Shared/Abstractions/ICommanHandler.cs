namespace Eboro_api.Shared.Abstractions
{
    public interface ICommandHandler<TCommand>
    {
        Task<CommandResult> Handle(TCommand command, CancellationToken cancellationToken = default);
    }

    public interface IQueryHandler<TQuery, TResult>
    {
        Task<TResult> Handle(TQuery query, CancellationToken cancellationToken = default);
    }

    public class CommandResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public object? Data { get; set; }

        public static CommandResult Ok(string message = "", object? data = null)
            => new CommandResult { Success = true, Message = message, Data = data };

        public static CommandResult Fail(string message)
            => new CommandResult { Success = false, Message = message, Data = null };

    }

}
