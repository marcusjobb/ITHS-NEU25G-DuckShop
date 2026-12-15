namespace DuckShop;

/// <summary>
/// En rabattkupong: procent av varorna, minsta köp och sista giltighetsdag (den dagen gäller den fortfarande).
/// <paramref name="FreeShipping"/> är en kupong som tar bort portot i stället för att ge procent.
/// </summary>
public sealed record Coupon(string Code, int Percent, decimal MinimumOrder, DateOnly ExpiresOn, bool FreeShipping = false);
