namespace DuckShop.Checkout;

/// <summary>Betalningen nekades. Ingen order läggs och ingen bekräftelse skickas.</summary>
public sealed class PaymentDeclinedException(decimal amount)
    : Exception($"Betalningen på {amount} kr nekades.");
