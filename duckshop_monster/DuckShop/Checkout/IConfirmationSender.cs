using DuckShop.Orders;

namespace DuckShop.Checkout;

/// <summary>Skickar orderbekräftelsen (mejl, i den riktiga webbshopen).</summary>
public interface IConfirmationSender
{
    void Send(Order order);
}
