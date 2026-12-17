using SklepInternetowy.Tests.Helpers;

namespace SklepInternetowy.Tests.Functional;

/// <summary>
/// Testy funkcjonalne przypadku użycia „Złóż zamówienie” (docs/use-cases.md).
/// Łączą koszyk, składanie zamówienia i wzorzec Template Method (płatność + e-mail)
/// tak, jak robiłby to klient sklepu.
/// </summary>
public class PlaceOrderScenarioTests
{
    private const string CustomerEmail = "jan@example.com";

    [Fact]
    public void MainScenario_CustomerPlacesOrderAndPaysForIt()
    {
        // Arrange: klient ma w koszyku dwa produkty (warunek wstępny: koszyk niepusty)
        var mouse = new Product(1, "Mysz", 50m, stock: 10);
        var keyboard = new Product(2, "Klawiatura", 129.99m, stock: 5);
        var cart = new Cart();
        cart.Add(mouse, 2);
        cart.Add(keyboard, 1);
        var notifier = new FakeNotifier();
        var checkout = new CheckoutService();
        var pay = new PayOrder(notifier);

        // Act: kroki 1-4 scenariusza: zatwierdzenie zamówienia
        var order = checkout.PlaceOrder(cart, CustomerEmail);

        // Assert po kroku 4: zamówienie czeka na płatność, towar zarezerwowany, koszyk pusty
        Assert.Equal(OrderStatus.AwaitingPayment, order.Status);
        Assert.Equal(8, mouse.Stock);
        Assert.Equal(4, keyboard.Stock);
        Assert.Empty(cart.Items);
        Assert.Empty(notifier.Sent);

        // Act: kroki 5-6: płatność została autoryzowana
        pay.Execute(order);

        // Assert po kroku 6: zamówienie opłacone, klient dostał potwierdzenie
        Assert.Equal(OrderStatus.Paid, order.Status);
        var message = Assert.Single(notifier.Sent);
        Assert.Equal(CustomerEmail, message.To);
        Assert.Equal($"Zamówienie {order.Id}: płatność przyjęta", message.Subject);
    }

    [Fact]
    public void AlternativeScenario2a_ProductSoldOut_OrderIsNotCreatedAndCustomerReturnsToCart()
    {
        // Arrange: ostatnia sztuka trafia do koszyka, ale w międzyczasie ktoś ją kupuje
        var mouse = new Product(1, "Mysz", 50m, stock: 1);
        var cart = new Cart();
        cart.Add(mouse, 1);
        mouse.Reserve(1);
        var checkout = new CheckoutService();

        // Act: krok 3: klient zatwierdza dane
        var ex = Assert.Throws<InsufficientStockException>(() => checkout.PlaceOrder(cart, CustomerEmail));

        // Assert: system informuje klienta (komunikat), zamówienie nie powstaje, koszyk zostaje
        Assert.Contains("Mysz", ex.Message);
        Assert.Equal(0, mouse.Stock);
        Assert.Equal(1, Assert.Single(cart.Items).Quantity);
    }

    [Fact]
    public void AlternativeScenario5a_PaymentRejected_OrderStaysAwaitingPaymentAndCustomerCanRetry()
    {
        // Arrange: zamówienie złożone, ale pierwsza płatność została odrzucona
        // (bramka nic nie zgłasza, więc PayOrder nie jest wywoływany)
        var cart = new Cart();
        cart.Add(new Product(1, "Mysz", 50m, stock: 3), 1);
        var notifier = new FakeNotifier();
        var order = new CheckoutService().PlaceOrder(cart, CustomerEmail);
        var pay = new PayOrder(notifier);

        // Assert: po odrzuconej płatności nic się nie zmienia
        Assert.Equal(OrderStatus.AwaitingPayment, order.Status);
        Assert.Empty(notifier.Sent);

        // Act: klient ponawia próbę i tym razem płatność przechodzi
        pay.Execute(order);

        // Assert
        Assert.Equal(OrderStatus.Paid, order.Status);
        Assert.Single(notifier.Sent);
    }
}
