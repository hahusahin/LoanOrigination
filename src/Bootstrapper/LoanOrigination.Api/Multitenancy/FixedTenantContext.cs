using LoanOrigination.Shared.Multitenancy;

namespace LoanOrigination.Api.Multitenancy;

/// <summary>
/// Answers with one hard-coded tenant until 1.9, where the answer comes from a JWT claim.
/// It lives in the host rather than in Shared because how a tenant is discovered depends
/// on the transport - a claim over HTTP, a property on a message - while all a handler
/// ever needs is the answer.
/// </summary>
internal sealed class FixedTenantContext : ITenantContext
{
    // Deliberately not a realistic identifier: nothing written under it should survive
    // into an environment where tenants are real.
    public Guid TenantId { get; } = Guid.Parse("00000000-0000-0000-0000-000000000001");
}
