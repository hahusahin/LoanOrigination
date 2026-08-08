using Shouldly;

namespace LoanOrigination.Shared.UnitTests.Domain;

public sealed class ValueObjectTests
{
    [Fact]
    public void Value_objects_with_the_same_components_are_equal()
    {
        var left = new TaxNumber("1234567890");
        var right = new TaxNumber("1234567890");

        (left == right).ShouldBeTrue();
        left.GetHashCode().ShouldBe(right.GetHashCode());
    }

    [Fact]
    public void Value_objects_with_a_different_component_are_not_equal()
    {
        var left = new TaxNumber("1234567890");
        var right = new TaxNumber("9876543210");

        (left != right).ShouldBeTrue();
    }

    [Fact]
    public void Value_objects_of_different_types_holding_the_same_value_are_not_equal()
    {
        var taxNumber = new TaxNumber("1234567890");
        var registrationNumber = new RegistrationNumber("1234567890");

        taxNumber.Equals(registrationNumber).ShouldBeFalse();
    }
}
