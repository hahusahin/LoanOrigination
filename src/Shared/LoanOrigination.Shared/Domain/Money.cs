namespace LoanOrigination.Shared.Domain;

/// <summary>
/// An amount that never travels without its currency. Always decimal, never double:
/// binary floating point cannot hold 0.1 exactly, and a cent that drifts in a credit
/// file is a defect, not a rounding preference.
/// </summary>
public sealed class Money : ValueObject, IComparable<Money>
{
    public Money(decimal amount, Currency currency)
    {
        // (Currency)99 compiles and passes the type checker, so the range is checked
        // here rather than trusted.
        if (!Enum.IsDefined(currency))
        {
            throw new ArgumentOutOfRangeException(nameof(currency), currency, "Unknown currency.");
        }

        Amount = amount;
        Currency = currency;
    }

    public decimal Amount { get; }

    public Currency Currency { get; }

    public static Money Zero(Currency currency) => new(0m, currency);

    public static Money operator +(Money left, Money right)
    {
        EnsureSameCurrency(left, right);
        return new Money(left.Amount + right.Amount, left.Currency);
    }

    // A negative result is allowed on purpose: a difference can fall below zero.
    // "The requested amount must be positive" is a rule of LoanApplication, not of Money.
    public static Money operator -(Money left, Money right)
    {
        EnsureSameCurrency(left, right);
        return new Money(left.Amount - right.Amount, left.Currency);
    }

    public static Money operator *(Money money, decimal factor) =>
        new(money.Amount * factor, money.Currency);

    public static bool operator <(Money left, Money right) => left.CompareTo(right) < 0;

    public static bool operator >(Money left, Money right) => left.CompareTo(right) > 0;

    public static bool operator <=(Money left, Money right) => left.CompareTo(right) <= 0;

    public static bool operator >=(Money left, Money right) => left.CompareTo(right) >= 0;

    public int CompareTo(Money? other)
    {
        ArgumentNullException.ThrowIfNull(other);
        EnsureSameCurrency(this, other);

        return Amount.CompareTo(other.Amount);
    }

    public override string ToString() => $"{Amount} {Currency}";

    protected override IEnumerable<object?> GetEqualityComponents() => [Amount, Currency];

    private static void EnsureSameCurrency(Money left, Money right)
    {
        if (left.Currency != right.Currency)
        {
            throw new MismatchedCurrencyException(left.Currency, right.Currency);
        }
    }
}
