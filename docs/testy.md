# Testy i dokumentacja kodu (etap 3)

## Uruchomienie testów

```bash
dotnet test
```

Testy są w projekcie `tests/SklepInternetowy.Tests` (xUnit). Każdy test ma budowę
**arrange–act–assert** (przygotowanie, wykonanie, sprawdzenie), a nazwa mówi, co testujemy
i czego oczekujemy: `Metoda_Sytuacja_OczekiwanyWynik`.

## Co jest testowane

| Plik z testami | Co sprawdza | Rodzaj |
|---|---|---|
| `PayOrderTests`, `ShipOrderTests`, `CancelOrderTests`, `OrderLifecycleTests`, `OrderTests`, `ConsoleNotifierTests` | Wzorzec Template Method z etapu 2: zmiana statusu, wysyłka e-maila, zwrot środków, zakazane przejścia (podwójna płatność, wysyłka nieopłaconego, podwójne anulowanie) | jednostkowe |
| `ProductTests` | Walidacja produktu (cena > 0, stan >= 0) i rezerwacja stanu magazynowego | jednostkowe, TDD |
| `CartTests`, `CartModificationTests` | Koszyk (US-06): dodawanie, suma, zmiana ilości, usuwanie, limit stanu magazynowego | jednostkowe, TDD |
| `CheckoutServiceTests` | Składanie zamówienia (US-07): status „Oczekuje na płatność”, rezerwacja towaru „wszystko albo nic”, ponowne sprawdzenie dostępności | jednostkowe, TDD |
| `Functional/PlaceOrderScenarioTests` | Przypadek użycia „Złóż zamówienie” z `docs/use-cases.md`: scenariusz główny oraz alternatywy 2a (brak produktu) i 5a (płatność odrzucona) | funkcjonalne |

## Jak działa TDD w tym repozytorium

Koszyk (`Cart`), produkt (`Product`) i składanie zamówienia (`CheckoutService`) powstały metodą TDD.
W historii commitów każda funkcjonalność ma ten sam rytm:

1. `test(...)`: testy napisane przed kodem, pokazujące czerwony wynik (red). Klasy są wtedy tylko
   szkieletami, które rzucają `NotImplementedException`.
2. `feat(...)`: najprostszy kod, który sprawia, że testy przechodzą (green).
3. `refactor(...)`: porządkowanie kodu bez zmiany zachowania, testy nadal zielone.

Historię można obejrzeć poleceniem `git log --oneline`.

## Dokumentacja kodu

Publiczne klasy i metody w `src/` mają komentarze `///` (XML). Dokumentacja w `docs/api/`
jest z nich generowana, więc nie edytuje się jej ręcznie:

```bash
dotnet build src
python3 tools/generate-docs.py
```

Spis wszystkich klas: [`docs/api/README.md`](api/README.md).
