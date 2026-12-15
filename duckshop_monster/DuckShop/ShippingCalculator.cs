namespace DuckShop;

/// <summary>
/// Portot. Fri frakt från 500 kronor, annars efter vikt: upp till 500 g kostar 39 kr, upp till 2 000 g 69 kr, över det 129 kr.
/// Lektion 9: byggd med TDD, testerna i den ordning de skrevs.
/// </summary>
public sealed class ShippingCalculator
{
    private const decimal FreeShippingFrom = 500m;

    public decimal Calculate(int weightGrams, decimal subtotal)
    {
        if (weightGrams < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(weightGrams), weightGrams, "Vikten måste vara minst 1 gram.");
        }

        if (subtotal >= FreeShippingFrom)
        {
            return 0m;
        }

        return weightGrams switch
        {
            <= 500 => 39m,
            <= 2000 => 69m,
            _ => 129m
        };
    }
}
