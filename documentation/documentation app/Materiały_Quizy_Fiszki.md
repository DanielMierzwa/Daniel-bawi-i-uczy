# Materiały Edukacyjne (Quizy i Fiszki)

## 1. Struktura Modeli (Models)
### AbstractMaterial
Bazowa klasa dla wszystkich materiałów.
*   Właściwości: `Id`, `IsPublic`, `CreatorLogin`, `Title`, `CreationData`, `CategoriesId`.

### QuizMaterial
Dziedziczy po `AbstractMaterial`.
*   Zawartość: Lista `Question`.
*   Metody: `AddQuestion`, `RemoveQuestion`.

### Question
*   Właściwości: `Quest` (treść), `Answers` (tablic odpowiedzi), `GoodAnswerIndex` (indeks poprawnej).

### FlashcardsMaterial
Dziedziczy po `AbstractMaterial`.
*   Zawartość: Lista `Flashcard`.
*   Logika powtórek: `GetNextFlashcard()` (zarządzanie kolejką powtórek), `ReturnFlashcard()`.

### Flashcard
*   Właściwości: `Front` (przód), `Back` (tył).
*   Metoda: `Copy()` (tworzenie kopii dla powtórek).

## 2. Edytor Quizu (QuizEditor)
### Pliki
*   `Views/QuizEditorPage.xaml`
*   `ViewModels/QuizEditorViewModel.cs`

### Funkcjonalność
Tworzenie pytań wielokrotnego wyboru (do 4 odpowiedzi).

### UI
*   Nawigacja między pytaniami (strzałki, licznik).
*   Formularz: Treść pytania, lista odpowiedzi z checkboxami (oznaczanie poprawnej).
*   Akcje: Dodaj/Usuń pytanie, Dodaj/Usuń odpowiedź.

### Logika
*   Synchronizacja widoku z listą `questions` poprzez metody `Commit()` i `Show()`.
*   **`SaveCommand`:** Walidacja, serializacja pytań do JSON, przekierowanie do `MaterialSavePage`.

## 3. Edytor Fiszek (FlashcardEditor)
### Pliki
*   `Views/FlashcardEditorPage.xaml`
*   `ViewModels/FlashcardEditorViewModel.cs`

### Funkcjonalność
Tworzenie kart "przód-tył".

### UI
*   Nawigacja między kartami (strzałki, licznik).
*   Formularz: Dwa pola `Entry` (Front, Back).
*   Akcje: Dodaj/Usuń kartę.

### Logika
*   Automatyczna aktualizacja listy `Flashcards` przy zmianie tekstu w polach (partial methods `OnFrontValueChanged`).
*   **`SaveCardsCommand`:** Walidacja, serializacja do JSON, przekierowanie do `MaterialSavePage`.

## 4. Zapis Materiału (MaterialSave)
### Pliki
*   `Views/MaterialSavePage.xaml`
*   `ViewModels/MaterialSaveViewModel.cs`

### Funkcjonalność
Ujednolicony ekran finalnego zapisu (tytuł, kategoria, opis) dla obu typów materiałów.

### Logika
*   **Odbieranie danych:** Deserializacja JSON z URL (pytania lub fiszki).
*   **`SaveCommand`:**
    1.  Walidacja tytułu i kategorii.
    2.  Tworzenie obiektu `QuizMaterial` lub `FlashcardsMaterial`.
    3.  Dodanie do głównej kolekcji `MainViewModel.Materials`.
    4.  Nawigacja do `MainPage`.

## 5. MyMaterialsPage
### Opis
Centrum zarządzania własnymi materiałami.
*   Obecnie widok szkieletowy z przyciskami szybkiego dostępu do edytorów (`EditflashcardCommand`, `EditquizCommand`).
*   Wyszukiwarka materiałów użytkownika.