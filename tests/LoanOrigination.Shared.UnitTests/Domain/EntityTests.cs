using Shouldly;

namespace LoanOrigination.Shared.UnitTests.Domain;

public sealed class EntityTests
{
    private static readonly Guid Id = Guid.CreateVersion7();
    private static readonly Guid OtherId = Guid.CreateVersion7();

    [Fact]
    public void Entities_of_the_same_type_with_the_same_id_are_equal()
    {
        var left = new Borrower(Id, "Acme Makina");
        var right = new Borrower(Id, "Acme Makina");

        (left == right).ShouldBeTrue();
        left.GetHashCode().ShouldBe(right.GetHashCode());
    }

    [Fact]
    public void Entities_with_different_ids_are_not_equal()
    {
        var left = new Borrower(Id, "Acme Makina");
        var right = new Borrower(OtherId, "Acme Makina");

        (left != right).ShouldBeTrue();
    }

    [Fact]
    public void An_entity_that_changed_its_state_is_still_the_same_entity()
    {
        var before = new Borrower(Id, "Acme Makina");
        var after = new Borrower(Id, "Acme Makina Sanayi");

        before.ShouldBe(after);
    }

    [Fact]
    public void Entities_of_different_types_sharing_an_id_are_not_equal()
    {
        var borrower = new Borrower(Id, "Acme Makina");
        var product = new LoanProduct(Id);

        borrower.Equals(product).ShouldBeFalse();
    }
}
