using DuckShop.Checkout;
using DuckShop.Orders;

namespace DuckShop.Tests;

/// <summary>En handskriven spy: gör sitt jobb (inget) och skriver upp allt som hände så att testet kan titta efteråt.</summary>
internal sealed class SpyConfirmationSender : IConfirmationSender
{
    public List<Order> Sent { get; } = [];

    public void Send(Order order) => Sent.Add(order);
}
