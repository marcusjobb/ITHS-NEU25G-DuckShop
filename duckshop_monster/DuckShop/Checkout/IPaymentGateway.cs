namespace DuckShop.Checkout;

/// <summary>Betalleverantören. I tester byts den mot en stub eller mock, annars skulle vi dra pengar på riktigt.</summary>
public interface IPaymentGateway
{
    /// <summary>Returnerar <c>true</c> om betalningen gick igenom.</summary>
    bool Charge(decimal amount);
}
