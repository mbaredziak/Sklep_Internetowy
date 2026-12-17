# CancelOrder

*Klasa, przestrzeń nazw `SklepInternetowy`*

Anulowanie zamówienia. Zamówienie opłacone jest dodatkowo oznaczane do zwrotu środków.

## Konstruktory

### `CancelOrder(INotifier notifier)`

Tworzy obiekt z podanymi parametrami.

| Parametr | Opis |
|---|---|
| `notifier` | Kanał, którym klient dostaje informację o anulowaniu. |

## Właściwości

### `AllowedFrom`

Anulować można zamówienie oczekujące na płatność lub opłacone (jeszcze niewysłane).

### `NewStatus`

Nowy status: `Cancelled`.

## Metody

### `EmailSubject(Order order)`

Temat e-maila o anulowaniu zamówienia.

| Parametr | Opis |
|---|---|
| `order` | Anulowane zamówienie. |

**Zwraca:** Tekst „Zamówienie {numer}: zostało anulowane”.

### `OnChange(Order order)`

Ustawia `RefundRequested`, jeśli anulowane zamówienie było już opłacone.

| Parametr | Opis |
|---|---|
| `order` | Anulowane zamówienie (nadal ze starym statusem). |
