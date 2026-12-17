namespace SklepInternetowy;

/// <summary>Zmiana statusu zamówienia po wysłaniu paczki: z „Opłacone” na „Wysłane”.</summary>
/// <param name="notifier">Kanał, którym klient dostaje informację o wysyłce.</param>
public class ShipOrder(INotifier notifier) : OrderStatusChange(notifier)
{
    /// <summary>Nowy status: <see cref="OrderStatus.Shipped"/>.</summary>
    protected override OrderStatus NewStatus => OrderStatus.Shipped;

    /// <summary>Wysłać można tylko zamówienie opłacone.</summary>
    protected override OrderStatus[] AllowedFrom => [OrderStatus.Paid];

    /// <summary>Temat e-maila o wysyłce.</summary>
    /// <param name="order">Wysyłane zamówienie.</param>
    /// <returns>Tekst „Zamówienie {numer}: zostało wysłane”.</returns>
    protected override string EmailSubject(Order order) =>
        $"Zamówienie {order.Id}: zostało wysłane";
}
