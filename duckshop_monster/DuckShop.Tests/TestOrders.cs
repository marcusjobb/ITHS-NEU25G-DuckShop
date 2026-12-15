using DuckShop.Orders;

namespace DuckShop.Tests;

/// <summary>Färdiga ordrar att ha i testerna, så att varje test slipper bygga en från noll.</summary>
internal static class TestOrders
{
    public static Order Create(decimal subtotal = 138m, Guid? id = null) => new(
        id ?? Guid.NewGuid(),
        [new OrderLine("Klassisk gul anka", 1, 49m), new OrderLine("Piratanka", 1, 89m)],
        Subtotal: subtotal,
        Discount: 0m,
        Shipping: 39m,
        PlacedAt: new DateTimeOffset(2026, 12, 17, 10, 0, 0, TimeSpan.Zero));
}
