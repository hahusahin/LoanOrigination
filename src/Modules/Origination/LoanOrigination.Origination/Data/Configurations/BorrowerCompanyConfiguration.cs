using LoanOrigination.Origination.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LoanOrigination.Origination.Data.Configurations;

/// <summary>
/// Everything EF Core cannot guess about BorrowerCompany, and nothing it can. The
/// mapping lives here rather than in attributes on the aggregate: the domain must not
/// have to know it is ever stored.
/// </summary>
internal sealed class BorrowerCompanyConfiguration : IEntityTypeConfiguration<BorrowerCompany>
{
    /// <summary>Long enough for any identity claim a user will be logged under.</summary>
    private const int AuditActorMaxLength = 100;

    public void Configure(EntityTypeBuilder<BorrowerCompany> builder)
    {
        builder.HasKey(company => company.Id);

        // Single-valued value objects become a single column through a conversion.
        // Multi-valued ones (Money, in 1.12) need OwnsOne and get a column each.
        builder.Property(company => company.TaxNumber)
            .HasConversion(taxNumber => taxNumber.Value, value => new TaxNumber(value))
            .HasMaxLength(TaxNumber.Digits)
            .IsRequired();

        builder.Property(company => company.NaceCode)
            .HasConversion(naceCode => naceCode.Value, value => new NaceCode(value))
            .HasMaxLength(NaceCode.ActivityDigits)
            .IsRequired();

        builder.Property(company => company.LegalName)
            .HasMaxLength(BorrowerCompany.LegalNameMaxLength)
            .IsRequired();

        builder.Property(company => company.AuthorizedPersonName)
            .HasMaxLength(BorrowerCompany.AuthorizedPersonNameMaxLength)
            .IsRequired();

        builder.Property(company => company.CreatedBy).HasMaxLength(AuditActorMaxLength);
        builder.Property(company => company.LastModifiedBy).HasMaxLength(AuditActorMaxLength);

        // The rule of "one tenant registers a company once" is enforced by a unique index
        // on the combination of TenantId and TaxNumber.
        builder.HasIndex(company => new { company.TenantId, company.TaxNumber })
            .IsUnique();
    }
}
