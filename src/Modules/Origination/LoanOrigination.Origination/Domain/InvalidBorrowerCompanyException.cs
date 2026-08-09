using LoanOrigination.Shared.Domain;

namespace LoanOrigination.Origination.Domain;

/// <summary>
/// One exception for every rule the aggregate enforces about itself, carrying the
/// broken rule in its message. Separate types per rule would only pay off if a caller
/// ever caught them apart, and none does: they all end up as the same 422.
/// </summary>
internal sealed class InvalidBorrowerCompanyException : DomainException
{
    public InvalidBorrowerCompanyException(string message) : base(message)
    {
    }
}
