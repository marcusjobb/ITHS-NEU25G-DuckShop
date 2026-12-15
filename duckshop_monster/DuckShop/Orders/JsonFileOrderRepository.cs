using System.Text.Json;

namespace DuckShop.Orders;

/// <summary>
/// Ordrar i en JSON-fil. Samma kontrakt som <see cref="InMemoryOrderRepository"/>, helt annan lagring.
/// Enkel med flit: läser och skriver hela filen vid varje anrop. En riktig webbshop använder en databas.
/// </summary>
public sealed class JsonFileOrderRepository(string path) : IOrderRepository
{
    public void Add(Order order)
    {
        List<Order> orders = Load();
        orders.Add(order);
        File.WriteAllText(path, JsonSerializer.Serialize(orders));
    }

    public IReadOnlyList<Order> All() => Load();

    public Order? Find(Guid id) => Load().FirstOrDefault(order => order.Id == id);

    private List<Order> Load() =>
        File.Exists(path)
            ? JsonSerializer.Deserialize<List<Order>>(File.ReadAllText(path)) ?? []
            : [];
}
