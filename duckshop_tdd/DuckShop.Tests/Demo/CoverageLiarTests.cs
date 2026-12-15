namespace DuckShop.Tests.Demo;

/// <summary>
/// DEMO, skriv aldrig tester så här. De här testerna kör varje rad i Cart, ShippingCalculator och DiscountCalculator
/// men kontrollerar ingenting. Kör bara dem för att visa vad testtäckning inte säger:
/// <c>dotnet test --filter "FullyQualifiedName~CoverageLiar" --collect:"XPlat Code Coverage"</c>
/// </summary>
public class CoverageLiarTests
{
    [Fact]
    public void RunsEverythingAndChecksNothing()
    {
        var cart = new Cart();
        cart.Add(Ducks.Classic, 2);
        cart.Add(Ducks.Classic);
        cart.Remove(Ducks.Pirate);
        cart.Add(Ducks.Giant);
        cart.Remove(Ducks.Giant);
        _ = cart.Subtotal;
        _ = cart.TotalWeightGrams;
        _ = cart.IsEmpty;
        _ = cart.Items;
        try { cart.Add(Ducks.Classic, 0); } catch (ArgumentOutOfRangeException) { }
        try { cart.Add(Ducks.Classic, 9); } catch (InvalidOperationException) { }
        try { cart.Add(Ducks.Classic, 9); } catch (InvalidOperationException) { }

        var shipping = new ShippingCalculator();
        shipping.Calculate(100, 100m);
        shipping.Calculate(1000, 100m);
        shipping.Calculate(3000, 100m);
        shipping.Calculate(100, 900m);
        try { shipping.Calculate(0, 100m); } catch (ArgumentOutOfRangeException) { }

        var coupon = new Coupon("X", 10, 200m, new DateOnly(2026, 12, 31));
        var discounts = new DiscountCalculator();
        discounts.Calculate(coupon, 400m, new DateOnly(2026, 12, 17));
        discounts.Calculate(coupon, 100m, new DateOnly(2026, 12, 17));
        discounts.Calculate(coupon, 400m, new DateOnly(2027, 1, 5));
    }
}
