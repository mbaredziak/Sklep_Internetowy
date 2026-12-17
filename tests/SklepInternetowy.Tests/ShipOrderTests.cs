using SklepInternetowy.Tests.Helpers;

namespace SklepInternetowy.Tests;

public class ShipOrderTests
{
    [Fact]
    public void Execute_PaidOrder_ChangesStatusToShippedAndNotifiesCustomer()
    {
        // Arrange
        var order = TestOrders.WithStatus(OrderStatus.Paid, id: 3, email: "ewa@example.com");
        var notifier = new FakeNotifier();
        var ship = new ShipOrder(notifier);

        // Act
        ship.Execute(order);

        // Assert
        Assert.Equal(OrderStatus.Shipped, order.Status);
        var message = Assert.Single(notifier.Sent);
        Assert.Equal("ewa@example.com", message.To);
        Assert.Equal("Zamówienie 3: zostało wysłane", message.Subject);
    }

    [Fact]
    public void Execute_UnpaidOrder_ThrowsAndSendsNoEmail()
    {
        // Arrange (sytuacja błędna: wysyłka nieopłaconego zamówienia)
        var order = TestOrders.WithStatus(OrderStatus.AwaitingPayment);
        var notifier = new FakeNotifier();
        var ship = new ShipOrder(notifier);

        // Act
        var ex = Assert.Throws<InvalidOperationException>(() => ship.Execute(order));

        // Assert
        Assert.Equal("Nie można zmienić statusu z AwaitingPayment na Shipped.", ex.Message);
        Assert.Equal(OrderStatus.AwaitingPayment, order.Status);
        Assert.Empty(notifier.Sent);
    }

    [Theory]
    [InlineData(OrderStatus.Shipped)]
    [InlineData(OrderStatus.Cancelled)]
    public void Execute_ShippedOrCancelledOrder_Throws(OrderStatus status)
    {
        // Arrange
        var order = TestOrders.WithStatus(status);
        var ship = new ShipOrder(new FakeNotifier());

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => ship.Execute(order));
        Assert.Equal(status, order.Status);
    }
}
