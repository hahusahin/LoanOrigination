using Microsoft.Extensions.DependencyInjection;

namespace LoanOrigination.Shared.Application;

/// <summary>
/// The bridge between a command whose type is only known at run time and a handler whose
/// signature demands that exact type. The dispatcher can hold this base class because
/// TResult is all it knows at compile time; the subclass carries TCommand and is the one
/// place the cast happens, written once instead of by reflection at every call.
/// </summary>
internal abstract class CommandHandlerWrapper<TResult>
{
    public abstract Task<TResult> Handle(
        ICommand<TResult> command,
        IServiceProvider serviceProvider,
        CancellationToken cancellationToken);
}

internal sealed class CommandHandlerWrapper<TCommand, TResult> : CommandHandlerWrapper<TResult>
    where TCommand : ICommand<TResult>
{
    public override Task<TResult> Handle(
        ICommand<TResult> command,
        IServiceProvider serviceProvider,
        CancellationToken cancellationToken) =>
        serviceProvider
            .GetRequiredService<ICommandHandler<TCommand, TResult>>()
            .Handle((TCommand)command, cancellationToken);
}
