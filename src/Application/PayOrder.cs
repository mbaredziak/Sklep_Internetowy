namespace SklepInternetowy;

/// <summary>Zmiana statusu zamówienia po przyjęciu płatności: z „Oczekuje na płatność” na „Opłacone”.</summary>
/// <param name="notifier">Kanał, którym klient dostaje potwierdzenie płatności.</param>
public class PayOrder(INotifier notifier) : OrderStatusChange(notifier)
{
    /// <summary>Nowy status: <see cref="OrderStatus.Paid"/>.</summary>
    protected override OrderStatus NewStatus => OrderStatus.Paid;

    /// <summary>Opłacić można tylko zamówienie oczekujące na płatność.</summary>
    protected override OrderStatus[] AllowedFrom => [OrderStatus.AwaitingPayment];

    /// <summary>Temat e-maila z potwierdzeniem płatności.</summary>
    /// <param name="order">Opłacane zamówienie.</param>
    /// <returns>Tekst „Zamówienie {numer}: płatność przyjęta”.</returns>
    protected override string EmailSubject(Order order) =>
        $"Zamówienie {order.Id}: płatność przyjęta";
}
