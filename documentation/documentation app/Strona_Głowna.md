# Strona Główna (MainPage)

## 1. Opis Funkcjonalny
Strona główna jest punktem startowym aplikacji po zalogowaniu (lub widokiem dla gości). Jest to centralny węzeł nawigacji i prezentacji materiałów.

## 2. Struktura UI (MainPage.xaml)
Interfejs podzielony na cztery główne strefy:
1.  **Nagłówek (Header):** Logo aplikacji oraz napis "Daniel bawi i uczy".
2.  **Pasek Nawigacji:**
    *   Zależny od statusu logowania (sterowany przez `MainViewModel`).
    *   Gość: "Utwórz Konto", "Zaloguj się".
    *   Zalogowany: "Twoje materiały", "Konto".
3.  **Wyszukiwarka:** Pole `SearchBar` do filtrowania materiałów (obecnie jako placeholder).
4.  **Lista Materiałów:**
    *   Sekcja "Materiały ogólnodostępne".
    *   Używa komponentu `CollectionView` z `GridItemsLayout`.
    *   Elementy listy: Border z tytułem materiału i nazwą twórcy.

## 3. Logika (MainViewModel.cs)
Klasa zarządza stanem widoczności elementów UI oraz danymi.

### Właściwości Obserwowalne
*   `MaterialsVisible`: Kontroluje widoczność sekcji logowania/zalogowania.
*   `UtworzKontoVisible`: Czy widzieć przycisk rejestracji.
*   `KontoVisible`: Czy widzieć przycisk profilu.
*   `Materials`: Kolekcja (`ObservableCollection<AbstractMaterial>`) materiałów.

### Metody
*   **`LoadToken()`**: Wywoływana przy pojawieniu się strony (`OnAppearing`). Sprawdza istnienie tokenu w `AuthService` i przełącza widok między trybem "gość" a "zalogowany".
*   **Komendy Nawigacyjne:** `MyMaterialsCommand`, `AccountCommand`, `RegisterCommand`, `LogujCommand`.

## 4. Dane Testowe
W konstruktorze `MainViewModel` dodawane są przykładowe materiały (`QuizMaterial`, `FlashcardsMaterial`), aby wypełnić listę w fazie rozwoju.