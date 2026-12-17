# OrderStatusChange

*Klasa, przestrzeń nazw `SklepInternetowy`*

Klasa bazowa wzorca Template Method: opisuje stały przebieg zmiany statusu zamówienia. Klasy pochodne podają tylko to, co je różni: nowy status, dozwolone statusy wyjściowe i temat e-maila.

## Uwagi

Kroki metody szablonowej `Execute`: sprawdzenie `AllowedFrom`, hak `OnChange`, zmiana statusu, wysłanie e-maila do klienta.

## Konstruktory

### `OrderStatusChange(INotifier notifier)`

Tworzy operację zmiany statusu.

| Parametr | Opis |
|---|---|
| `notifier` | Kanał, którym klient dostaje powiadomienie o zmianie. |

## Właściwości

### `AllowedFrom`

Statusy, z których wolno przejść do `NewStatus`.

### `NewStatus`

Status, który zamówienie dostaje po zmianie.

## Metody

### `EmailSubject(Order order)`

Tworzy temat e-maila wysyłanego do klienta po zmianie statusu.

| Parametr | Opis |
|---|---|
| `order` | Zmieniane zamówienie. |

**Zwraca:** Temat wiadomości.

### `Execute(Order order)`

Metoda szablonowa: zmienia status zamówienia i powiadamia klienta.

| Parametr | Opis |
|---|---|
| `order` | Zamówienie, którego status ma zostać zmieniony. |

**Wyjątki:**

* `InvalidOperationException`: Aktualny status zamówienia nie znajduje się w `AllowedFrom`. W takiej sytuacji status nie zmienia się i nie jest wysyłany e-mail.

### `OnChange(Order order)`

Opcjonalny hak wywoływany po sprawdzeniu statusu, a przed jego zmianą. Domyślnie nic nie robi.

| Parametr | Opis |
|---|---|
| `order` | Zmieniane zamówienie (nadal ze starym statusem). |
