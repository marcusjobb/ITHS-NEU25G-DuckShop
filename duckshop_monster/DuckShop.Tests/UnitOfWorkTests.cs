using DuckShop.Orders;

namespace DuckShop.Tests;

public class UnitOfWorkTests
{
    private readonly InMemoryOrderRepository orders = new();
    private readonly InMemoryStockRepository stock = new(new Dictionary<Product, int>
    {
        [Ducks.Pirate] = 2,
        [Ducks.RareSanta] = 1
    });
    private readonly UnitOfWork unitOfWork;

    public UnitOfWorkTests() => unitOfWork = new UnitOfWork(orders, stock);

    [Fact]
    public void Register_BeforeCommit_ChangesNothing()
    {
        unitOfWork.RegisterOrder(TestOrders.Create());
        unitOfWork.RegisterSale(Ducks.Pirate, 1);

        Assert.Empty(orders.All());
        Assert.Equal(2, stock.Available(Ducks.Pirate));
    }

    [Fact]
    public void Commit_SavesTheOrderAndEmptiesTheStockTogether()
    {
        unitOfWork.RegisterOrder(TestOrders.Create());
        unitOfWork.RegisterSale(Ducks.Pirate, 1);

        unitOfWork.Commit();

        Assert.Single(orders.All());
        Assert.Equal(1, stock.Available(Ducks.Pirate));
    }

    [Fact]
    public void Commit_NotEnoughStock_ChangesNothingAtAll()
    {
        unitOfWork.RegisterOrder(TestOrders.Create());
        unitOfWork.RegisterSale(Ducks.Pirate, 1);       // finns
        unitOfWork.RegisterSale(Ducks.RareSanta, 2);    // finns bara 1

        Assert.Throws<InvalidOperationException>(() => unitOfWork.Commit());

        Assert.Empty(orders.All());
        Assert.Equal(2, stock.Available(Ducks.Pirate));   // den första försäljningen genomfördes inte heller
    }

    [Fact]
    public void Rollback_ThrowsAwayWhatWasRegistered()
    {
        unitOfWork.RegisterOrder(TestOrders.Create());
        unitOfWork.RegisterSale(Ducks.Pirate, 1);

        unitOfWork.Rollback();
        unitOfWork.Commit();   // inget kvar att genomföra

        Assert.Empty(orders.All());
        Assert.Equal(2, stock.Available(Ducks.Pirate));
    }
}
