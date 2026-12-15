namespace DuckShop;

/// <summary>
/// Kundvagnen. Ren logik utan webb, databas eller konsol, så att den går att testa direkt.
/// Blazor-sidan visar bara det här objektet, den räknar ingenting själv.
/// </summary>
public sealed class Cart
{
    /// <summary>Det är begagnat: vi har aldrig fler än fem av samma anka.</summary>
    public const int MaxPerProduct = 5;

    private readonly List<CartItem> items = [];

    public IReadOnlyList<CartItem> Items => items;

    public bool IsEmpty => items.Count == 0;

    public decimal Subtotal => items.Sum(item => item.LineTotal);

    public int TotalWeightGrams => items.Sum(item => item.LineWeightGrams);

    public void Add(Product product, int quantity = 1)
    {
        if (quantity < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), quantity, "Antal måste vara minst 1.");
        }

        int index = items.FindIndex(item => item.Product == product);
        int newQuantity = (index >= 0 ? items[index].Quantity : 0) + quantity;

        if (newQuantity > MaxPerProduct)
        {
            throw new InvalidOperationException($"Högst {MaxPerProduct} av samma anka.");
        }

        if (index >= 0)
        {
            items[index] = items[index] with { Quantity = newQuantity };
        }
        else
        {
            items.Add(new CartItem(product, newQuantity));
        }
    }

    /// <summary>Tar bort hela raden. Returnerar false om produkten inte låg i vagnen.</summary>
    public bool Remove(Product product) => items.RemoveAll(item => item.Product == product) > 0;
}
