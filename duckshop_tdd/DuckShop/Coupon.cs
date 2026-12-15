namespace DuckShop;

/// <summary>En rabattkupong: procent av varorna, med minsta köp och sista giltighetsdag (den dagen gäller den fortfarande).</summary>
public sealed record Coupon(string Code, int Percent, decimal MinimumOrder, DateOnly ExpiresOn);
