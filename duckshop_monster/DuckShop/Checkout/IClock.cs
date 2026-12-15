namespace DuckShop.Checkout;

/// <summary>Klockan. Går den inte att byta går kuponger ut av sig själva mitt i ett test.</summary>
public interface IClock
{
    DateOnly Today { get; }

    DateTimeOffset Now { get; }
}
