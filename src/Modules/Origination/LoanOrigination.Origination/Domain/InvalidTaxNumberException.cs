using LoanOrigination.Shared.Domain;

namespace LoanOrigination.Origination.Domain;

/// <summary>
/// A DomainException rather than an ArgumentException: the value arrives from a user
/// filling in a form, so a bad one is a rejected input the caller can fix, not a defect
/// in the calling code. That difference becomes a 422 instead of a 500 in 1.6.
/// </summary>
internal sealed class InvalidTaxNumberException : DomainException
{
    public InvalidTaxNumberException(string message) : base(message)
    {
    }
}
