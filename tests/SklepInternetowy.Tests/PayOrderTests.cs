using SklepInternetowy.Tests.Helpers;

namespace SklepInternetowy.Tests;

public class PayOrderTests
{
    [Fact]
    public void Execute_OrderAwaitingPayment_ChangesStatusToPaid()
    {
        // Arrange
        var order = TestOrders.WithStatus(OrderStatus.AwaitingPayment);
        var pay = new PayOrder(new FakeNotifier());

        // Act
        pay.Execute(order);

        // Assert
        Assert.Equal(OrderStatus.Paid, order.Status);
    }

    [Fact]
    public void Execute_OrderAwaitingPayment_SendsConfirmationToCustomer()
    {
        // Arrange
        var order = TestOrders.WithStatus(OrderStatus.AwaitingPayment, id: 5, email: "jan@example.com");
        var notifier = new FakeNotifier();
        var pay = new PayOrder(notifier);

        // Act
        pay.Execute(order);

        // Assert
        var message = Assert.Single(notifier.Sent);
        Assert.Equal("jan@example.com", message.To);
        Assert.Equal("Zamówienie 5: płatność przyjęta", message.Subject);
    }

    [Fact]
    public void Execute_OrderAlreadyPaid_ThrowsAndSendsNoEmail()
    {
        // Arrange (przypadek brzegowy: podwójna płatność)
        var order = TestOrders.WithStatus(OrderStatus.Paid);
        var notifier = new FakeNotifier();
        var pay = new PayOrder(notifier);

        // Act
        Assert.Throws<InvalidOperationException>(() => pay.Execute(order));

        // Assert
        Assert.Equal(OrderStatus.Paid, order.Status);
        Assert.Empty(notifier.Sent);
    }

    [Theory]
    [InlineData(OrderStatus.Shipped)]
    [InlineData(OrderStatus.Cancelled)]
    public void Execute_OrderShippedOrCancelled_ThrowsAndKeepsStatus(OrderStatus status)
    {
        // Arrange
        var order = TestOrders.WithStatus(status);
        var pay = new PayOrder(new FakeNotifier());

        // Act
        Assert.Throws<InvalidOperationException>(() => pay.Execute(order));

        // Assert
        Assert.Equal(status, order.Status);
    }

    [Fact]
    public void Execute_NotAllowedChange_ErrorMessageNamesBothStatuses()
    {
        // Arrange
        var order = TestOrders.WithStatus(OrderStatus.Cancelled);
        var pay = new PayOrder(new FakeNotifier());

        // Act
        var ex = Assert.Throws<InvalidOperationException>(() => pay.Execute(order));

        // Assert
        Assert.Equal("Nie można zmienić statusu z Cancelled na Paid.", ex.Message);
    }
}
