namespace DuckShop.Orders;

/// <summary>
/// Där ordrarna bor. Resten av koden vet att ordrar kan sparas och hittas, inte var eller hur.
/// Det är hela poängen med ett repository.
/// </summary>
public interface IOrderRepository
{
    void Add(Order order);

    IReadOnlyList<Order> All();

    /// <summary>Ordern, eller <c>null</c> om ingen har det id:t.</summary>
    Order? Find(Guid id);
}
