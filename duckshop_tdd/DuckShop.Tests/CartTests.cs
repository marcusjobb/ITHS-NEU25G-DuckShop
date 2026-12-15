namespace DuckShop.Tests;

public class CartTests
{
    [Fact]
    public void NewCart_IsEmptyAndCostsNothing()
    {
        var cart = new Cart();

        Assert.True(cart.IsEmpty);
        Assert.Equal(0m, cart.Subtotal);
    }

    [Fact]
    public void Add_TwoDifferentDucks_SumsThePrices()
    {
        var cart = new Cart();

        cart.Add(Ducks.Classic);
        cart.Add(Ducks.Pirate);

        Assert.Equal(138m, cart.Subtotal);
    }

    [Fact]
    public void Add_SameDuckTwice_MergesIntoOneLine()
    {
        var cart = new Cart();

        cart.Add(Ducks.Classic);
        cart.Add(Ducks.Classic);

        CartItem line = Assert.Single(cart.Items);
        Assert.Equal(2, line.Quantity);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void Add_QuantityBelowOne_Throws(int quantity)
    {
        var cart = new Cart();

        Assert.Throws<ArgumentOutOfRangeException>(() => cart.Add(Ducks.Classic, quantity));
    }

    [Theory]
    [InlineData(5, true)]    // precis på gränsen
    [InlineData(6, false)]   // en för mycket
    public void Add_QuantityAroundTheLimit_ThrowsOnlyAbove(int quantity, bool allowed)
    {
        var cart = new Cart();

        if (allowed)
        {
            cart.Add(Ducks.Classic, quantity);
            Assert.Equal(quantity, Assert.Single(cart.Items).Quantity);
        }
        else
        {
            Assert.Throws<InvalidOperationException>(() => cart.Add(Ducks.Classic, quantity));
        }
    }

    [Fact]
    public void Add_PastTheLimitInTwoSteps_Throws()
    {
        var cart = new Cart();
        cart.Add(Ducks.Classic, 3);

        Assert.Throws<InvalidOperationException>(() => cart.Add(Ducks.Classic, 3));
    }

    [Fact]
    public void TotalWeightGrams_AddsUpAllLines()
    {
        var cart = new Cart();
        cart.Add(Ducks.Classic, 2);   // 240 g
        cart.Add(Ducks.Giant);        // 1 800 g

        Assert.Equal(2040, cart.TotalWeightGrams);
    }

    [Fact]
    public void Remove_DuckInTheCart_RemovesTheWholeLine()
    {
        var cart = new Cart();
        cart.Add(Ducks.Classic, 2);

        bool removed = cart.Remove(Ducks.Classic);

        Assert.True(removed);
        Assert.True(cart.IsEmpty);
    }

    [Fact]
    public void Remove_DuckNotInTheCart_ReturnsFalse()
    {
        var cart = new Cart();

        Assert.False(cart.Remove(Ducks.Pirate));
    }
}
