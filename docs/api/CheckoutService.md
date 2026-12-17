# CheckoutService

*Klasa, przestrzeń nazw `SklepInternetowy`*

Składanie zamówienia z koszyka (US-07, przypadek użycia „Złóż zamówienie”).

## Metody

### `PlaceOrder(Cart cart, string customerEmail)`

Tworzy zamówienie ze statusem „Oczekuje na płatność”, rezerwuje towar i opróżnia koszyk. Dostępność wszystkich pozycji jest sprawdzana przed rezerwacją, więc rezerwacja jest „wszystko albo nic”.

| Parametr | Opis |
|---|---|
| `cart` | Koszyk klienta. |
| `customerEmail` | Adres e-mail klienta. |

**Zwraca:** Nowe zamówienie w statusie `AwaitingPayment`.

**Wyjątki:**

* `ArgumentException`: Adres e-mail jest pusty.
* `InvalidOperationException`: Koszyk jest pusty.
* `InsufficientStockException`: Któregoś produktu zabrakło w magazynie. Zamówienie nie powstaje, a stany i koszyk zostają bez zmian.
