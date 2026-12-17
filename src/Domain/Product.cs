namespace SklepInternetowy;

/// <summary>Produkt w katalogu sklepu wraz ze stanem magazynowym.</summary>
public class Product
{
    /// <summary>Tworzy produkt.</summary>
    /// <param name="id">Numer produktu.</param>
    /// <param name="name">Nazwa produktu.</param>
    /// <param name="price">Cena jednostkowa, musi być większa od 0.</param>
    /// <param name="stock">Stan magazynowy, nie może być ujemny (0 oznacza produkt niedostępny).</param>
    /// <exception cref="ArgumentOutOfRangeException">Cena nie jest większa od 0 lub stan jest ujemny.</exception>
    public Product(int id, string name, decimal price, int stock)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(price);
        ArgumentOutOfRangeException.ThrowIfNegative(stock);

        Id = id;
        Name = name;
        Price = price;
        Stock = stock;
    }

    /// <summary>Numer produktu.</summary>
    public int Id { get; }

    /// <summary>Nazwa produktu.</summary>
    public string Name { get; }

    /// <summary>Cena jednostkowa.</summary>
    public decimal Price { get; }

    /// <summary>Liczba sztuk dostępnych w magazynie.</summary>
    public int Stock { get; private set; }

    /// <summary>Rezerwuje sztuki produktu, czyli zmniejsza stan magazynowy.</summary>
    /// <param name="quantity">Liczba rezerwowanych sztuk, musi być większa od 0.</param>
    /// <exception cref="ArgumentOutOfRangeException">Ilość nie jest większa od 0.</exception>
    /// <exception cref="InsufficientStockException">Ilość przekracza stan magazynowy. Stan się wtedy nie zmienia.</exception>
    public void Reserve(int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);

        if (quantity > Stock)
            throw new InsufficientStockException(this, quantity);

        Stock -= quantity;
    }
}
