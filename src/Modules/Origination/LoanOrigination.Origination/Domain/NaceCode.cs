using LoanOrigination.Shared.Domain;

namespace LoanOrigination.Origination.Domain;

/// <summary>
/// What line of business the company is in, in the European NACE Rev. 2 classification:
/// four digits for the class, six for the national breakdown Turkey adds on top. Risk
/// policy is written per sector, so this is a scoring input, not a label.
/// </summary>
internal sealed class NaceCode : ValueObject
{
    private const int ClassDigits = 4;
    internal const int ActivityDigits = 6;

    public NaceCode(string value)
    {
        if (string.IsNullOrWhiteSpace(value)
            || (value.Length != ClassDigits && value.Length != ActivityDigits)
            || !value.All(char.IsAsciiDigit))
        {
            throw new InvalidNaceCodeException(
                $"A NACE code must be {ClassDigits} or {ActivityDigits} digits.");
        }

        Value = value;
    }

    public string Value { get; }

    public override string ToString() => Value;

    protected override IEnumerable<object?> GetEqualityComponents() => [Value];
}
