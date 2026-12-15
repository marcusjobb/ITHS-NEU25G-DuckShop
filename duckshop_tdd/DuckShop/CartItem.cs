namespace DuckShop;

/// <summary>En rad i kundvagnen: en produkt och hur många av den.</summary>
public sealed record CartItem(Product Product, int Quantity)
{
    public decimal LineTotal => Product.Price * Quantity;

    public int LineWeightGrams => Product.WeightGrams * Quantity;
}
