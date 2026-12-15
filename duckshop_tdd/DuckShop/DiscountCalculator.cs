namespace DuckShop;

/// <summary>
/// Räknar ut kuponrabatten i kronor. Gäller inte (0 kr) om köpet är under minimum eller kupongen gått ut.
/// Rabatten avrundas till hela kronor, halvor uppåt.
/// </summary>
public sealed class DiscountCalculator
{
    public decimal Calculate(Coupon coupon, decimal subtotal, DateOnly today)
    {
        if (today > coupon.ExpiresOn || subtotal < coupon.MinimumOrder)
        {
            return 0m;
        }

        return Math.Round(subtotal * coupon.Percent / 100m, 0, MidpointRounding.AwayFromZero);
    }
}
