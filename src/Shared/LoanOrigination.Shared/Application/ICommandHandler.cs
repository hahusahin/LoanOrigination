namespace LoanOrigination.Shared.Application;

/// <summary>
/// Handles exactly one command type. One handler per command and never a broadcast: a
/// command is an order, and an order with two recipients has no owner.
/// </summary>
public interface ICommandHandler<TCommand, TResult>
    where TCommand : ICommand<TResult>
{
    Task<TResult> Handle(TCommand command, CancellationToken cancellationToken);
}
