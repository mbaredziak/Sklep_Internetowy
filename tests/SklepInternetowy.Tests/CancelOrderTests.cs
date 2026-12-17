using SklepInternetowy.Tests.Helpers;

namespace SklepInternetowy.Tests;

public class CancelOrderTests
{
    [Fact]
    public void Execute_UnpaidOrder_CancelsWithoutRefund()
    {
        // Arrange
        var order = TestOrders.WithStatus(OrderStatus.AwaitingPayment);
        var cancel = new CancelOrder(new FakeNotifier());

        // Act
        cancel.Execute(order);

        // Assert
        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.False(order.RefundRequested);
    }

    [Fact]
    public void Execute_PaidOrder_CancelsAndRequestsRefund()
    {
        // Arrange (hook OnChange sprawdza status sprzed anulowania)
        var order = TestOrders.WithStatus(OrderStatus.Paid);
        var cancel = new CancelOrder(new FakeNotifier());

        // Act
        cancel.Execute(order);

        // Assert
        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.True(order.RefundRequested);
    }

    [Fact]
    public void Execute_CancellableOrder_SendsCancellationEmail()
    {
        // Arrange
        var order = TestOrders.WithStatus(OrderStatus.Paid, id: 9, email: "piotr@example.com");
        var notifier = new FakeNotifier();
        var cancel = new CancelOrder(notifier);

        // Act
        cancel.Execute(order);

        // Assert
        var message = Assert.Single(notifier.Sent);
        Assert.Equal("piotr@example.com", message.To);
        Assert.Equal("Zamówienie 9: zostało anulowane", message.Subject);
    }

    [Fact]
    public void Execute_ShippedOrder_ThrowsAndDoesNotRequestRefund()
    {
        // Arrange (wysłanego zamówienia nie można anulować)
        var order = TestOrders.WithStatus(OrderStatus.Shipped);
        var notifier = new FakeNotifier();
        var cancel = new CancelOrder(notifier);

        // Act
        Assert.Throws<InvalidOperationException>(() => cancel.Execute(order));

        // Assert
        Assert.Equal(OrderStatus.Shipped, order.Status);
        Assert.False(order.RefundRequested);
        Assert.Empty(notifier.Sent);
    }

    [Fact]
    public void Execute_AlreadyCancelledOrder_Throws()
    {
        // Arrange (przypadek brzegowy: podwójne anulowanie)
        var order = TestOrders.WithStatus(OrderStatus.Cancelled);
        var cancel = new CancelOrder(new FakeNotifier());

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => cancel.Execute(order));
    }
}
