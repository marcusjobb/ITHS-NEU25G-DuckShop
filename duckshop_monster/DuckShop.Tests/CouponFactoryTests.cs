namespace DuckShop.Tests;

public class CouponFactoryTests
{
    private readonly CouponFactory factory = new();

    [Theory]
    [InlineData("JULANKA10")]
    [InlineData("julanka10")]       // gemener går bra
    [InlineData("  JulAnka10 ")]    // och mellanslag runtom
    public void Create_KnownCode_IsCaseAndSpaceInsensitive(string code)
    {
        Coupon? coupon = factory.Create(code);

        Assert.NotNull(coupon);
        Assert.Equal("JULANKA10", coupon.Code);
        Assert.Equal(10, coupon.Percent);
        Assert.Equal(200m, coupon.MinimumOrder);
    }

    [Fact]
    public void Create_FreeShippingCode_IsMarkedAsFreeShipping()
    {
        Coupon? coupon = factory.Create("GRATISFRAKT");

        Assert.NotNull(coupon);
        Assert.True(coupon.FreeShipping);
        Assert.Equal(0, coupon.Percent);
    }

    [Fact]
    public void Create_UnknownCode_ReturnsNull()
    {
        Assert.Null(factory.Create("FUSKKOD"));
    }
}
