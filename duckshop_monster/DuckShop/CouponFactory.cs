namespace DuckShop;

/// <summary>
/// Skapar kuponger från en kod. Reglerna för varje kupong står på ett ställe, inte utspridda
/// som <c>new Coupon(...)</c> i kassan, adminsidan och testerna.
/// </summary>
public sealed class CouponFactory
{
    /// <summary>Kupongen för <paramref name="code"/> (versaler eller gemener), eller <c>null</c> om koden inte finns.</summary>
    public Coupon? Create(string code) => code.Trim().ToUpperInvariant() switch
    {
        "JULANKA10" => new Coupon("JULANKA10", Percent: 10, MinimumOrder: 200m, ExpiresOn: new DateOnly(2026, 12, 31)),
        "ANKA20" => new Coupon("ANKA20", Percent: 20, MinimumOrder: 500m, ExpiresOn: new DateOnly(2027, 1, 15)),
        "GRATISFRAKT" => new Coupon("GRATISFRAKT", Percent: 0, MinimumOrder: 0m, ExpiresOn: new DateOnly(2027, 1, 31), FreeShipping: true),
        _ => null
    };
}
