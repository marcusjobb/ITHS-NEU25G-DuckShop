using DuckShop.Settings;
using Microsoft.Extensions.DependencyInjection;

namespace DuckShop.Tests;

/// <summary>Så här ser inställningar ut när de kommer in utifrån. Varje test sätter upp sitt eget, ingen delar något.</summary>
public class FreeShippingRuleTests
{
    [Theory]
    [InlineData(499.99, false)]
    [InlineData(500, true)]
    public void IsFree_DefaultSettings_StartsAt500(double subtotal, bool expected)
    {
        var rule = new FreeShippingRule(new ShopSettings(FreeShippingFrom: 500m));

        Assert.Equal(expected, rule.IsFree((decimal)subtotal));
    }

    [Fact]
    public void IsFree_LowerThreshold_IsJustAnotherArgument()
    {
        var rule = new FreeShippingRule(new ShopSettings(FreeShippingFrom: 100m));

        Assert.True(rule.IsFree(300m));   // i ett annat test är gränsen 500, utan att de märker varandra
    }

    [Fact]
    public void Container_AddSingleton_GivesTheSameInstanceEveryTimeButOnlyInsideThisContainer()
    {
        var services = new ServiceCollection();
        services.AddSingleton(new ShopSettings(500m));
        services.AddSingleton<FreeShippingRule>();
        using ServiceProvider provider = services.BuildServiceProvider();

        var first = provider.GetRequiredService<FreeShippingRule>();
        var second = provider.GetRequiredService<FreeShippingRule>();

        Assert.Same(first, second);   // singleton i containern: en instans...
        // ...men nästa test bygger sin egen container, och får sin egen. Ingen global state.
    }
}
