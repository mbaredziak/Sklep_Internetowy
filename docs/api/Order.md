# Order

*Klasa, przestrzeń nazw `SklepInternetowy`*

Zamówienie klienta sklepu.

## Konstruktory

### `Order(int id, string customerEmail)`

Tworzy nowe zamówienie w statusie `AwaitingPayment`.

| Parametr | Opis |
|---|---|
| `id` | Numer zamówienia. |
| `customerEmail` | Adres e-mail klienta, na który wysyłane są powiadomienia. |

## Właściwości

### `CustomerEmail`

Adres e-mail klienta.

### `Id`

Numer zamówienia.

### `RefundRequested`

Informacja, że klient ma dostać zwrot środków (anulowano zamówienie już opłacone).

### `Status`

Aktualny status zamówienia. Zmieniają go klasy dziedziczące po `OrderStatusChange`.
