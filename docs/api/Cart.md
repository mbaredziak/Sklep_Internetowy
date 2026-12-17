# Cart

*Klasa, przestrzeń nazw `SklepInternetowy`*

Koszyk klienta (US-06): dodawanie, zmiana ilości i usuwanie produktów z pilnowaniem stanu magazynowego.

## Właściwości

### `Items`

Pozycje koszyka (jedna pozycja na produkt).

### `Total`

Suma wartości wszystkich pozycji; przelicza się po każdej zmianie.

## Metody

### `Add(Product product, int quantity)`

Dodaje produkt do koszyka. Jeśli produkt już w nim jest, ilości są sumowane.

| Parametr | Opis |
|---|---|
| `product` | Dodawany produkt. |
| `quantity` | Liczba sztuk do dodania, musi być większa od 0. |

**Wyjątki:**

* `ArgumentOutOfRangeException`: Ilość nie jest większa od 0.
* `InsufficientStockException`: Łączna ilość w koszyku przekroczyłaby stan magazynowy. Koszyk się wtedy nie zmienia.

### `ChangeQuantity(int productId, int quantity)`

Ustawia nową ilość produktu, który jest już w koszyku.

| Parametr | Opis |
|---|---|
| `productId` | Numer produktu. |
| `quantity` | Nowa ilość, musi być większa od 0 (do usunięcia służy `Remove`). |

**Wyjątki:**

* `ArgumentOutOfRangeException`: Ilość nie jest większa od 0.
* `InvalidOperationException`: Produktu nie ma w koszyku.
* `InsufficientStockException`: Ilość przekracza stan magazynowy. Dotychczasowa ilość zostaje.

### `Clear()`

Opróżnia koszyk.

### `Remove(int productId)`

Usuwa produkt z koszyka.

| Parametr | Opis |
|---|---|
| `productId` | Numer produktu. |

**Wyjątki:**

* `InvalidOperationException`: Produktu nie ma w koszyku.
