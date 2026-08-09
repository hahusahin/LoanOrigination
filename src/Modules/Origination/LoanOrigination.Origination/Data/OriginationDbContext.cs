using LoanOrigination.Origination.Domain;
using Microsoft.EntityFrameworkCore;

namespace LoanOrigination.Origination.Data;

/// <summary>
/// The module's own unit of work. It lives in its own Postgres schema, which is what
/// keeps one module's tables from being an accident away from another's - and what
/// would let this module move to a database of its own without moving any table.
/// </summary>
internal sealed class OriginationDbContext(DbContextOptions<OriginationDbContext> options)
    : DbContext(options)
{
    internal const string Schema = "origination";

    public DbSet<BorrowerCompany> BorrowerCompanies => Set<BorrowerCompany>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);

        // Finds every IEntityTypeConfiguration in this assembly. New aggregates are
        // picked up by adding a file, never by editing this method.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(OriginationDbContext).Assembly);
    }
}
