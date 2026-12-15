namespace DuckShop;

/// <summary>
/// Räknar ut kuponrabatten i kronor. Gäller inte (0 kr) om köpet är under minimum eller kupongen gått ut.
/// Rabatten avrundas till hela kronor, halvor uppåt.
/// </summary>
public sealed class DiscountCalculator
{
    /// <summary>Gäller kupongen idag, för det här köpet?</summary>
    public bool Applies(Coupon coupon, decimal subtotal, DateOnly today) =>
        today <= coupon.ExpiresOn && subtotal >= coupon.MinimumOrder;

    public decimal Calculate(Coupon coupon, decimal subtotal, DateOnly today)
    {
        if (!Applies(coupon, subtotal, today))
        {
            return 0m;
        }

        return Math.Round(subtotal * coupon.Percent / 100m, 0, MidpointRounding.AwayFromZero);
    }
}
