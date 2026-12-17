namespace SklepInternetowy;

/// <summary>Status zamówienia w demonstracji wzorca Template Method.</summary>
public enum OrderStatus
{
    /// <summary>Zamówienie złożone, czeka na płatność klienta.</summary>
    AwaitingPayment,

    /// <summary>Płatność została przyjęta.</summary>
    Paid,

    /// <summary>Zamówienie zostało wysłane do klienta.</summary>
    Shipped,

    /// <summary>Zamówienie zostało anulowane.</summary>
    Cancelled
}

/// <summary>Zamówienie klienta sklepu.</summary>
public class Order
{
    /// <summary>Tworzy nowe zamówienie w statusie <see cref="OrderStatus.AwaitingPayment"/>.</summary>
    /// <param name="id">Numer zamówienia.</param>
    /// <param name="customerEmail">Adres e-mail klienta, na który wysyłane są powiadomienia.</param>
    public Order(int id, string customerEmail)
    {
        Id = id;
        CustomerEmail = customerEmail;
        Status = OrderStatus.AwaitingPayment;
    }

    /// <summary>Numer zamówienia.</summary>
    public int Id { get; }

    /// <summary>Adres e-mail klienta.</summary>
    public string CustomerEmail { get; }

    /// <summary>Aktualny status zamówienia. Zmieniają go klasy dziedziczące po <see cref="OrderStatusChange"/>.</summary>
    public OrderStatus Status { get; set; }

    /// <summary>Informacja, że klient ma dostać zwrot środków (anulowano zamówienie już opłacone).</summary>
    public bool RefundRequested { get; set; }
}
