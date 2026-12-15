namespace DuckShop.Orders;

/// <summary>
/// Samlar ändringar och genomför dem tillsammans, eller inte alls. Ordern och lagret får aldrig bli oense.
/// Ett Unit of Work i miniatyr: EF Core:s <c>DbContext</c> med <c>SaveChanges()</c> gör samma sak åt dig.
/// </summary>
public sealed class UnitOfWork(IOrderRepository orders, IStockRepository stock)
{
    private readonly List<Order> pendingOrders = [];
    private readonly List<(Product Product, int Quantity)> pendingSales = [];

    public void RegisterOrder(Order order) => pendingOrders.Add(order);

    public void RegisterSale(Product product, int quantity) => pendingSales.Add((product, quantity));

    public void Commit()
    {
        // Kontrollera allt först. Går något fel ska ingenting ha ändrats.
        foreach (var sale in pendingSales.GroupBy(s => s.Product))
        {
            int wanted = sale.Sum(s => s.Quantity);
            if (stock.Available(sale.Key) < wanted)
            {
                throw new InvalidOperationException($"Det finns inte {wanted} av {sale.Key.Name}.");
            }
        }

        foreach (var (product, quantity) in pendingSales)
        {
            stock.Remove(product, quantity);
        }

        foreach (Order order in pendingOrders)
        {
            orders.Add(order);
        }

        Rollback();
    }

    /// <summary>Kastar bort allt som registrerats men inte genomförts.</summary>
    public void Rollback()
    {
        pendingOrders.Clear();
        pendingSales.Clear();
    }
}
