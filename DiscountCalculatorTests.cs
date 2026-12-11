using ShoppingApp;
using Xunit;

namespace Module8_UnitTesting;

public class DiscountCalculatorTests
{
    private readonly DiscountCalculator _calculator = new();

    [Fact]
    public void StandardDiscount_TenPercentOfThousand_ReturnsNineHundred()
    {
        decimal result = _calculator.CalculateFinalPrice(1000m, 10m);
        Assert.Equal(900m, result);
    }

    [Fact]
    public void ZeroDiscount_ReturnsOriginalPrice()
    {
        decimal result = _calculator.CalculateFinalPrice(750m, 0m);
        Assert.Equal(750m, result);
    }

    [Fact]
    public void InvalidDiscount_GreaterThanOneHundred_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            _calculator.CalculateFinalPrice(1000m, 120m));
    }

    [Fact]
    public void NegativeOriginalPrice_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            _calculator.CalculateFinalPrice(-10m, 10m));
    }
}
