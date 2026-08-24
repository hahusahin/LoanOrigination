using System.Collections.Concurrent;

namespace LoanOrigination.Shared.Application;

/// <summary>
/// Resolves the handler registered for the command it is handed, and calls it. The
/// caller knows the command's type at compile time and this class does not, so the
/// closing move - reaching the handler's own command type - is delegated to a wrapper
/// built once per command type and kept, because MakeGenericType is not cheap enough to
/// run on every request.
/// </summary>
internal sealed class CommandDispatcher(IServiceProvider serviceProvider) : ICommandDispatcher
{
    // Static, so the wrappers survive the scope this dispatcher was resolved in. They
    // hold no state of their own; the service provider arrives as an argument.
    private static readonly ConcurrentDictionary<Type, object> Wrappers = new();

    public Task<TResult> Send<TResult>(ICommand<TResult> command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var wrapper = (CommandHandlerWrapper<TResult>)Wrappers.GetOrAdd(
            command.GetType(),
            static (commandType, resultType) => Activator.CreateInstance(
                typeof(CommandHandlerWrapper<,>).MakeGenericType(commandType, resultType))!,
            typeof(TResult));

        return wrapper.Handle(command, serviceProvider, cancellationToken);
    }
}
