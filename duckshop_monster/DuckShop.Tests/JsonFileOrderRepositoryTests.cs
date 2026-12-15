using DuckShop.Orders;

namespace DuckShop.Tests;

/// <summary>Samma tester som för minnet, men ordrarna hamnar i en fil. Varje test får en egen fil.</summary>
public sealed class JsonFileOrderRepositoryTests : OrderRepositoryContract, IDisposable
{
    private readonly string path = Path.Combine(Path.GetTempPath(), $"orders-{Guid.NewGuid()}.json");

    protected override IOrderRepository CreateRepository() => new JsonFileOrderRepository(path);

    public void Dispose()
    {
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }
}
