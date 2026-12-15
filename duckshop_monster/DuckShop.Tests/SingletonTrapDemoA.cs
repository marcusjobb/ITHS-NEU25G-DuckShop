using DuckShop.Settings;

namespace DuckShop.Tests;

/// <summary>
/// DEMO av fällan, avstängd med <c>Skip</c> så att sviten är grön. Ta bort Skip här och i SingletonTrapDemoB.cs
/// och kör <c>dotnet test</c> flera gånger: B blir ibland röd, ibland grön, utan att någon rört koden.
/// Testklasser körs parallellt, och båda delar <c>GlobalSettings.Instance</c>.
/// </summary>
public class SingletonTrapDemoA
{
    [Fact(Skip = "Demo: flaky. Ta bort Skip för att se singleton-fällan live.")]
    public void LowerTheFreeShippingLimit_ThenCheck()
    {
        GlobalSettings.Instance.FreeShippingFrom = 100m;
        Thread.Sleep(50);   // i verkligheten: något annat som tar tid

        Assert.True(new SingletonFreeShippingRule().IsFree(300m));

        GlobalSettings.Instance.FreeShippingFrom = 500m;   // städar, men för sent för B
    }
}
