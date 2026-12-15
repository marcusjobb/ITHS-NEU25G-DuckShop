using DuckShop.Orders;

namespace DuckShop.Checkout;

/// <summary>
/// Kassan: räkna, betala, spara, bekräfta. Allt som pratar med omvärlden (betalning, lagring, mejl, klocka)
/// kommer in utifrån, så att varje steg går att byta mot en test double.
/// Beräkningsklasserna är rena och snabba, så de används på riktigt även i testerna.
/// </summary>
public sealed class CheckoutService(
    IOrderRepository orders,
    IPaymentGateway payments,
    IClock clock,
    IConfirmationSender confirmations)
{
    private readonly ShippingCalculator shipping = new();
    private readonly DiscountCalculator discounts = new();

    public Order Checkout(Cart cart, Coupon? coupon = null)
    {
        if (cart.IsEmpty)
        {
            throw new InvalidOperationException("Kundvagnen är tom.");
        }

        decimal subtotal = cart.Subtotal;
        DateOnly today = clock.Today;

        decimal discount = coupon is null ? 0m : discounts.Calculate(coupon, subtotal, today);
        bool freeByCoupon = coupon is { FreeShipping: true } && discounts.Applies(coupon, subtotal, today);
        decimal shippingCost = freeByCoupon ? 0m : shipping.Calculate(cart.TotalWeightGrams, subtotal);

        decimal total = subtotal - discount + shippingCost;

        if (!payments.Charge(total))
        {
            throw new PaymentDeclinedException(total);
        }

        var lines = cart.Items
            .Select(item => new OrderLine(item.Product.Name, item.Quantity, item.Product.Price))
            .ToList();
        var order = new Order(Guid.NewGuid(), lines, subtotal, discount, shippingCost, clock.Now);

        orders.Add(order);
        confirmations.Send(order);
        return order;
    }
}
