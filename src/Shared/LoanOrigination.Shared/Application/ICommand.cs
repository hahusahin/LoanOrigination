namespace LoanOrigination.Shared.Application;

/// <summary>
/// An intent to change state, named as an imperative: CreateBorrowerCompany. It carries
/// data and nothing else. TResult never appears in a member - it is here so that a
/// caller holding only the command still gets a typed answer back from the dispatcher.
/// </summary>
public interface ICommand<TResult>
{
}
