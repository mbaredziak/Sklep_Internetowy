# InsufficientStockException

*Wyjątek, przestrzeń nazw `SklepInternetowy`*

Błąd zgłaszany, gdy żądana ilość produktu przekracza jego stan magazynowy.

## Konstruktory

### `InsufficientStockException(Product product, int requested)`

Tworzy wyjątek z komunikatem zawierającym nazwę produktu oraz dostępną i żądaną ilość.

| Parametr | Opis |
|---|---|
| `product` | Produkt, którego zabrakło. |
| `requested` | Żądana ilość. |

## Właściwości

### `Available`

Ilość dostępna w magazynie w chwili błędu.

### `ProductId`

Numer produktu, którego zabrakło.

### `Requested`

Ilość, której zażądano.
