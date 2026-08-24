using LoanOrigination.Origination.Data;
using LoanOrigination.Origination.Domain;
using LoanOrigination.Shared.Application;
using LoanOrigination.Shared.Multitenancy;

namespace LoanOrigination.Origination.Features.BorrowerCompanies;

/// <summary>
/// Registers a company a lender may later lend to. One slice, one file: the command, and
/// from 1.5 and 1.6 its validator and its endpoint, all change together and none of them
/// is read without the others.
/// </summary>
/// <remarks>
/// A record, unlike the aggregate: a command is data in transit, it has no invariant to
/// protect, and value equality is what makes it comparable in a test.
/// </remarks>
internal sealed record CreateBorrowerCompany(
    string TaxNumber,
    string LegalName,
    string NaceCode,
    int FoundedYear,
    string AuthorizedPersonName) : ICommand<Guid>;

internal sealed class CreateBorrowerCompanyHandler(
    OriginationDbContext dbContext,
    ITenantContext tenantContext,
    TimeProvider timeProvider) : ICommandHandler<CreateBorrowerCompany, Guid>
{
    public async Task<Guid> Handle(CreateBorrowerCompany command, CancellationToken cancellationToken)
    {
        // The tenant is read here rather than taken off the command: a caller who can name
        // the tenant can write into another lender's data.
        BorrowerCompany company = BorrowerCompany.Create(
            tenantContext.TenantId,
            new TaxNumber(command.TaxNumber),
            command.LegalName,
            new NaceCode(command.NaceCode),
            command.FoundedYear,
            command.AuthorizedPersonName,
            timeProvider);

        dbContext.BorrowerCompanies.Add(company);

        await dbContext.SaveChangesAsync(cancellationToken);

        return company.Id;
    }
}
