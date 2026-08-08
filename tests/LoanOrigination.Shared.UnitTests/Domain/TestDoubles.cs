using LoanOrigination.Shared.Domain;

namespace LoanOrigination.Shared.UnitTests.Domain;

// Stand-ins for the types that arrive in 1.3 and 1.10, so the base classes can be
// tested before any real domain type depends on them.

internal sealed class Borrower : Entity<Guid>
{
    public Borrower(Guid id, string tradeName) : base(id) => TradeName = tradeName;

    public string TradeName { get; set; }
}

internal sealed class LoanProduct : Entity<Guid>
{
    public LoanProduct(Guid id) : base(id)
    {
    }
}

internal sealed class Application : AggregateRoot<Guid>
{
    public Application(Guid id) : base(id)
    {
    }

    public void Submit() => Raise(new ApplicationSubmitted(Id));

    public void Approve() => Raise(new ApplicationApproved(Id));
}

internal sealed record ApplicationSubmitted(Guid ApplicationId) : IDomainEvent
{
    public Guid EventId { get; } = Guid.CreateVersion7();

    public DateTimeOffset OccurredOn { get; } = DateTimeOffset.UtcNow;
}

internal sealed record ApplicationApproved(Guid ApplicationId) : IDomainEvent
{
    public Guid EventId { get; } = Guid.CreateVersion7();

    public DateTimeOffset OccurredOn { get; } = DateTimeOffset.UtcNow;
}

// Two value objects made of the same single string, so "same components, different
// type" can be told apart from "same value object".

internal sealed class TaxNumber : ValueObject
{
    public TaxNumber(string value) => Value = value;

    public string Value { get; }

    protected override IEnumerable<object?> GetEqualityComponents() => [Value];
}

internal sealed class RegistrationNumber : ValueObject
{
    public RegistrationNumber(string value) => Value = value;

    public string Value { get; }

    protected override IEnumerable<object?> GetEqualityComponents() => [Value];
}
