# Dokumentacja API: SklepInternetowy

Wygenerowana automatycznie z komentarzy `///` w kodzie (`python3 tools/generate-docs.py`). Nie edytuj tych plików ręcznie: zmieniaj komentarze w `src/` i wygeneruj dokumentację ponownie.

| Typ | Rodzaj | Opis |
|---|---|---|
| [CancelOrder](CancelOrder.md) | Klasa | Anulowanie zamówienia. |
| [Cart](Cart.md) | Klasa | Koszyk klienta (US-06): dodawanie, zmiana ilości i usuwanie produktów z pilnowaniem stanu magazynowego. |
| [CartItem](CartItem.md) | Klasa | Pozycja w koszyku: produkt i jego ilość. |
| [CheckoutService](CheckoutService.md) | Klasa | Składanie zamówienia z koszyka (US-07, przypadek użycia „Złóż zamówienie”). |
| [ConsoleNotifier](ConsoleNotifier.md) | Klasa | Powiadomienia wypisywane w konsoli. |
| [INotifier](INotifier.md) | Interfejs | Kanał powiadomień dla klienta (np. e-mail). |
| [InsufficientStockException](InsufficientStockException.md) | Wyjątek | Błąd zgłaszany, gdy żądana ilość produktu przekracza jego stan magazynowy. |
| [Order](Order.md) | Klasa | Zamówienie klienta sklepu. |
| [OrderStatus](OrderStatus.md) | Wyliczenie | Status zamówienia w demonstracji wzorca Template Method. |
| [OrderStatusChange](OrderStatusChange.md) | Klasa | Klasa bazowa wzorca Template Method: opisuje stały przebieg zmiany statusu zamówienia. |
| [PayOrder](PayOrder.md) | Klasa | Zmiana statusu zamówienia po przyjęciu płatności: z „Oczekuje na płatność” na „Opłacone”. |
| [Product](Product.md) | Klasa | Produkt w katalogu sklepu wraz ze stanem magazynowym. |
| [ShipOrder](ShipOrder.md) | Klasa | Zmiana statusu zamówienia po wysłaniu paczki: z „Opłacone” na „Wysłane”. |
