namespace DuckShop.Checkout;

/// <summary>Den riktiga klockan.</summary>
public sealed class SystemClock : IClock
{
    public DateOnly Today => DateOnly.FromDateTime(DateTime.Now);

    public DateTimeOffset Now => DateTimeOffset.Now;
}
