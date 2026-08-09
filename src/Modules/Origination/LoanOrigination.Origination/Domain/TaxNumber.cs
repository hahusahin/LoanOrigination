using LoanOrigination.Shared.Domain;

namespace LoanOrigination.Origination.Domain;

/// <summary>
/// A Turkish tax identification number (VKN): ten digits whose last one is a checksum
/// over the first nine. Checking it once here is what lets the rest of the system stop
/// asking - holding a TaxNumber is itself the proof that it is well formed.
/// </summary>
internal sealed class TaxNumber : ValueObject
{
    internal const int Digits = 10;

    public TaxNumber(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length != Digits || !value.All(char.IsAsciiDigit))
        {
            throw new InvalidTaxNumberException($"A tax number must be exactly {Digits} digits.");
        }

        if (!HasValidChecksum(value))
        {
            throw new InvalidTaxNumberException($"'{value}' is not a valid tax number.");
        }

        Value = value;
    }

    public string Value { get; }

    public override string ToString() => Value;

    protected override IEnumerable<object?> GetEqualityComponents() => [Value];

    /// <summary>
    /// The official VKN algorithm: each of the first nine digits is shifted by its
    /// distance from the end, weighted by a power of two and reduced modulo 9. The
    /// tenth digit is whatever brings the total up to a multiple of ten.
    /// </summary>
    private static bool HasValidChecksum(string value)
    {
        int sum = 0;

        for (int i = 0; i < Digits - 1; i++)
        {
            int distanceFromEnd = Digits - 1 - i;
            int shifted = (value[i] - '0' + distanceFromEnd) % 10;

            // 9 * anything is a multiple of 9, so the modulo would silently drop the digit.
            sum += shifted == 9 ? shifted : (shifted << distanceFromEnd) % 9;
        }

        return (10 - (sum % 10)) % 10 == value[^1] - '0';
    }
}
