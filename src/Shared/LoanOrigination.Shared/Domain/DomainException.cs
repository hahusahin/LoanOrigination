namespace LoanOrigination.Shared.Domain;

/// <summary>
/// A business rule was broken, not a bug. In 1.6 these turn into an RFC 9457
/// ProblemDetails the client can act on, while everything else stays a bare 500.
/// </summary>
public abstract class DomainException : Exception
{
    protected DomainException(string message) : base(message)
    {
    }
}
