using LoanOrigination.Origination.Data;
using LoanOrigination.Origination.Domain;
using LoanOrigination.Origination.Features.BorrowerCompanies;
using LoanOrigination.Shared.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Shouldly;

namespace LoanOrigination.Origination.IntegrationTests;

/// <summary>
/// The first command to travel the whole path: dispatcher, handler, aggregate, database.
/// </summary>
public sealed class CreateBorrowerCompanyTests(OriginationModuleFixture fixture)
    : IClassFixture<OriginationModuleFixture>
{
    [Fact]
    public async Task A_dispatched_command_stores_the_company_under_the_calling_tenant()
    {
        Guid id = await Send(new CreateBorrowerCompany(
            TaxNumber: "1234567890",
            LegalName: "Acme Makina Ltd.",
            NaceCode: "2591",
            FoundedYear: 2015,
            AuthorizedPersonName: "Ayse Yilmaz"));

        await using AsyncServiceScope scope = fixture.CreateScope();

        BorrowerCompany stored = await scope.ServiceProvider
            .GetRequiredService<OriginationDbContext>()
            .BorrowerCompanies
            .SingleAsync(company => company.Id == id, TestContext.Current.CancellationToken);

        stored.TenantId.ShouldBe(OriginationModuleFixture.TenantId);
        stored.LegalName.ShouldBe("Acme Makina Ltd.");

        // The interceptor written in 1.3 had nothing writing rows to stamp until now.
        stored.CreatedOn.ShouldNotBe(default);
    }

    [Fact]
    public async Task The_same_tax_number_cannot_be_registered_twice_for_one_tenant()
    {
        CreateBorrowerCompany command = new(
            TaxNumber: "9876543217",
            LegalName: "Beta Tekstil A.S.",
            NaceCode: "1310",
            FoundedYear: 2008,
            AuthorizedPersonName: "Mehmet Demir");

        await Send(command);

        // The unique index is the only place this promise can be kept: two requests that
        // both query first and then write would both find nothing and both insert.
        DbUpdateException exception = await Should.ThrowAsync<DbUpdateException>(
            () => Send(command with { LegalName = "Beta Tekstil Ltd." }));

        // Named, so the test cannot go on passing for some other constraint's reason.
        exception.InnerException.ShouldBeOfType<PostgresException>().SqlState.ShouldBe("23505");
    }

    private async Task<Guid> Send(CreateBorrowerCompany command)
    {
        await using AsyncServiceScope scope = fixture.CreateScope();

        return await scope.ServiceProvider
            .GetRequiredService<ICommandDispatcher>()
            .Send(command, TestContext.Current.CancellationToken);
    }
}
