namespace LoanOrigination.Shared.Application;

/// <summary>
/// The single door every command goes through. The caller names a command and receives a
/// typed result; which handler ran, and what was wrapped around it, is none of its
/// business. That single door is the whole point - logging, validation and transactions
/// get written once here instead of being repeated at every call site.
/// </summary>
public interface ICommandDispatcher
{
    Task<TResult> Send<TResult>(ICommand<TResult> command, CancellationToken cancellationToken = default);
}
