namespace SklepInternetowy.Tests.Helpers;

/// <summary>Pomocnicze metody tworzące zamówienia w zadanym stanie.</summary>
public static class TestOrders
{
    public static Order WithStatus(OrderStatus status, int id = 1, string email = "jan@example.com")
    {
        var order = new Order(id, email);
        order.Status = status;
        return order;
    }
}
