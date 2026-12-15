namespace DuckShop.Orders;

/// <summary>En lagd och betald order.</summary>
public sealed record Order(
    Guid Id,
    IReadOnlyList<OrderLine> Lines,
    decimal Subtotal,
    decimal Discount,
    decimal Shipping,
    DateTimeOffset PlacedAt)
{
    public decimal Total => Subtotal - Discount + Shipping;
}
