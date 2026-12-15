namespace DuckShop.Orders;

/// <summary>Lagersaldot. Det är begagnat, så det finns sällan fler än ett par av varje anka.</summary>
public interface IStockRepository
{
    int Available(Product product);

    /// <summary>Tar bort <paramref name="quantity"/> ur lagret. Kastar om det inte räcker.</summary>
    void Remove(Product product, int quantity);
}
