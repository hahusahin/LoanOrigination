using LoanOrigination.Shared.Domain;

namespace LoanOrigination.Origination.Domain;

/// <summary>
/// The company applying for credit - the tenant's customer, never a tenant itself.
/// Deliberately the dullest aggregate in the module: it has no lifecycle and almost no
/// rules, which is why the whole pipeline from EF Core up to HTTP gets built on it
/// before LoanApplication arrives.
/// </summary>
internal sealed class BorrowerCompany : AggregateRoot<Guid>
{
    internal const int LegalNameMaxLength = 200;
    internal const int AuthorizedPersonNameMaxLength = 150;
    private const int EarliestFoundingYear = 1800;

    private BorrowerCompany(
        Guid id,
        Guid tenantId,
        TaxNumber taxNumber,
        string legalName,
        NaceCode naceCode,
        int foundedYear,
        string authorizedPersonName) : base(id)
    {
        TenantId = tenantId;
        TaxNumber = taxNumber;
        LegalName = legalName;
        NaceCode = naceCode;
        FoundedYear = foundedYear;
        AuthorizedPersonName = authorizedPersonName;
    }

    /// <summary>
    /// Which lender's customer this is. Every aggregate in the system carries it, and
    /// no query is allowed to run without it.
    /// </summary>
    public Guid TenantId { get; private set; }

    public TaxNumber TaxNumber { get; private set; }

    public string LegalName { get; private set; }

    public NaceCode NaceCode { get; private set; }

    public int FoundedYear { get; private set; }

    public string AuthorizedPersonName { get; private set; }

    /// <summary>
    /// The clock is a parameter rather than a call to DateTimeOffset.UtcNow: a test for
    /// "a future founding year is rejected" must not change its meaning next January.
    /// </summary>
    public static BorrowerCompany Create(
        Guid tenantId,
        TaxNumber taxNumber,
        string legalName,
        NaceCode naceCode,
        int foundedYear,
        string authorizedPersonName,
        TimeProvider timeProvider)
    {
        if (tenantId == Guid.Empty)
        {
            throw new InvalidBorrowerCompanyException("A borrower company must belong to a tenant.");
        }

        ArgumentNullException.ThrowIfNull(taxNumber);
        ArgumentNullException.ThrowIfNull(naceCode);
        ArgumentNullException.ThrowIfNull(timeProvider);

        string trimmedLegalName = Require(legalName, "legal name", LegalNameMaxLength);
        string trimmedPersonName = Require(authorizedPersonName, "authorized person name", AuthorizedPersonNameMaxLength);

        int currentYear = timeProvider.GetUtcNow().Year;

        if (foundedYear < EarliestFoundingYear || foundedYear > currentYear)
        {
            throw new InvalidBorrowerCompanyException(
                $"A founding year of {foundedYear} is outside {EarliestFoundingYear}-{currentYear}.");
        }

        return new BorrowerCompany(
            Guid.CreateVersion7(),
            tenantId,
            taxNumber,
            trimmedLegalName,
            naceCode,
            foundedYear,
            trimmedPersonName);
    }

    private static string Require(string value, string field, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidBorrowerCompanyException($"A borrower company needs a {field}.");
        }

        string trimmed = value.Trim();

        return trimmed.Length <= maxLength
            ? trimmed
            : throw new InvalidBorrowerCompanyException(
                $"A {field} cannot be longer than {maxLength} characters.");
    }
}
