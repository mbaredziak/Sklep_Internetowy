namespace SklepInternetowy;

/// <summary>
/// Klasa bazowa wzorca Template Method: opisuje stały przebieg zmiany statusu zamówienia.
/// Klasy pochodne podają tylko to, co je różni: nowy status, dozwolone statusy wyjściowe i temat e-maila.
/// </summary>
/// <remarks>
/// Kroki metody szablonowej <see cref="Execute"/>: sprawdzenie <see cref="AllowedFrom"/>,
/// hak <see cref="OnChange"/>, zmiana statusu, wysłanie e-maila do klienta.
/// </remarks>
public abstract class OrderStatusChange
{
    private readonly INotifier _notifier;

    /// <summary>Tworzy operację zmiany statusu.</summary>
    /// <param name="notifier">Kanał, którym klient dostaje powiadomienie o zmianie.</param>
    protected OrderStatusChange(INotifier notifier)
    {
        _notifier = notifier;
    }

    /// <summary>Metoda szablonowa: zmienia status zamówienia i powiadamia klienta.</summary>
    /// <param name="order">Zamówienie, którego status ma zostać zmieniony.</param>
    /// <exception cref="InvalidOperationException">
    /// Aktualny status zamówienia nie znajduje się w <see cref="AllowedFrom"/>.
    /// W takiej sytuacji status nie zmienia się i nie jest wysyłany e-mail.
    /// </exception>
    public void Execute(Order order)
    {
        if (!AllowedFrom.Contains(order.Status))
            throw new InvalidOperationException(
                $"Nie można zmienić statusu z {order.Status} na {NewStatus}.");

        OnChange(order);

        order.Status = NewStatus;

        _notifier.Send(order.CustomerEmail, EmailSubject(order));
    }

    /// <summary>Status, który zamówienie dostaje po zmianie.</summary>
    protected abstract OrderStatus NewStatus { get; }

    /// <summary>Statusy, z których wolno przejść do <see cref="NewStatus"/>.</summary>
    protected abstract OrderStatus[] AllowedFrom { get; }

    /// <summary>Tworzy temat e-maila wysyłanego do klienta po zmianie statusu.</summary>
    /// <param name="order">Zmieniane zamówienie.</param>
    /// <returns>Temat wiadomości.</returns>
    protected abstract string EmailSubject(Order order);

    /// <summary>
    /// Opcjonalny hak wywoływany po sprawdzeniu statusu, a przed jego zmianą.
    /// Domyślnie nic nie robi.
    /// </summary>
    /// <param name="order">Zmieniane zamówienie (nadal ze starym statusem).</param>
    protected virtual void OnChange(Order order) { }
}
