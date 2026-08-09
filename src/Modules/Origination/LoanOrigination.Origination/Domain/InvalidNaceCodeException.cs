using LoanOrigination.Shared.Domain;

namespace LoanOrigination.Origination.Domain;

/// <summary>
/// A rejected input rather than a defect, for the same reason a bad tax number is:
/// the value comes from whoever filled in the form.
/// </summary>
internal sealed class InvalidNaceCodeException : DomainException
{
    public InvalidNaceCodeException(string message) : base(message)
    {
    }
}
