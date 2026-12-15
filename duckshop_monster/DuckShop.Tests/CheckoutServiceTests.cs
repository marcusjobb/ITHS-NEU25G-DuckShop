using DuckShop.Checkout;
using DuckShop.Orders;
using NSubstitute;

namespace DuckShop.Tests;

/// <summary>
/// En test double av varje sort, och märk vilken som används var.
/// Dummy: skickas med men rörs aldrig. Stub: ger färdiga svar. Fake: riktig men enkel (minnesrepositoryt).
/// Mock: vi kontrollerar att ett anrop skedde. Spy: skriver upp vad som hände, vi tittar efteråt.
/// </summary>
public class CheckoutServiceTests
{
    private static readonly DateOnly Today = new(2026, 12, 17);

    private readonly InMemoryOrderRepository orders = new();                    // fake
    private readonly IPaymentGateway payments = Substitute.For<IPaymentGateway>();   // stub/mock
    private readonly IClock clock = Substitute.For<IClock>();                   // stub
    private readonly SpyConfirmationSender confirmations = new();               // spy
    private readonly CheckoutService checkout;

    public CheckoutServiceTests()
    {
        clock.Today.Returns(Today);
        clock.Now.Returns(new DateTimeOffset(2026, 12, 17, 10, 0, 0, TimeSpan.Zero));
        payments.Charge(Arg.Any<decimal>()).Returns(true);

        checkout = new CheckoutService(orders, payments, clock, confirmations);
    }

    [Fact]
    public void Checkout_GiantAndPirate_PaysSubtotalPlusWeightShipping()
    {
        var cart = new Cart();
        cart.Add(Ducks.Giant);    // 349 kr, 1 800 g
        cart.Add(Ducks.Pirate);   // 89 kr, 150 g

        Order order = checkout.Checkout(cart);

        Assert.Equal(438m, order.Subtotal);
        Assert.Equal(69m, order.Shipping);          // 1 950 g: andra viktklassen
        Assert.Equal(507m, order.Total);
    }

    [Fact]
    public void Checkout_WithPercentCoupon_SubtractsTheDiscount()
    {
        var cart = new Cart();
        cart.Add(Ducks.Giant);
        cart.Add(Ducks.Pirate);
        var coupon = new Coupon("JULANKA10", 10, 200m, new DateOnly(2026, 12, 31));

        Order order = checkout.Checkout(cart, coupon);

        Assert.Equal(44m, order.Discount);          // 10 % av 438 = 43,8, avrundat
        Assert.Equal(463m, order.Total);            // 438 - 44 + 69
    }

    [Fact]
    public void Checkout_WithExpiredCoupon_GivesNoDiscount()
    {
        var cart = new Cart();
        cart.Add(Ducks.Giant);
        var expired = new Coupon("GAMMAL", 10, 0m, new DateOnly(2026, 12, 16));   // gick ut igår

        Order order = checkout.Checkout(cart, expired);

        Assert.Equal(0m, order.Discount);
    }

    [Fact]
    public void Checkout_WithFreeShippingCoupon_RemovesTheShipping()
    {
        var cart = new Cart();
        cart.Add(Ducks.Classic);
        var coupon = new Coupon("GRATISFRAKT", 0, 0m, new DateOnly(2027, 1, 31), FreeShipping: true);

        Order order = checkout.Checkout(cart, coupon);

        Assert.Equal(0m, order.Shipping);
        Assert.Equal(49m, order.Total);
    }

    [Fact]
    public void Checkout_Success_ChargesTheTotalExactlyOnce()   // mock
    {
        var cart = new Cart();
        cart.Add(Ducks.RareSanta);   // 1 200 kr: fri frakt

        checkout.Checkout(cart);

        payments.Received(1).Charge(1200m);
    }

    [Fact]
    public void Checkout_Success_SavesTheOrder()   // fake: vi tittar i det riktiga (enkla) repositoryt
    {
        var cart = new Cart();
        cart.Add(Ducks.Classic);

        Order order = checkout.Checkout(cart);

        Assert.Equal(order, orders.Find(order.Id));
    }

    [Fact]
    public void Checkout_Success_SendsOneConfirmationForTheOrder()   // spy
    {
        var cart = new Cart();
        cart.Add(Ducks.Classic);

        Order order = checkout.Checkout(cart);

        Assert.Equal([order], confirmations.Sent);
    }

    [Fact]
    public void Checkout_PaymentDeclined_SavesAndConfirmsNothing()
    {
        payments.Charge(Arg.Any<decimal>()).Returns(false);   // stubben ändrar sig
        var cart = new Cart();
        cart.Add(Ducks.Classic);

        Assert.Throws<PaymentDeclinedException>(() => checkout.Checkout(cart));

        Assert.Empty(orders.All());
        Assert.Empty(confirmations.Sent);
    }

    [Fact]
    public void Checkout_EmptyCart_ThrowsBeforeTouchingThePaymentGateway()
    {
        var emptyCart = new Cart();

        Assert.Throws<InvalidOperationException>(() => checkout.Checkout(emptyCart));

        payments.DidNotReceive().Charge(Arg.Any<decimal>());
    }

    [Fact]
    public void Checkout_EmptyCart_DoesNotNeedAnythingButTheCart()
    {
        // Dummy: vi vet att inget av beroendena används, så de får vara tomma skal.
        var service = new CheckoutService(
            Substitute.For<IOrderRepository>(),
            Substitute.For<IPaymentGateway>(),
            Substitute.For<IClock>(),
            Substitute.For<IConfirmationSender>());

        Assert.Throws<InvalidOperationException>(() => service.Checkout(new Cart()));
    }
}
