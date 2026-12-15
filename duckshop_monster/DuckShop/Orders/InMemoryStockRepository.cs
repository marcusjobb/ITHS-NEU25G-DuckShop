namespace DuckShop.Orders;

/// <summary>Lagersaldot i minnet.</summary>
public sealed class InMemoryStockRepository(IDictionary<Product, int> initial) : IStockRepository
{
    private readonly Dictionary<Product, int> stock = new(initial);

    public int Available(Product product) => stock.GetValueOrDefault(product);

    public void Remove(Product product, int quantity)
    {
        if (Available(product) < quantity)
        {
            throw new InvalidOperationException($"Det finns bara {Available(product)} kvar av {product.Name}.");
        }

        stock[product] = Available(product) - quantity;
    }
}
