# Daniel bawi i uczy

**Daniel bawi i uczy** to aplikacja wspierająca naukę, która pozwala zamieniać nagrania głosowe w notatki, tworzyć quizy i fiszki oraz śledzić swoje postępy w nauce.

Projekt ma na celu stworzenie **prostej, taniej i wygodnej aplikacji edukacyjnej**, która pomaga uczniom i studentom efektywniej przyswajać materiał.

---

## Funkcjonalności

### Notatki

Aplikacja umożliwia tworzenie notatek, z możliwością nagrań głosowych, np. z dyktafonu.

* przetwarzanie nagrania na tekst,
* automatyczne tworzenie notatki,
* edytor WYSIWYG notatek
* zapis notatek co w formacie `.md`.

### Quizy i fiszki

Użytkownik może tworzyć materiały pomagające w nauce:

* quizy,
* fiszki,
* własne zestawy materiałów,
* przypisywanie materiałów do kategorii/przedmiotów.

Materiały mogą być:

* **prywatne** – dostępne tylko dla użytkownika,
* **publiczne** – dostępne dla innych użytkowników.

### Statystyki nauki

Aplikacja pozwala śledzić postępy użytkownika poprzez statystyki, np.:

* czas poświęcony na naukę,
* liczbę rozwiązanych quizów,
* liczbę powtórzonych fiszek,
* skuteczność odpowiedzi,
* postęp w poszczególnych przedmiotach.

### Osiągnięcia

Za aktywność użytkownik może zdobywać osiągnięcia, np.:

* pierwsza ukończona sesja nauki,
* rozwiązanie określonej liczby quizów,
* regularne powtórki,
* osiągnięcie określonego wyniku,
* seria dni nauki.

---

## Przedmioty i kategorie

Materiały mogą być organizowane według kategorii lub przedmiotów szkolnych, np.:

* Matematyka
* Fizyka
* Chemia
* Język polski
* Język angielski
* Historia
* Informatyka

Dzięki temu użytkownik może łatwo znaleźć materiały dotyczące konkretnego przedmiotu.

---

## Cel projektu

Głównym założeniem projektu jest stworzenie aplikacji, która będzie:

* **prosta w obsłudze**,
* **przydatna w codziennej nauce**,
* **tania w utrzymaniu**,
* dostępna dla szerokiego grona użytkowników,
* motywowała do regularnej nauki.

---

## Podział ról

| Osoba      | Odpowiedzialność                                                                                          |
| ---------- | --------------------------------------------------------------------------------------------------------- |
| **Grześ**  | UI / XAML – wszyscy dbają o działanie XAML, a Grześ odpowiada za wygląd i estetykę interfejsu             |
| **Filip**  | Dokumentacja – format dokumentacji, diagramy, dokumentacja ogólna oraz pilnowanie dokumentowania projektu |
| **Alicja** | Programista                                                                                                      |
| **Daniel** | Tworzenie tasków, organizacja pracy i pilnowanie postępów zespołu                                         |
| **Karol**  | Programista, Prezenter                                                                                     |

### Współpraca

Podział ról nie oznacza, że każda osoba pracuje wyłącznie nad swoim obszarem. Członkowie zespołu współpracują przy implementacji funkcjonalności i wzajemnie pomagają sobie przy realizacji zadań.

## Wymagania i uruchomienie

### Wymagania

- Windows 10 lub Windows 11.
- .NET 9 SDK.
- Workload .NET MAUI dla .NET 9. Zainstalujesz go poleceniem `dotnet workload install maui` albo przez Visual Studio Installer, wybierając **Programowanie aplikacji wieloplatformowych .NET MAUI**.
- Dostęp do internetu przy pierwszym pobieraniu zależności NuGet.

Projekt jest obecnie skonfigurowany dla aplikacji desktopowej Windows (`net9.0-windows10.0.19041.0`). Uruchomienie na Androidzie lub iOS nie jest skonfigurowane.

### Uruchomienie z PowerShella

Sklonuj repozytorium i przejdź do katalogu rozwiązania:

```powershell
git clone https://github.com/DanielMierzwa/Daniel-bawi-i-uczy.git
cd Daniel-bawi-i-uczy/Learning/Learning
```
Zainstaluj workload MAUI, przywróć zależności i uruchom aplikację:

```PowerShell
dotnet workload install maui
dotnet restore .\Learning.sln
dotnet run --project .\Learning.App\Learning.App.csproj --framework net9.0-windows10.0.19041.0
```
### Uruchomienie w Visual Studio
1. Otwórz `Learning/Learning/Learning.sln` w Visual Studio 2022 z zainstalowanym workloadem .NET MAUI.
2. Ustaw `Learning.App` jako projekt startowy.
3. Wybierz profil `Windows Machine`.                    
4. Kliknij Start lub naciśnij F5.
### Baza danych
Aplikacja korzysta z SQLite — nie wymaga osobnego serwera ani ręcznego tworzenia bazy. Przy pierwszym uruchomieniu plik learningDb.db3 tworzony jest automatycznie w katalogu danych aplikacji użytkownika (%LOCALAPPDATA% w Windows).
