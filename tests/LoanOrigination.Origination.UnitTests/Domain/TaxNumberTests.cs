using LoanOrigination.Origination.Domain;
using Shouldly;

namespace LoanOrigination.Origination.UnitTests.Domain;

/// <summary>
/// The checksum is the only piece of this module that cannot be reviewed by reading
/// it, so the known-good numbers below are the actual specification: each one was
/// produced by the published VKN algorithm, and a rewrite of the arithmetic that
/// still passes them is a rewrite that preserved the rule.
/// </summary>
public sealed class TaxNumberTests
{
    [Theory]
    [InlineData("1234567890")]
    [InlineData("9876543217")]
    [InlineData("5555555553")]
    [InlineData("4040404040")]
    public void A_number_with_a_matching_check_digit_is_accepted(string value)
    {
        new TaxNumber(value).Value.ShouldBe(value);
    }

    [Theory]
    [InlineData("1234567891")]
    [InlineData("9876543210")]
    [InlineData("5555555555")]
    [InlineData("4040404041")]
    public void A_number_whose_check_digit_does_not_match_is_rejected(string value)
    {
        Should.Throw<InvalidTaxNumberException>(() => new TaxNumber(value));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("123456789")]
    [InlineData("12345678901")]
    [InlineData("123456789O")]
    [InlineData("123456789 ")]
    [InlineData("١٢٣٤٥٦٧٨٩٠")]
    public void A_value_that_is_not_ten_ascii_digits_is_rejected(string value)
    {
        Should.Throw<InvalidTaxNumberException>(() => new TaxNumber(value));
    }

    [Fact]
    public void A_null_value_is_rejected()
    {
        Should.Throw<InvalidTaxNumberException>(() => new TaxNumber(null!));
    }

    [Fact]
    public void Two_numbers_with_the_same_digits_are_the_same_tax_number()
    {
        var left = new TaxNumber("1234567890");
        var right = new TaxNumber("1234567890");

        (left == right).ShouldBeTrue();
        left.GetHashCode().ShouldBe(right.GetHashCode());
    }

}
