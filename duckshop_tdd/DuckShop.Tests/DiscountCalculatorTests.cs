namespace DuckShop.Tests;

public class DiscountCalculatorTests
{
    private static readonly Coupon Christmas10 = new("JULANKA10", Percent: 10, MinimumOrder: 200m, ExpiresOn: new DateOnly(2026, 12, 31));
    private static readonly DateOnly Today = new(2026, 12, 17);

    private readonly DiscountCalculator discounts = new();

    [Fact]
    public void Calculate_OrderOverMinimum_GivesThePercent()
    {
        decimal discount = discounts.Calculate(Christmas10, subtotal: 400m, Today);

        Assert.Equal(40m, discount);
    }

    [Theory]
    [InlineData(199.99, 0)]   // precis under minimum
    [InlineData(200, 20)]     // precis på: kupongen gäller
    public void Calculate_AroundTheMinimum_AppliesOnlyFromTheMinimum(double subtotal, int expected)
    {
        decimal discount = discounts.Calculate(Christmas10, (decimal)subtotal, Today);

        Assert.Equal((decimal)expected, discount);
    }

    [Theory]
    [InlineData(2026, 12, 31, true)]    // sista dagen gäller fortfarande
    [InlineData(2027, 1, 1, false)]     // dagen efter: utgången
    public void Calculate_AroundExpiry_IsValidThroughTheLastDay(int year, int month, int day, bool valid)
    {
        decimal discount = discounts.Calculate(Christmas10, subtotal: 400m, new DateOnly(year, month, day));

        Assert.Equal(valid ? 40m : 0m, discount);
    }

    [Fact]
    public void Calculate_HalfKrona_RoundsUp()
    {
        decimal discount = discounts.Calculate(Christmas10, subtotal: 205m, Today);   // 20,5 kr

        Assert.Equal(21m, discount);
    }
}
