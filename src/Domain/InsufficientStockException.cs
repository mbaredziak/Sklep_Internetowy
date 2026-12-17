namespace SklepInternetowy;

/// <summary>Błąd zgłaszany, gdy żądana ilość produktu przekracza jego stan magazynowy.</summary>
public class InsufficientStockException : InvalidOperationException
{
    /// <summary>Tworzy wyjątek z komunikatem zawierającym nazwę produktu oraz dostępną i żądaną ilość.</summary>
    /// <param name="product">Produkt, którego zabrakło.</param>
    /// <param name="requested">Żądana ilość.</param>
    public InsufficientStockException(Product product, int requested)
        : base($"Brak wystarczającego stanu magazynowego produktu „{product.Name}” " +
               $"(dostępne: {product.Stock}, żądane: {requested}).")
    {
        ProductId = product.Id;
        Available = product.Stock;
        Requested = requested;
    }

    /// <summary>Numer produktu, którego zabrakło.</summary>
    public int ProductId { get; }

    /// <summary>Ilość dostępna w magazynie w chwili błędu.</summary>
    public int Available { get; }

    /// <summary>Ilość, której zażądano.</summary>
    public int Requested { get; }
}
