namespace LoanOrigination.Shared.Domain;

/// <summary>
/// Amounts in different currencies cannot be combined without an exchange rate, and
/// the domain deliberately has none: converting money is a decision with a date, a
/// source and an audit trail, not an arithmetic detail.
/// </summary>
public sealed class MismatchedCurrencyException : DomainException
{
    public MismatchedCurrencyException(Currency left, Currency right)
        : base($"Cannot combine an amount in {left} with an amount in {right}.")
    {
    }
}
