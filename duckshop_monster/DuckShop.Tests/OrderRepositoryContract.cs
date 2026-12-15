using DuckShop.Orders;

namespace DuckShop.Tests;

/// <summary>
/// Kontraktet för ett orderrepository. Testerna står här, en gång, och körs mot varje implementation.
/// Går de gröna mot minnet och mot filen är de utbytbara. Det är ett repositorys löfte.
/// </summary>
public abstract class OrderRepositoryContract
{
    protected abstract IOrderRepository CreateRepository();

    [Fact]
    public void NewRepository_IsEmpty()
    {
        IOrderRepository repository = CreateRepository();

        Assert.Empty(repository.All());
    }

    [Fact]
    public void Add_ThenFind_ReturnsTheSameOrder()
    {
        IOrderRepository repository = CreateRepository();
        Order order = TestOrders.Create();

        repository.Add(order);
        Order? found = repository.Find(order.Id);

        Assert.NotNull(found);
        Assert.Equal(order.Id, found.Id);
        Assert.Equal(order.Total, found.Total);
        Assert.Equal(2, found.Lines.Count);
    }

    [Fact]
    public void Find_UnknownId_ReturnsNull()
    {
        IOrderRepository repository = CreateRepository();
        repository.Add(TestOrders.Create());

        Assert.Null(repository.Find(Guid.NewGuid()));
    }

    [Fact]
    public void All_AfterTwoAdds_ReturnsBothInOrder()
    {
        IOrderRepository repository = CreateRepository();
        Order first = TestOrders.Create();
        Order second = TestOrders.Create();

        repository.Add(first);
        repository.Add(second);

        Assert.Equal([first.Id, second.Id], repository.All().Select(order => order.Id));
    }
}
