namespace DuckShop.Settings;

/// <summary>Samma regel som <see cref="FreeShippingRule"/>, men hämtar sina inställningar ur en Singleton. Jämför de två i testerna.</summary>
public sealed class SingletonFreeShippingRule
{
    public bool IsFree(decimal subtotal) => subtotal >= GlobalSettings.Instance.FreeShippingFrom;
}
