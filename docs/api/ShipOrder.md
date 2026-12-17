# ShipOrder

*Klasa, przestrzeń nazw `SklepInternetowy`*

Zmiana statusu zamówienia po wysłaniu paczki: z „Opłacone” na „Wysłane”.

## Konstruktory

### `ShipOrder(INotifier notifier)`

Tworzy obiekt z podanymi parametrami.

| Parametr | Opis |
|---|---|
| `notifier` | Kanał, którym klient dostaje informację o wysyłce. |

## Właściwości

### `AllowedFrom`

Wysłać można tylko zamówienie opłacone.

### `NewStatus`

Nowy status: `Shipped`.

## Metody

### `EmailSubject(Order order)`

Temat e-maila o wysyłce.

| Parametr | Opis |
|---|---|
| `order` | Wysyłane zamówienie. |

**Zwraca:** Tekst „Zamówienie {numer}: zostało wysłane”.
