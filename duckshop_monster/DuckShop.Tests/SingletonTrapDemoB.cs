using DuckShop.Settings;

namespace DuckShop.Tests;

/// <summary>Se SingletonTrapDemoA. Det här testet är inte fel. Det är bara oturligt att köras samtidigt som A.</summary>
public class SingletonTrapDemoB
{
    [Fact(Skip = "Demo: flaky. Ta bort Skip för att se singleton-fällan live.")]
    public void OrderOf300Kronor_DoesNotGetFreeShipping()
    {
        Assert.False(new SingletonFreeShippingRule().IsFree(300m));
    }
}
