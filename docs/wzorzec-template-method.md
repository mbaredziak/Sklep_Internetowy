# Wzorzec projektowy: Template Method

Wzorzec z [katalogu refactoring.guru](https://refactoring.guru/pl/design-patterns/template-method).

![Diagram klas](diagram-klas-template-method.png)

Plik źródłowy diagramu: [`diagram-klas-template-method.mmd`](diagram-klas-template-method.mmd)

## Po co nam ten wzorzec

Zamówienie w sklepie zmienia status, np. z „Oczekuje na płatność” na „Opłacone”, potem „Wysłane”.
Za każdym razem robimy to samo:

1. sprawdzamy, czy taka zmiana jest dozwolona,
2. zmieniamy status,
3. wysyłamy klientowi e-mail.

Różni się tylko nowy status i treść e-maila. Zamiast pisać ten sam kod trzy razy,
zapisujemy go raz w klasie `OrderStatusChange` (metoda `Execute()`).
Przed zmianą statusu `Execute()` wywołuje też opcjonalny krok `OnChange()`,
z którego korzysta `CancelOrder`, żeby zlecić zwrot środków za opłacone zamówienie.
Klasy `PayOrder`, `ShipOrder` i `CancelOrder` podają tylko to, co jest u nich inne.

## Dlaczego właśnie ten wzorzec

Wzorzec stosujemy w obsłudze zamówień, czyli w operacjach opłacenia, wysłania i anulowania zamówienia.
Wybraliśmy Template Method, bo każda zmiana statusu ma te same kroki w tej samej kolejności.
Dzięki temu żadna operacja nie pominie sprawdzenia statusu ani wysłania e-maila,
a nową zmianę statusu (np. na „Dostarczone”) dodajemy jako jedną małą klasę
i nową wartość w `OrderStatus`.

## Demo

```bash
dotnet run --project src
```