namespace DuckShop.Orders;

/// <summary>En rad på en lagd order. Priset är låst när ordern läggs, även om ankan blir dyrare sedan.</summary>
public sealed record OrderLine(string ProductName, int Quantity, decimal UnitPrice)
{
    public decimal LineTotal => UnitPrice * Quantity;
}
