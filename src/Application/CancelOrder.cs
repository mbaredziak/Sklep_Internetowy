namespace SklepInternetowy;

/// <summary>
/// Anulowanie zamówienia. Zamówienie opłacone jest dodatkowo oznaczane do zwrotu środków.
/// </summary>
/// <param name="notifier">Kanał, którym klient dostaje informację o anulowaniu.</param>
public class CancelOrder(INotifier notifier) : OrderStatusChange(notifier)
{
    /// <summary>Nowy status: <see cref="OrderStatus.Cancelled"/>.</summary>
    protected override OrderStatus NewStatus => OrderStatus.Cancelled;

    /// <summary>Anulować można zamówienie oczekujące na płatność lub opłacone (jeszcze niewysłane).</summary>
    protected override OrderStatus[] AllowedFrom => [OrderStatus.AwaitingPayment, OrderStatus.Paid];

    /// <summary>
    /// Ustawia <see cref="Order.RefundRequested"/>, jeśli anulowane zamówienie było już opłacone.
    /// </summary>
    /// <param name="order">Anulowane zamówienie (nadal ze starym statusem).</param>
    protected override void OnChange(Order order)
    {
        order.RefundRequested = order.Status == OrderStatus.Paid;
    }

    /// <summary>Temat e-maila o anulowaniu zamówienia.</summary>
    /// <param name="order">Anulowane zamówienie.</param>
    /// <returns>Tekst „Zamówienie {numer}: zostało anulowane”.</returns>
    protected override string EmailSubject(Order order) =>
        $"Zamówienie {order.Id}: zostało anulowane";
}
