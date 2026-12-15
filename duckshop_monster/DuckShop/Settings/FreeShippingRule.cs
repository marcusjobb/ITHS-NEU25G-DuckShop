namespace DuckShop.Settings;

/// <summary>Fri frakt-regeln, med inställningarna injicerade. Varje test skapar sin egen, så ingen stör någon annan.</summary>
public sealed class FreeShippingRule(ShopSettings settings)
{
    public bool IsFree(decimal subtotal) => subtotal >= settings.FreeShippingFrom;
}
