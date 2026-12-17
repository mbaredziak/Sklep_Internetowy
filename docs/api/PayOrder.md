# PayOrder

*Klasa, przestrzeń nazw `SklepInternetowy`*

Zmiana statusu zamówienia po przyjęciu płatności: z „Oczekuje na płatność” na „Opłacone”.

## Konstruktory

### `PayOrder(INotifier notifier)`

Tworzy obiekt z podanymi parametrami.

| Parametr | Opis |
|---|---|
| `notifier` | Kanał, którym klient dostaje potwierdzenie płatności. |

## Właściwości

### `AllowedFrom`

Opłacić można tylko zamówienie oczekujące na płatność.

### `NewStatus`

Nowy status: `Paid`.

## Metody

### `EmailSubject(Order order)`

Temat e-maila z potwierdzeniem płatności.

| Parametr | Opis |
|---|---|
| `order` | Opłacane zamówienie. |

**Zwraca:** Tekst „Zamówienie {numer}: płatność przyjęta”.
