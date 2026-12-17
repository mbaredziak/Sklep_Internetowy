# Product

*Klasa, przestrzeń nazw `SklepInternetowy`*

Produkt w katalogu sklepu wraz ze stanem magazynowym.

## Konstruktory

### `Product(int id, string name, decimal price, int stock)`

Tworzy produkt.

| Parametr | Opis |
|---|---|
| `id` | Numer produktu. |
| `name` | Nazwa produktu. |
| `price` | Cena jednostkowa, musi być większa od 0. |
| `stock` | Stan magazynowy, nie może być ujemny (0 oznacza produkt niedostępny). |

**Wyjątki:**

* `ArgumentOutOfRangeException`: Cena nie jest większa od 0 lub stan jest ujemny.

## Właściwości

### `Id`

Numer produktu.

### `Name`

Nazwa produktu.

### `Price`

Cena jednostkowa.

### `Stock`

Liczba sztuk dostępnych w magazynie.

## Metody

### `Reserve(int quantity)`

Rezerwuje sztuki produktu, czyli zmniejsza stan magazynowy.

| Parametr | Opis |
|---|---|
| `quantity` | Liczba rezerwowanych sztuk, musi być większa od 0. |

**Wyjątki:**

* `ArgumentOutOfRangeException`: Ilość nie jest większa od 0.
* `InsufficientStockException`: Ilość przekracza stan magazynowy. Stan się wtedy nie zmienia.
