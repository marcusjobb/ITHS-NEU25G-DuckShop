namespace DuckShop.Tests;

/// <summary>Testerna i den ordning de skrevs med TDD (lektion 9). Varje test var rött innan koden fanns.</summary>
public class ShippingCalculatorTests
{
    private readonly ShippingCalculator shipping = new();

    [Theory]
    [InlineData(100, 39)]
    [InlineData(500, 39)]     // gränsen: 500 g är fortfarande lättast
    [InlineData(501, 69)]
    [InlineData(2000, 69)]
    [InlineData(2001, 129)]
    public void Calculate_ByWeight_PicksTheRightBand(int weightGrams, int expected)
    {
        decimal cost = shipping.Calculate(weightGrams, subtotal: 100m);

        Assert.Equal((decimal)expected, cost);
    }

    [Theory]
    [InlineData(499.99, 39)]
    [InlineData(500, 0)]      // fri frakt från och med 500 kr
    [InlineData(1200, 0)]
    public void Calculate_FreeShippingFrom500_RegardlessOfWeight(double subtotal, int expected)
    {
        decimal cost = shipping.Calculate(weightGrams: 300, (decimal)subtotal);

        Assert.Equal((decimal)expected, cost);
    }

    [Fact]
    public void Calculate_HeavyButOver500_IsStillFree()
    {
        decimal cost = shipping.Calculate(weightGrams: 5000, subtotal: 800m);

        Assert.Equal(0m, cost);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void Calculate_NoWeight_Throws(int weightGrams)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => shipping.Calculate(weightGrams, subtotal: 100m));
    }
}
