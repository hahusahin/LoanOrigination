using LoanOrigination.Shared.Domain;
using Shouldly;

namespace LoanOrigination.Shared.UnitTests.Domain;

public sealed class MoneyTests
{
    [Fact]
    public void The_same_amount_in_the_same_currency_is_equal()
    {
        var left = new Money(1000m, Currency.TRY);
        var right = new Money(1000m, Currency.TRY);

        (left == right).ShouldBeTrue();
        left.GetHashCode().ShouldBe(right.GetHashCode());
    }

    [Fact]
    public void The_same_amount_in_a_different_currency_is_not_equal()
    {
        var lira = new Money(1000m, Currency.TRY);
        var dollars = new Money(1000m, Currency.USD);

        (lira != dollars).ShouldBeTrue();
    }

    [Fact]
    public void Trailing_zeroes_do_not_change_the_value()
    {
        var written = new Money(100.10m, Currency.TRY);
        var stored = new Money(100.1000m, Currency.TRY);

        written.ShouldBe(stored);
    }

    [Fact]
    public void Amounts_in_the_same_currency_can_be_added_and_subtracted()
    {
        var principal = new Money(1000m, Currency.TRY);
        var fee = new Money(250.50m, Currency.TRY);

        (principal + fee).ShouldBe(new Money(1250.50m, Currency.TRY));
        (principal - fee).ShouldBe(new Money(749.50m, Currency.TRY));
    }

    [Fact]
    public void Subtracting_more_than_the_amount_produces_a_negative_result()
    {
        var balance = new Money(100m, Currency.TRY);
        var payment = new Money(150m, Currency.TRY);

        (balance - payment).Amount.ShouldBe(-50m);
    }

    [Fact]
    public void Multiplying_scales_the_amount()
    {
        var monthlyInstalment = new Money(1500m, Currency.TRY);

        (monthlyInstalment * 12m).ShouldBe(new Money(18000m, Currency.TRY));
    }

    [Fact]
    public void Amounts_in_the_same_currency_can_be_compared()
    {
        var requested = new Money(500_000m, Currency.TRY);
        var productLimit = new Money(250_000m, Currency.TRY);

        (requested > productLimit).ShouldBeTrue();
        (productLimit <= requested).ShouldBeTrue();
    }

    [Fact]
    public void Mixing_currencies_is_refused()
    {
        var lira = new Money(1000m, Currency.TRY);
        var dollars = new Money(1000m, Currency.USD);

        Should.Throw<MismatchedCurrencyException>(() => lira + dollars);
        Should.Throw<MismatchedCurrencyException>(() => lira > dollars);
    }

    [Fact]
    public void An_undefined_currency_is_rejected()
    {
        Should.Throw<ArgumentOutOfRangeException>(() => new Money(1000m, (Currency)99));
    }
}
