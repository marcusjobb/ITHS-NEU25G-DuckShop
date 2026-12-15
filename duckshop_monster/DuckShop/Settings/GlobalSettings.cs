namespace DuckShop.Settings;

/// <summary>
/// Klassisk Singleton: exakt en instans, nåbar överallt via <c>GlobalSettings.Instance</c>.
/// Det här är fällan. Ingen kan byta ut den i ett test, och den som ändrar den ändrar den för alla.
/// </summary>
public sealed class GlobalSettings
{
    private GlobalSettings()
    {
    }

    public static GlobalSettings Instance { get; } = new();

    public decimal FreeShippingFrom { get; set; } = 500m;
}
