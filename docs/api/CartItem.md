# CartItem

*Klasa, przestrzeń nazw `SklepInternetowy`*

Pozycja w koszyku: produkt i jego ilość.

## Konstruktory

### `CartItem(Product product, int quantity)`

Tworzy pozycję koszyka.

| Parametr | Opis |
|---|---|
| `product` | Dodany produkt. |
| `quantity` | Ilość sztuk. |

## Właściwości

### `LineTotal`

Wartość pozycji: cena jednostkowa razy ilość.

### `Product`

Produkt w tej pozycji.

### `Quantity`

Liczba sztuk. Zmienia ją tylko `Cart`, który pilnuje stanu magazynowego.
