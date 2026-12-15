using DuckShop.Orders;

namespace DuckShop.Tests;

public class InMemoryOrderRepositoryTests : OrderRepositoryContract
{
    protected override IOrderRepository CreateRepository() => new InMemoryOrderRepository();
}
