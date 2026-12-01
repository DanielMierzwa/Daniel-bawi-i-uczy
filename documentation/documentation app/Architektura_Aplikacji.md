# Architektura Aplikacji Learning.App

## 1. Wstęp
**Learning.App** to wieloplatformowa aplikacja mobilna (cross-platform) stworzona przy użyciu **.NET MAUI** (Microsoft .NET Multi-platform App UI). Aplikacja służy do tworzenia, zarządzania i rozwiązywania materiałów edukacyjnych, takich jak quizy oraz fiszki.

## 2. Architektura
Aplikacja wykorzystuje wzorzec **MVVM** (Model-View-ViewModel):
*   **View (Widok):** Pliki `.xaml` definiujące interfejs użytkownika.
*   **ViewModel:** Logika prezentacji i obsługa zdarzeń, odpowiedzialna za aktualizację widoku.
*   **Model:** Struktury danych reprezentujące materiały (Quiz, Fiszki).
*   **Service:** Usługi pomocnicze, takie jak obsługa uwierzytelniania (`AuthService`).

## 3. Technologie
*   **Framework:** .NET 9.0 z .NET MAUI.
*   **Biblioteki:**
    *   `CommunityToolkit.Mvvm`: Ułatwienie implementacji wzorca MVVM (ObservableObject, RelayCommands).
    *   `Microsoft.EntityFrameworkCore`: ORM do pracy z danymi (SQLite).
*   **Nawigacja:** Shell (wielopoziomowa nawigacja z dolnym menu).

## 4. Konfiguracja Startowa (MauiProgram)
Centrum konfiguracji aplikacji w pliku `MauiProgram.cs`:
1.  **Tworzenie Buildera:** Inicjalizacja środowiska MAUI.
2.  **Fonty:** Rejestracja czcionek `OpenSans-Regular` i `OpenSans-Semibold`.
3.  **Baza Danych:** Rejestracja fabryki kontekstu EF Core (`LearningDbContext`) do pracy z SQLite.
4.  **Dependency Injection (DI):** Rejestracja wszystkich `ViewModel` i `Views` jako **Singleton**.
5.  **Inicjalizacja Bazy:** Po zbudowaniu aplikacji wywoływane jest `db.Database.EnsureCreated()`, co automatycznie tworzy strukturę tabel w bazie SQLite.

## 5. System Stylovania (Styles)
*   **Colors.xaml:** Zdefiniowanie palety kolorów z wsparciem dla trybu jasnego i ciemnego (`AppThemeBinding`).
*   **Styles.xaml:** Globalne style dla kontrolek (Button, Entry, Label, Border) zapewniające spójny wygląd aplikacji.

## 6. Nawigacja (AppShell)
Struktura aplikacji oparta na komponencie `Shell`:
*   **Zakładki główne:** Home, Moje Materiały, Konto.
*   **Strony podrzędne:** Edytory, Logowanie, Zapisywanie (dostępne przez nawigację programową).