namespace SklepInternetowy;

/// <summary>Pozycja w koszyku: produkt i jego ilość.</summary>
public class CartItem
{
    /// <summary>Tworzy pozycję koszyka.</summary>
    /// <param name="product">Dodany produkt.</param>
    /// <param name="quantity">Ilość sztuk.</param>
    public CartItem(Product product, int quantity)
    {
        Product = product;
        Quantity = quantity;
    }

    /// <summary>Produkt w tej pozycji.</summary>
    public Product Product { get; }

    /// <summary>Liczba sztuk. Zmienia ją tylko <see cref="Cart"/>, który pilnuje stanu magazynowego.</summary>
    public int Quantity { get; internal set; }

    /// <summary>Wartość pozycji: cena jednostkowa razy ilość.</summary>
    public decimal LineTotal => Product.Price * Quantity;
}
