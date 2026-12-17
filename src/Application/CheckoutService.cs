namespace SklepInternetowy;

/// <summary>
/// Składanie zamówienia z koszyka (US-07, przypadek użycia „Złóż zamówienie”).
/// </summary>
public class CheckoutService
{
    private int _nextOrderId = 1;

    /// <summary>
    /// Tworzy zamówienie ze statusem „Oczekuje na płatność”, rezerwuje towar i opróżnia koszyk.
    /// Dostępność wszystkich pozycji jest sprawdzana przed rezerwacją, więc rezerwacja jest
    /// „wszystko albo nic”.
    /// </summary>
    /// <param name="cart">Koszyk klienta.</param>
    /// <param name="customerEmail">Adres e-mail klienta.</param>
    /// <returns>Nowe zamówienie w statusie <see cref="OrderStatus.AwaitingPayment"/>.</returns>
    /// <exception cref="ArgumentException">Adres e-mail jest pusty.</exception>
    /// <exception cref="InvalidOperationException">Koszyk jest pusty.</exception>
    /// <exception cref="InsufficientStockException">
    /// Któregoś produktu zabrakło w magazynie. Zamówienie nie powstaje, a stany i koszyk zostają bez zmian.
    /// </exception>
    public Order PlaceOrder(Cart cart, string customerEmail)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(customerEmail);
        if (cart.Items.Count == 0)
            throw new InvalidOperationException("Koszyk jest pusty.");

        EnsureAllAvailable(cart);
        ReserveStock(cart);

        var order = new Order(_nextOrderId++, customerEmail);
        cart.Clear();
        return order;
    }

    private static void EnsureAllAvailable(Cart cart)
    {
        foreach (var item in cart.Items.Where(item => item.Quantity > item.Product.Stock))
            throw new InsufficientStockException(item.Product, item.Quantity);
    }

    private static void ReserveStock(Cart cart)
    {
        foreach (var item in cart.Items)
            item.Product.Reserve(item.Quantity);
    }
}
