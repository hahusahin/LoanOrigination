namespace LoanOrigination.Shared.Domain;

/// <summary>
/// Carries the four "who wrote this row, and when" fields. Entity already had them;
/// what this interface adds is a way to ask for them without knowing the id type, which
/// is exactly what a SaveChanges interceptor needs.
/// </summary>
public interface IAuditable
{
    DateTimeOffset CreatedOn { get; set; }

    string? CreatedBy { get; set; }

    DateTimeOffset? LastModifiedOn { get; set; }

    string? LastModifiedBy { get; set; }
}
