namespace DuckShop.Orders;

/// <summary>Ordrar i minnet. Bra som fake i tester och som första version av webbshopen.</summary>
public sealed class InMemoryOrderRepository : IOrderRepository
{
    private readonly List<Order> orders = [];

    public void Add(Order order) => orders.Add(order);

    public IReadOnlyList<Order> All() => orders.ToList();

    public Order? Find(Guid id) => orders.FirstOrDefault(order => order.Id == id);
}
