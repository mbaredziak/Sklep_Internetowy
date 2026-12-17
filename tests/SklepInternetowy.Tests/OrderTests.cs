namespace SklepInternetowy.Tests;

public class OrderTests
{
    [Fact]
    public void Constructor_NewOrder_StartsAwaitingPaymentWithoutRefund()
    {
        // Arrange & Act
        var order = new Order(7, "anna@example.com");

        // Assert
        Assert.Equal(7, order.Id);
        Assert.Equal("anna@example.com", order.CustomerEmail);
        Assert.Equal(OrderStatus.AwaitingPayment, order.Status);
        Assert.False(order.RefundRequested);
    }
}
