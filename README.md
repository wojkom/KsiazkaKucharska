# Książka Kucharska

Aplikacja webowa do zarządzania przepisami kulinarnymi, zbudowana w architekturze ASP.NET Core MVC.

## Struktura projektu

Solucja składa się z dwóch głównych projektów:

### KsiazkaKucharska.Model

Projekt biblioteki klas zawierający model domenowy aplikacji. Definiuje struktury danych reprezentujące przepisy kulinarne i powiązane encje.

#### Główne klasy:

- **`Encja`** - abstrakcyjna klasa bazowa dla wszystkich encji w systemie
  - `Id` - unikalny identyfikator
  - `MomentUtworzenia` - data i czas utworzenia rekordu
  - `MomentModyfikacji` - data i czas ostatniej modyfikacji

- **`Przepis`** - główna klasa reprezentująca przepis kulinarny
  - `Tytul` - nazwa przepisu
  - `Opis` - szczegółowy opis przepisu
  - `Kategoria` - kategoria kuchni/typu dania
  - `PoziomTrudnosci` - poziom trudności przygotowania
  - `CzasPrzygotowaniaMin` - czas przygotowania w minutach
  - `LiczbaPorcji` - liczba porcji
  - `Skladniki` - lista składników potrzebnych do przepisu
  - `Instrukcje` - lista kroków do wykonania
  - `Autor` - autor przepisu

- **`Skladnik`** - reprezentuje pojedynczy składnik w przepisie
  - `Nazwa` - nazwa składnika
  - `Ilosc` - ilość składnika
  - `Jednostka` - jednostka miary (np. gram, sztuka, łyżka)

- **`Instrukcja`** - reprezentuje pojedynczy krok w przepisie
  - `Kolejnosc` - numer kroku
  - `Tresc` - treść instrukcji

- **`PoziomTrudnosci`** - enum definiujący poziomy trudności
  - `Latwy`
  - `Sredni`
  - `Trudny`

**Technologia:** .NET 9.0

---

### KsiazkaKucharska.ViewController

Projekt aplikacji webowej ASP.NET Core MVC odpowiedzialny za warstwę prezentacji i logikę kontrolerów.

#### Struktura:

**Controllers:**
- `HomeController` - główny kontroler aplikacji obsługujący strony startowe
  - `Index()` - strona główna
  - `Privacy()` - strona polityki prywatności
  - `Error()` - strona obsługi błędów

**Views:**
- `Home/Index.cshtml` - widok strony głównej
- `Home/Privacy.cshtml` - widok polityki prywatności
- `Shared/_Layout.cshtml` - wspólny szablon layoutu
- `Shared/Error.cshtml` - widok błędu

**wwwroot:**
- Statyczne pliki CSS, JavaScript i biblioteki (Bootstrap, jQuery)

**Konfiguracja:**
- `Program.cs` - punkt wejścia aplikacji, konfiguracja middleware i serwisów
- `appsettings.json` / `appsettings.Development.json` - pliki konfiguracyjne

**Technologia:** ASP.NET Core 9.0 MVC

---

## Wymagania

- .NET 9.0 SDK
- Środowisko zgodne z ASP.NET Core (Windows, Linux, macOS)

## Uruchomienie

```bash
dotnet build
dotnet run --project KsiazkaKucharska.ViewController
```

Aplikacja będzie dostępna domyślnie pod adresem `https://localhost` (port zostanie wyświetlony w konsoli).

## Status projektu

Projekt znajduje się w fazie wstępnego szkieletu. Zaimplementowano podstawowy model danych oraz strukturę aplikacji MVC.
