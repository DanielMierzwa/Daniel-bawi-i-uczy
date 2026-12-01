# Konto, Logowanie i Rejestracja

## 1. LoginPage (Strona Logowania)
### Opis
Strona umożliwia wprowadzenie nazwy użytkownika i hasła. Po pomyślnym uwierzytelnieniu użytkownik jest przekierowany na stronę główną.

### UI (LoginPage.xaml)
*   Logo aplikacji ("DBiU").
*   Pola: `Entry` dla nazwy użytkownika, `Entry` (ukryty tekst) dla hasła.
*   Przyciski: "Zaloguj się", "Zarejestruj się", "Wróć".

### Logika (LoginPageViewModel.cs)
*   **Wstrzykiwanie zależności:** `AuthService` (weryfikacja hasła), `IDbContextFactory` (dostęp do bazy).
*   **`LoginCommand`:**
    1.  Walidacja pól.
    2.  Pobranie użytkownika z bazy po loginie.
    3.  Weryfikacja hasła przez `AuthService.VerifyPassword()` (porównanie hashy).
    4.  Zapis tokena w `SecureStorage`.
    5.  Nawigacja do `MainPage`.

## 2. RegisterPage (Strona Rejestracji)
### Opis
Pozwala na utworzenie nowego konta użytkownika.

### Walidacja (RegisterPageViewModel.cs)
1.  Sprawdzenie niepustych pól.
2.  Minimalna długość hasła: 6 znaków.
3.  Spójność haseł (hasło i powtórzenie).
4.  Sprawdzenie unikalności loginu w bazie.

### Proces
1.  Hasło jest szyfrowane przez `AuthService.HashPassword()` (PBKDF2 + Sól).
2.  Zapis nowego użytkownika w bazie (`SaveChangesAsync`).
3.  Przekierowanie do `LoginPage`.

## 3. AccountPage (Profil Użytkownika)
### Opis
Wyświetlanie i edycja danych profilowych oraz statystyk nauki.

### UI (AccountPage.xaml)
*   Placeholder na zdjęcie profilowe.
*   Pola: Nazwa, E-mail, Hasło (tryb edycji/tylko do odczytu).
*   Sekcja statystyk (obecnie statyczna).
*   Przycisk "Edytuj/Zapisz".

### Logika (AccountPageViewModel.cs)
*   **`OnEditCommand`:** Przełącza stan `IsEditing`, zmienia tekst przycisku i wyświetla alert informacyjny.
*   Zapis do bazy danych jest obecnie oznaczony jako `TODO`.

## 4. Bezpieczeństwo (AuthService)
*   **Hashowanie:** PBKDF2 z SHA256, 100 000 iteracji, losowa sól (16 bajtów).
*   **Format zapisu:** `Iteracje.Sól.Hash`.
*   **Weryfikacja:** Porównanie hashy metodą `FixedTimeEquals` (ochrona przed atakami czasowymi).