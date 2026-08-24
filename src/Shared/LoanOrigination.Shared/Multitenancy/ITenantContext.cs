namespace LoanOrigination.Shared.Multitenancy;

/// <summary>
/// Which lender the request being handled belongs to. Handlers read the tenant from here
/// rather than taking it as a command property, because a value the caller can type into
/// a request body is a value one tenant can use to write into another's data.
/// </summary>
public interface ITenantContext
{
    Guid TenantId { get; }
}
