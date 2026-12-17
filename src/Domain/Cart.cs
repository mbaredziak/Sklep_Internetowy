namespace SklepInternetowy;

/// <summary>
/// Koszyk klienta (US-06): dodawanie, zmiana ilości i usuwanie produktów z pilnowaniem stanu magazynowego.
/// </summary>
public class Cart
{
    private readonly List<CartItem> _items = new();

    /// <summary>Pozycje koszyka (jedna pozycja na produkt).</summary>
    public IReadOnlyList<CartItem> Items => _items;

    /// <summary>Suma wartości wszystkich pozycji; przelicza się po każdej zmianie.</summary>
    public decimal Total => _items.Sum(item => item.LineTotal);

    /// <summary>
    /// Dodaje produkt do koszyka. Jeśli produkt już w nim jest, ilości są sumowane.
    /// </summary>
    /// <param name="product">Dodawany produkt.</param>
    /// <param name="quantity">Liczba sztuk do dodania, musi być większa od 0.</param>
    /// <exception cref="ArgumentOutOfRangeException">Ilość nie jest większa od 0.</exception>
    /// <exception cref="InsufficientStockException">
    /// Łączna ilość w koszyku przekroczyłaby stan magazynowy. Koszyk się wtedy nie zmienia.
    /// </exception>
    public void Add(Product product, int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);

        var existing = FindItem(product.Id);
        var newQuantity = (existing?.Quantity ?? 0) + quantity;
        EnsureInStock(product, newQuantity);

        if (existing == null)
            _items.Add(new CartItem(product, quantity));
        else
            existing.Quantity = newQuantity;
    }

    /// <summary>Ustawia nową ilość produktu, który jest już w koszyku.</summary>
    /// <param name="productId">Numer produktu.</param>
    /// <param name="quantity">Nowa ilość, musi być większa od 0 (do usunięcia służy <see cref="Remove"/>).</param>
    /// <exception cref="ArgumentOutOfRangeException">Ilość nie jest większa od 0.</exception>
    /// <exception cref="InvalidOperationException">Produktu nie ma w koszyku.</exception>
    /// <exception cref="InsufficientStockException">Ilość przekracza stan magazynowy. Dotychczasowa ilość zostaje.</exception>
    public void ChangeQuantity(int productId, int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);

        var item = GetItem(productId);

        EnsureInStock(item.Product, quantity);
        item.Quantity = quantity;
    }

    /// <summary>Usuwa produkt z koszyka.</summary>
    /// <param name="productId">Numer produktu.</param>
    /// <exception cref="InvalidOperationException">Produktu nie ma w koszyku.</exception>
    public void Remove(int productId)
    {
        _items.Remove(GetItem(productId));
    }

    /// <summary>Opróżnia koszyk.</summary>
    public void Clear()
    {
        _items.Clear();
    }

    private CartItem? FindItem(int productId) =>
        _items.FirstOrDefault(item => item.Product.Id == productId);

    private CartItem GetItem(int productId) =>
        FindItem(productId)
        ?? throw new InvalidOperationException($"Produktu o numerze {productId} nie ma w koszyku.");

    private static void EnsureInStock(Product product, int quantity)
    {
        if (quantity > product.Stock)
            throw new InsufficientStockException(product, quantity);
    }
}
