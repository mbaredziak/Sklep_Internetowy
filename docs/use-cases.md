# Przypadki użycia
## Złóż zamówienie

- **Aktor główny:** Klient (Gość najpierw się rejestruje lub loguje)
- **Cel:** Zakup produktów z koszyka
- **Warunki wstępne:** Koszyk zawiera co najmniej jeden produkt; użytkownik jest zalogowany
- **Scenariusz główny:**
  1. Klient otwiera koszyk i przechodzi do zamówienia.
  2. System wyświetla podsumowanie i prosi o dane dostawy.
  3. Klient zatwierdza dane.
  4. System tworzy zamówienie ze statusem „Oczekuje na płatność”.
  5. System przekierowuje do płatności (UC5).
  6. Po autoryzacji płatności system zmienia status na „Opłacone” i wysyła potwierdzenie.
- **Scenariusze alternatywne:**
  - 2a. Brak produktu w magazynie: system informuje klienta i blokuje zamówienie tej pozycji.
  - 5a. Płatność odrzucona: zamówienie pozostaje w statusie „Oczekuje na płatność”, a klient może ponowić próbę.
- **Warunki końcowe:** Zamówienie istnieje w systemie z aktualnym statusem.

## Zarządzaj produktami

- **Aktor główny:** Administrator
- **Cel:** Utrzymanie aktualnej oferty sklepu
- **Warunki wstępne:** Administrator jest zalogowany z uprawnieniami administracyjnymi
- **Scenariusz główny:**
  1. Administrator wybiera produkt lub dodaje nowy.
  2. Wprowadza lub zmienia nazwę, opis, cenę, kategorię i stan magazynowy.
  3. System waliduje dane (np. cena > 0, wymagane pola).
  4. System zapisuje zmiany i pokazuje je w katalogu.
- **Scenariusze alternatywne:**
  - 3a. Dane niepoprawne: system wskazuje błędne pola i nie zapisuje zmian.
  - 4a. Usunięcie produktu: system oznacza go jako nieaktywny, jeśli występuje w zamówieniach.
- **Warunki końcowe:** Katalog odzwierciedla wprowadzone zmiany.
