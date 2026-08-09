using LoanOrigination.Origination.Domain;
using Microsoft.Extensions.Time.Testing;
using Shouldly;

namespace LoanOrigination.Origination.UnitTests.Domain;

/// <summary>
/// Everything the factory refuses to build. An instance of this aggregate existing at
/// all is the guarantee the rest of the system relies on, so the interesting half of
/// these tests is the half where no instance comes back.
/// </summary>
public sealed class BorrowerCompanyTests
{
    private const int CurrentYear = 2026;

    private static readonly FakeTimeProvider Clock =
        new(new DateTimeOffset(CurrentYear, 6, 1, 0, 0, 0, TimeSpan.Zero));

    private static readonly Guid Tenant = Guid.CreateVersion7();

    [Fact]
    public void A_valid_company_keeps_everything_it_was_given()
    {
        var taxNumber = new TaxNumber("1234567890");
        var naceCode = new NaceCode("6201");

        BorrowerCompany company = Create(
            taxNumber: taxNumber,
            naceCode: naceCode,
            legalName: "Yildiz Makina Sanayi A.S.",
            foundedYear: 2015,
            authorizedPersonName: "Ayse Yildiz");

        company.Id.ShouldNotBe(Guid.Empty);
        company.TenantId.ShouldBe(Tenant);
        company.TaxNumber.ShouldBe(taxNumber);
        company.NaceCode.ShouldBe(naceCode);
        company.LegalName.ShouldBe("Yildiz Makina Sanayi A.S.");
        company.FoundedYear.ShouldBe(2015);
        company.AuthorizedPersonName.ShouldBe("Ayse Yildiz");
    }

    [Fact]
    public void Two_companies_created_from_the_same_details_are_still_two_companies()
    {
        BorrowerCompany first = Create();
        BorrowerCompany second = Create();

        (first == second).ShouldBeFalse();
    }

    [Fact]
    public void A_company_without_a_tenant_is_rejected()
    {
        Should.Throw<InvalidBorrowerCompanyException>(() => Create(tenantId: Guid.Empty));
    }

    /// <remarks>
    /// Calls the factory directly: the helper below substitutes a default for
    /// anything left null, which is exactly what must not happen here.
    /// </remarks>
    [Fact]
    public void A_missing_tax_number_nace_code_or_clock_is_a_defect_in_the_caller()
    {
        Should.Throw<ArgumentNullException>(() => BorrowerCompany.Create(
            Tenant, null!, "Yildiz Makina", new NaceCode("6201"), 2015, "Ayse Yildiz", Clock));

        Should.Throw<ArgumentNullException>(() => BorrowerCompany.Create(
            Tenant, new TaxNumber("1234567890"), "Yildiz Makina", null!, 2015, "Ayse Yildiz", Clock));

        Should.Throw<ArgumentNullException>(() => BorrowerCompany.Create(
            Tenant, new TaxNumber("1234567890"), "Yildiz Makina", new NaceCode("6201"), 2015, "Ayse Yildiz", null!));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void A_company_without_a_legal_name_is_rejected(string? legalName)
    {
        Should.Throw<InvalidBorrowerCompanyException>(() => Create(legalName: legalName!));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void A_company_without_an_authorized_person_is_rejected(string? personName)
    {
        Should.Throw<InvalidBorrowerCompanyException>(() => Create(authorizedPersonName: personName!));
    }

    [Fact]
    public void Surrounding_whitespace_is_stripped_from_both_names()
    {
        BorrowerCompany company = Create(
            legalName: "  Yildiz Makina  ",
            authorizedPersonName: "\tAyse Yildiz\n");

        company.LegalName.ShouldBe("Yildiz Makina");
        company.AuthorizedPersonName.ShouldBe("Ayse Yildiz");
    }

    [Fact]
    public void A_name_is_measured_after_it_has_been_trimmed()
    {
        string atTheLimit = new('a', BorrowerCompany.LegalNameMaxLength);

        Create(legalName: $"  {atTheLimit}  ").LegalName.ShouldBe(atTheLimit);
        Should.Throw<InvalidBorrowerCompanyException>(() => Create(legalName: atTheLimit + "a"));
    }

    [Fact]
    public void An_authorized_person_name_over_the_limit_is_rejected()
    {
        string atTheLimit = new('a', BorrowerCompany.AuthorizedPersonNameMaxLength);

        Create(authorizedPersonName: atTheLimit).AuthorizedPersonName.ShouldBe(atTheLimit);
        Should.Throw<InvalidBorrowerCompanyException>(
            () => Create(authorizedPersonName: atTheLimit + "a"));
    }

    [Theory]
    [InlineData(1800)]
    [InlineData(1923)]
    [InlineData(CurrentYear)]
    public void A_founding_year_within_living_memory_is_accepted(int foundedYear)
    {
        Create(foundedYear: foundedYear).FoundedYear.ShouldBe(foundedYear);
    }

    [Theory]
    [InlineData(1799)]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(CurrentYear + 1)]
    public void A_founding_year_outside_it_is_rejected(int foundedYear)
    {
        Should.Throw<InvalidBorrowerCompanyException>(() => Create(foundedYear: foundedYear));
    }

    private static BorrowerCompany Create(
        Guid? tenantId = null,
        TaxNumber? taxNumber = null,
        string legalName = "Yildiz Makina Sanayi A.S.",
        NaceCode? naceCode = null,
        int foundedYear = 2015,
        string authorizedPersonName = "Ayse Yildiz") =>
        BorrowerCompany.Create(
            tenantId ?? Tenant,
            taxNumber ?? new TaxNumber("1234567890"),
            legalName,
            naceCode ?? new NaceCode("6201"),
            foundedYear,
            authorizedPersonName,
            Clock);
}
