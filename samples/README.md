# Mintaprojektek

A jegyzet vezetett feladatainak kész appjai, magyarázó megjegyzésekkel. Ahol egy app több feladaton át épül, ott az utolsó feladat utáni állapot van itt. A gyakorló feladatok megoldása nincs köztük.

| Projekt | Feladat | Mit mutat? |
|---|---|---|
| [`Ch01/Hello`](Ch01/Hello) | 1.4 | az első saját képernyő |
| [`Ch02/Counter`](Ch02/Counter) | 2.2 | gomb, felirat, eseménykezelő |
| [`Ch02/Greeter`](Ch02/Greeter) | 2.3 | beviteli mező, felugró üzenet |
| [`Ch02/Tip`](Ch02/Tip) | 2.4 | csúszka, számmá alakítás |
| [`Ch02/PizzaOrder`](Ch02/PizzaOrder) | 2.5 | választólista, kapcsoló, léptető |
| [`Ch02/RockPaperScissors`](Ch02/RockPaperScissors) | 2.6 | szín és láthatóság átírása kódból, véletlen szám |
| [`Ch03/BusinessCard`](Ch03/BusinessCard) | 3.1 | egymásba ágyazott tárolók, kép, keret |
| [`Ch03/Login`](Ch03/Login) | 3.2 | űrlap `Grid` elrendezéssel |
| [`Ch03/Calculator`](Ch03/Calculator) | 3.3 | csillagos rács, közös eseménykezelő |
| [`Ch03/Registration`](Ch03/Registration) | 3.4 | görgethető űrlap, ellenőrzés |
| [`Ch03/Styled`](Ch03/Styled) | 3.5 | stílusok, világos és sötét téma |
| [`Ch04/ShoppingList`](Ch04/ShoppingList) | 4.1, 4.5 | változó lista, mentés fájlba |
| [`Ch04/MenuCard`](Ch04/MenuCard) | 4.2–4.4 | lista saját sablonnal, CSV beolvasása, keresés |
| [`Ch05/FontPreview`](Ch05/FontPreview) | 5.1 | adatkötés két vezérlő között |
| [`Ch05/FuelCost`](Ch05/FuelCost) | 5.2 | kézzel írt ViewModel, `INotifyPropertyChanged` |
| [`Ch05/CounterMvvm`](Ch05/CounterMvvm) | 5.3 | parancs (`Command`) |
| [`Ch05/Todo`](Ch05/Todo) | 5.4 | Model, View és ViewModel együtt |
| [`Ch06/MovieShelf`](Ch06/MovieShelf) | 6.1–6.4 | fülek, navigáció, közös adattár, űrlap |
| [`Ch07/SlowButton`](Ch07/SlowButton) | 7.1 | `async` és `await` |
| [`Ch07/Weather`](Ch07/Weather) | 7.2–7.4 | JSON egy nyilvános API-ról, hibakezelés, mentett adat |
| [`Ch07/Trails`](Ch07/Trails) | 7.5 | saját Web API hívása, adat küldése |
| [`Ch07/TrailsApi`](Ch07/TrailsApi) | 7.5 | a `Trails` app szervere (ASP.NET Core Web API, `http://localhost:5080`) |
| [`Ch09/TripPlanner`](Ch09/TripPlanner) | 9.1–9.5 | a záróprojekt: MVVM, CommunityToolkit.Mvvm, dependency injection, két platform |

## Futtatás

Kell hozzá a Visual Studio 2026 a *.NET Multi-platform App UI development* workloaddal és egy Android emulátor (1.1 és 1.2 feladat). Nyisd meg a projekt mappájában a `.csproj` fájlt, válaszd ki az emulátort vagy a *Windows Machine* célt, és indítsd el. A projektek Androidra és Windowsra készültek: az iOS- és macOS-rész kimaradt belőlük.

A `Trails` apphoz előbb indítsd el a `TrailsApi` projektet egy másik ablakban, a `http` profillal.

A `Platforms`, a `Resources` és a `Properties` mappa, valamint a `MauiProgram.cs`, az `App.xaml` és az `AppShell.xaml` a .NET MAUI projektsablonjából származik; amelyik eltér tőle, abban megjegyzés mutatja, miért.
