using LoanOrigination.Origination.Domain;
using Shouldly;

namespace LoanOrigination.Origination.UnitTests.Domain;

/// <summary>
/// Only the shape of the code is a domain rule; whether 6201 is a sector this lender
/// will lend to is risk policy, and whether 6201 exists at all is a lookup table.
/// Neither belongs here.
/// </summary>
public sealed class NaceCodeTests
{
    [Theory]
    [InlineData("6201")]
    [InlineData("620100")]
    [InlineData("0111")]
    public void A_four_or_six_digit_code_is_accepted(string value)
    {
        new NaceCode(value).Value.ShouldBe(value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("620")]
    [InlineData("62010")]
    [InlineData("6201000")]
    [InlineData("62O1")]
    [InlineData("62.01")]
    public void A_code_of_any_other_shape_is_rejected(string value)
    {
        Should.Throw<InvalidNaceCodeException>(() => new NaceCode(value));
    }

    [Fact]
    public void A_null_code_is_rejected()
    {
        Should.Throw<InvalidNaceCodeException>(() => new NaceCode(null!));
    }

    [Fact]
    public void The_class_and_its_national_breakdown_are_different_codes()
    {
        (new NaceCode("6201") == new NaceCode("620100")).ShouldBeFalse();
    }
}
