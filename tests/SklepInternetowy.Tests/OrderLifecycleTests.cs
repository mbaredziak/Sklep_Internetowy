using SklepInternetowy.Tests.Helpers;

namespace SklepInternetowy.Tests;

public class OrderLifecycleTests
{
    [Fact]
    public void Execute_PayThenShip_SendsTwoEmailsInOrder()
    {
        // Arrange
        var order = new Order(1, "jan@example.com");
        var notifier = new FakeNotifier();
        var pay = new PayOrder(notifier);
        var ship = new ShipOrder(notifier);

        // Act
        pay.Execute(order);
        ship.Execute(order);

        // Assert
        Assert.Equal(OrderStatus.Shipped, order.Status);
        Assert.Equal(2, notifier.Sent.Count);
        Assert.Equal("Zamówienie 1: płatność przyjęta", notifier.Sent[0].Subject);
        Assert.Equal("Zamówienie 1: zostało wysłane", notifier.Sent[1].Subject);
    }
}
