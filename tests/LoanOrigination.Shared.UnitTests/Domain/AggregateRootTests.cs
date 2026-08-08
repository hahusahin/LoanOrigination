using Shouldly;

namespace LoanOrigination.Shared.UnitTests.Domain;

public sealed class AggregateRootTests
{
    [Fact]
    public void A_new_aggregate_has_raised_nothing()
    {
        var application = new Application(Guid.CreateVersion7());

        application.DomainEvents.ShouldBeEmpty();
    }

    [Fact]
    public void Events_are_recorded_in_the_order_they_happened()
    {
        var application = new Application(Guid.CreateVersion7());

        application.Submit();
        application.Approve();

        application.DomainEvents.Select(domainEvent => domainEvent.GetType())
            .ShouldBe([typeof(ApplicationSubmitted), typeof(ApplicationApproved)]);
    }

    [Fact]
    public void Clearing_empties_the_record()
    {
        var application = new Application(Guid.CreateVersion7());
        application.Submit();

        application.ClearDomainEvents();

        application.DomainEvents.ShouldBeEmpty();
    }
}
