namespace SklepInternetowy.Tests;

public class CheckoutServiceTests
{
    private static Product Mouse(int stock = 10) => new(1, "Mysz", 50m, stock);
    private static Product Keyboard(int stock = 10) => new(2, "Klawiatura", 100m, stock);

    private static Cart CartWith(params (Product Product, int Quantity)[] lines)
    {
        var cart = new Cart();
        foreach (var (product, quantity) in lines)
            cart.Add(product, quantity);
        return cart;
    }

    [Fact]
    public void PlaceOrder_FilledCart_ReturnsOrderAwaitingPayment()
    {
        // Arrange
        var cart = CartWith((Mouse(), 2));
        var checkout = new CheckoutService();

        // Act
        var order = checkout.PlaceOrder(cart, "jan@example.com");

        // Assert (US-07: status „Oczekuje na płatność”)
        Assert.Equal(OrderStatus.AwaitingPayment, order.Status);
        Assert.Equal("jan@example.com", order.CustomerEmail);
        Assert.Equal(1, order.Id);
    }

    [Fact]
    public void PlaceOrder_TwoOrders_AssignsConsecutiveIds()
    {
        // Arrange
        var checkout = new CheckoutService();

        // Act
        var first = checkout.PlaceOrder(CartWith((Mouse(), 1)), "a@example.com");
        var second = checkout.PlaceOrder(CartWith((Mouse(), 1)), "b@example.com");

        // Assert
        Assert.Equal(1, first.Id);
        Assert.Equal(2, second.Id);
    }

    [Fact]
    public void PlaceOrder_FilledCart_ReservesStockOfEveryLine()
    {
        // Arrange (US-07: stany magazynowe są rezerwowane)
        var mouse = Mouse(stock: 10);
        var keyboard = Keyboard(stock: 4);
        var cart = CartWith((mouse, 3), (keyboard, 4));
        var checkout = new CheckoutService();

        // Act
        checkout.PlaceOrder(cart, "jan@example.com");

        // Assert
        Assert.Equal(7, mouse.Stock);
        Assert.Equal(0, keyboard.Stock);
    }

    [Fact]
    public void PlaceOrder_FilledCart_EmptiesCart()
    {
        // Arrange
        var cart = CartWith((Mouse(), 2));
        var checkout = new CheckoutService();

        // Act
        checkout.PlaceOrder(cart, "jan@example.com");

        // Assert
        Assert.Empty(cart.Items);
    }

    [Fact]
    public void PlaceOrder_EmptyCart_Throws()
    {
        // Arrange
        var checkout = new CheckoutService();

        // Act
        var ex = Assert.Throws<InvalidOperationException>(() => checkout.PlaceOrder(new Cart(), "jan@example.com"));

        // Assert
        Assert.Equal("Koszyk jest pusty.", ex.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void PlaceOrder_BlankEmail_ThrowsAndKeepsStockAndCart(string email)
    {
        // Arrange
        var mouse = Mouse(stock: 10);
        var cart = CartWith((mouse, 2));
        var checkout = new CheckoutService();

        // Act
        Assert.Throws<ArgumentException>(() => checkout.PlaceOrder(cart, email));

        // Assert
        Assert.Equal(10, mouse.Stock);
        Assert.Single(cart.Items);
    }

    [Fact]
    public void PlaceOrder_ProductSoldOutAfterAddingToCart_ThrowsAndCreatesNoOrder()
    {
        // Arrange (US-07: ponowne sprawdzenie dostępności przed zapisem)
        var mouse = Mouse(stock: 2);
        var cart = CartWith((mouse, 2));
        mouse.Reserve(1);   // ktoś inny kupił ostatnią sztukę w międzyczasie
        var checkout = new CheckoutService();

        // Act
        Assert.Throws<InsufficientStockException>(() => checkout.PlaceOrder(cart, "jan@example.com"));

        // Assert (klient wraca do koszyka z nietkniętą zawartością)
        Assert.Equal(1, mouse.Stock);
        Assert.Equal(2, Assert.Single(cart.Items).Quantity);
    }

    [Fact]
    public void PlaceOrder_SecondLineUnavailable_DoesNotReserveFirstLine()
    {
        // Arrange (przypadek brzegowy: rezerwacja „wszystko albo nic”)
        var mouse = Mouse(stock: 5);
        var keyboard = Keyboard(stock: 3);
        var cart = CartWith((mouse, 2), (keyboard, 3));
        keyboard.Reserve(1);
        var checkout = new CheckoutService();

        // Act
        Assert.Throws<InsufficientStockException>(() => checkout.PlaceOrder(cart, "jan@example.com"));

        // Assert
        Assert.Equal(5, mouse.Stock);
        Assert.Equal(2, keyboard.Stock);
        Assert.Equal(2, cart.Items.Count);
    }

    [Fact]
    public void PlaceOrder_FailedAttempt_DoesNotConsumeOrderNumber()
    {
        // Arrange
        var checkout = new CheckoutService();
        Assert.Throws<InvalidOperationException>(() => checkout.PlaceOrder(new Cart(), "jan@example.com"));

        // Act
        var order = checkout.PlaceOrder(CartWith((Mouse(), 1)), "jan@example.com");

        // Assert
        Assert.Equal(1, order.Id);
    }
}
