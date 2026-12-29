# .NET MAUI: WinFormsból mobilra

<!-- pdf-cover-begin -->
<!-- pdf-only
<div class="cover-school">
<img src="img/school-logo.png" alt="logó">
<p>Nógrád Megyei Szakképzési Centrum<br><strong><a href="https://szentgyorgyi-nmszc.hu/">Szent-Györgyi Albert Technikum</a></strong></p>
</div>
<p class="cover-title">.NET MAUI: WinFormsból mobilra</p>
<p class="cover-sub">Jegyzet és feladatgyűjtemény mobilalkalmazás-fejlesztéshez</p>
-->

<div class="credits">

Összeállította: [Juhász Zoltán](https://www.linkedin.com/in/juhaszzoltan/)

Licenc: [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/deed.hu)

</div>

<!-- pdf-only
<p class="cover-year">2026</p>
-->
<!-- pdf-cover-end -->

## A jegyzetről: célok és elvek

**Mi a cél?** Aki végigdolgozza, el tud készíteni egy több képernyős Android-alkalmazást C# nyelven: felületet épít, listát jelenít meg, képernyők között navigál, adatot kér le az internetről, és a kész appot telepíthető fájlként (APK) adja át. Ugyanez a kód a végén Windowson is elindul. Ennyi kell a vizsgaremek mobil klienséhez is.

**Mire épít?** Arra, amit már tudsz: C# osztályok, listák, LINQ, és a Windows Forms alapjai (`Form`, `Button`, `Label`, `TextBox`, `ListBox`, eseménykezelő). Mobilfejlesztési és XML-ismeret nem kell hozzá, mindkettő itt kezdődik az elejéről.

**Mi az a .NET MAUI?** A .NET MAUI (Multi-platform App UI) a Microsoft keretrendszere (framework), amellyel egyetlen C# projektből Android-, iOS-, Windows- és macOS-alkalmazás készül. A jegyzet az Androidra és a Windowsra figyel: az iOS-hez Mac kellene.

**A WinForms a kapaszkodó.** Minden új fogalom mellett ott áll, mi volt a megfelelője WinFormsban. Az ilyen részeket így jelöljük:

> **WinFormsban:** a szövegmező neve `TextBox` volt, itt `Entry`.

Az A függelék az összes megfeleltetést egy táblázatban adja.

**Hogyan épül fel?**

- A 01–04. fejezet úgy dolgozik, ahogy WinFormsban megszoktad: a vezérlőnek neve van, az eseménykezelő átírja a tulajdonságait. Ha a WinForms-alapok megkoptak, az sem baj: amire építünk, azt a jegyzet röviden újra elmondja. Ami új: a felületet nem egérrel rajzolod, hanem egy leírónyelven (XAML) írod meg.
- Az 05. fejezet mutatja meg az adatkötést (data binding): a felület magától követi az adatot.
- A 06–07. fejezet a több képernyő és az internet. Ezek újra eseménykezelőkkel dolgoznak, hogy egyszerre egy új dologra kelljen figyelned.
- A 08. fejezetben telepíthető APK készül.
- A 09. fejezet egy teljes alkalmazás, amely Androidon és Windowson is fut, és úgy épül fel, ahogy a szakmában szokás: ViewModelekkel, a CommunityToolkit.Mvvm csomaggal és dependency injectionnel.
- Ahol a jegyzet szokást vagy eszközt vált, ott az **„Eddig így volt, innentől így lesz”** rész megmutatja a régit és az újat egymás mellett, és megmondja, miért éri meg váltani.
- Minden feladat **egy-két új elemet** hoz, minden más már ismert. A feladatok hétköznapi helyzetekről szólnak, matematika alig van bennük.

**Miért van itt kód, ha a WinForms-gyűjteményben nem volt?** WinFormsban a felületet a tervező (Designer) rajzolta meg helyetted. MAUI-ban nincs tervező: a felület leírását te gépeled be. Ezért a vezetett feladatokban a felület XAML-kódja végig szerepel, a C# kódból pedig az, ami új. A hosszabb oldalak két-három darabban következnek, magyarázattal; a darabok egymás után, ugyanabba a fájlba kerülnek. A fejezetek végén a **Gyakorló feladatok** már kód nélkül állnak.

**Milyen eszközökkel?** Visual Studio 2026, .NET 10, Android emulátor. A 01–08. fejezethez külön telepítendő csomag (NuGet package) nem kell; a 09. fejezet egyet használ, a CommunityToolkit.Mvvm csomagot.

**Hol van a teljes kód?** Minden vezetett feladat kész appja ott van a repó [`samples`](samples) mappájában: megnyitható, futtatható projekt, magyarázó megjegyzésekkel. A feladatok végén az **„A teljes kód”** sor mutat rá, fájlnévvel és sorszámmal. Előbb a saját appodat írd meg a jegyzet alapján, és akkor nyisd meg a mintát, ha elakadtál, vagy ha kész vagy, és össze akarod hasonlítani a kettőt. A gyakorló feladatokhoz nincs kész megoldás.

**Honnan töltheted le a fájlokat?** A jegyzet [kiadási oldaláról](https://github.com/JuhaszZoltan/DotNetMaui2026/releases/latest): a PDF mellett két zip fájl van. A `DotNetMauiFiles2026ByJZ` kezdetűben a `data` mappa van, a 4.3 és a 9.2 feladat adatfájljaival; a `DotNetMauiSamples2026ByJZ` kezdetűben a `samples` mappa.

**Elnevezés, tiszta kód.** Beszédes, angol nevek; a felületen megjelenő szöveg magyar. A vezérlők neve a Microsoft mai szokását követi: a típus a név végén áll, kiírva (`saveButton`, `resultLabel`), az eseménykezelőké `On` szóval kezdődik (`OnSaveClicked`). Ez más, mint amit Windows Formsban megszoktál (`btnSave`, `btnSave_Click`); a váltás okát a 02. fejezet „Eddig így volt, innentől így lesz” része mondja el. Sorszámozott név (`button1`, `label2`) nincs.

**Felkészítés a tesztelésre.** Minden feladat végén az **Ellenőrizd** táblázat tesztesetek (test case) listája: mit csinálsz, és mi az elvárt eredmény (expected result).

<!-- pdf-page-break -->

## Fejezetek

| Fejezet | Téma | Állapot |
|---|---|---|
| 01 | Környezet és az első app | lektorálásra vár |
| 02 | XAML: a felület leírása | lektorálásra vár |
| 03 | Elrendezés | lektorálásra vár |
| 04 | Listák és adatok | lektorálásra vár |
| 05 | Data binding | lektorálásra vár |
| 06 | Több képernyő | lektorálásra vár |
| 07 | Hálózat: HTTP és JSON | lektorálásra vár |
| 08 | Kiadás: az APK | lektorálásra vár |
| 09 | Záróprojekt: egy kódbázis, két platform | lektorálásra vár |
| A | Függelék: WinFormsból MAUI-ba | lektorálásra vár |
| B | Függelék: ha valami nem megy | lektorálásra vár |
| C | Függelék: kitekintés, így csinálják az iparban | lektorálásra vár |

## Hogyan használd?

Minden feladat **egy-két új dolgot** hoz. Ezeket az **„Új elem”** dobozban találod rövid magyarázattal és egy kis kódmintával. Ha előrébb jársz, mint az óra, olvasd el a dobozt, és már haladhatsz is.

Egy feladat felépítése:

1. **Cél**: mit tud majd az app.
2. **UI-vázlat**: így néz ki a képernyő. A vázlat nem pontos kép: azt mutatja, mi hol van.
3. **Új elem**: amit ebben a feladatban tanulsz.
4. **Felület**: a képernyő XAML-kódja. Gépeld be, ne másold: a szerkesztő kiegészíti, amit elkezdesz, és közben megjegyzed.
5. **Működés**: lépésről lépésre, mit csináljon a kód.
6. **A teljes kód**: hivatkozás a kész projektre a `samples` mappában.
7. **Ellenőrizd**: próbáld ki ezeket az eseteket. Ha mind jól működik, kész vagy.
8. **Továbbfejlesztési lehetőségek**: ötletek az app bővítésére, ha maradt időd.

### A UI-vázlatok jelölései

**UI-vázlat:**

<p class="figure"><img src="img/ui_legend.svg" alt="A UI-vázlatok jelölései" width="201"></p>

A szaggatott keretes, dőlt betűs szöveg azt jelzi, hogy a tartalmat a program írja át futás közben. A szürke, dőlt betűs szöveg a beviteli mezőben csak segítség a felhasználónak (placeholder): eltűnik, amint gépelni kezd.

A feladatokban szereplő nevek és adatok kitaláltak, és csak példák: a saját appodban nyugodtan használj másokat.

---

# 01 – Környezet és az első app

| | |
|---|---|
| **Témakör** | a .NET MAUI telepítése; Android emulátor; új projekt; futtatás emulátoron és Windowson; a projekt fájljai; XAML Hot Reload |
| **Előfeltétel** | Visual Studio használata; Windows Forms projekt létrehozása és futtatása |
| **Becsült idő** | 3–4 tanóra (a letöltések miatt az első óra nagy része várakozás) |

Egy telefonos app ugyanúgy C# program, mint egy WinForms-alkalmazás, csak nem a te gépeden fut, hanem egy telefonon. Fejlesztés közben a telefont egy program helyettesíti: az emulátor (emulator), amely egy teljes Android-telefont futtat egy ablakban. Ebben a fejezetben előkészíted a gépedet, elindítod az első appot, és megnézed, miből áll egy MAUI-projekt.

---

## 1.1 Telepítés

**Cél:** a gépeden a Visual Studio tud MAUI-projektet létrehozni, és van egy működő Android emulátorod.

> **Új elem: workload, Android SDK, emulátor**
>
> - A Visual Studio a ritkábban használt képességeit csomagokban telepíti: ezek a **workloadok**. A MAUI-hoz a **.NET Multi-platform App UI development** nevű workload kell.
> - Az **Android SDK** (Software Development Kit) az Android fejlesztőkészlete: ebben vannak azok az eszközök, amelyek a lefordított kódból Android-alkalmazást csomagolnak. A Visual Studio maga tölti le, amikor először szükség van rá.
> - Az **emulátor** egy virtuális telefon. Egy-egy beállított virtuális készülék neve **AVD** (Android Virtual Device): van képernyőmérete, Android-verziója, tárhelye. Amit az AVD-re telepítesz, az a következő indításkor is ott lesz, mint egy igazi telefonon.
> - Az emulátor csak akkor használható sebességű, ha a processzor **hardveres gyorsítással** (hardware acceleration) futtatja. Windowson ehhez a *Windows Hypervisor Platform* nevű Windows-szolgáltatás kell.

**Működés:**

1. Indítsd el a **Visual Studio Installer** programot (Start menü), és a telepített Visual Studio mellett válaszd a **Modify** gombot.
2. A **Workloads** lapon pipáld be: **.NET Multi-platform App UI development**. Kattints a **Modify** gombra, és várd meg a telepítést. Ez több gigabájt, jó internet mellett is 10–20 perc.
3. Kapcsold be a hardveres gyorsítást: a Start menübe írd be: *Windows-szolgáltatások be- és kikapcsolása* (Turn Windows features on or off). Pipáld be a **Windows Hypervisor Platform** sort (ha van **Hyper-V** sor, azt is), majd indítsd újra a gépet.
4. Az Android SDK-t és az emulátort a Visual Studio az első futtatáskor telepíti: ez a következő feladat.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Visual Studio → *Create a new project*, a keresőbe: `maui` | megjelenik a **.NET MAUI App** sablon |
| parancssorba: `dotnet workload list` | a listában szerepel a `maui` vagy az `android` és a `maui-windows` sor |

> **Ha az iskolai gépen nem megy:** a workload telepítéséhez és a Windows-szolgáltatás bekapcsolásához rendszergazdai jog kell. Ha a tanteremben ez nincs meg, szólj az oktatódnak. A B függelék felsorolja a leggyakoribb telepítési hibákat.

---

## 1.2 Az első futtatás

**Cél:** létrehozod az első MAUI-projektet, és elindítod Windowson, majd az Android emulátoron.

> **Új elem: célplatform (target platform)**
>
> Egy WinForms-projekt csak Windowsra fordul. Egy MAUI-projekt több **célplatformra**: ugyanabból a kódból Android-app és Windows-app is készül. Azt, hogy éppen melyiket fordítod és futtatod, a Visual Studio eszköztárán, a zöld indítógomb melletti lenyíló listában választod ki:
>
> - **Windows Machine**: az app a saját gépeden indul el, ablakban. Másodpercek alatt elindul, ezért gyors próbára ez a legjobb.
> - **Android Emulators**: az app az emulátorban indul el. Lassabb, de ezt látja majd a felhasználó a telefonján.
>
> A jegyzet feladatait mindig próbáld ki az emulátoron is: a telefon képernyője keskeny, és ami Windowson elfér, az ott nem biztos.

**Működés:**

1. Visual Studio → **Create a new project** → a sablonok közül: **.NET MAUI App** → **Next**.
2. A projekt neve legyen `Hello`. A helye egy rövid útvonalú mappa legyen, ékezet és szóköz nélkül (például `C:\dev\maui`): az Android-eszközök a hosszú útvonalakat rosszul tűrik. → **Next**.
3. A **Framework** legyen **.NET 10.0** → **Create**. Várd meg, amíg a Visual Studio letölti a csomagokat (a bal alsó sarokban látod, mikor végzett).
4. Az indítógomb melletti listában válaszd a **Windows Machine** sort, és indítsd el (F5). Megjelenik egy ablak egy képpel és egy gombbal. Kattints a gombra néhányszor, aztán zárd be az ablakot.
5. Most válaszd az indítógomb listájában: **Android Emulators** → **Android Emulator**, és kattints az indítógombra. Első alkalommal a Visual Studio több lépésben letölti, ami kell:
   - az Android SDK licencét fogadd el (**Accept**), a Windows rendszergazdai kérdésére válaszolj igennel;
   - ha megjelenik az *Android SDK Platform is missing* ablak: **Install**;
   - a **New Device** ablakban hagyd meg az ajánlott készüléket (**Base Device**: egy Pixel telefon), az **OS** listában pedig válaszd az **API 36** sort, akkor is, ha a Visual Studio újabbat ajánl. Kattints a **Create** gombra. Ez letölti a virtuális telefon rendszerképét (system image), ami megint több gigabájt.
6. Ha a készülék létrejött, zárd be az **Android Device Manager** ablakot. Az indítógombon most már a készülék neve áll (például *Pixel 7 - API 36*). Kattints rá.
7. Elindul az emulátor (az első indítás 1–2 perc), a Visual Studio lefordítja az appot, telepíti a virtuális telefonra, és elindítja. Az első fordítás lassú, a többi már gyorsabb.

> **Miért API 36, ha van újabb is?** A .NET 10 az API 36-hoz készült, és a virtuális telefon rendszerképének megfelelő emulátorverzió is kell. A legújabb képhez (API 37) a Visual Studio telepítette emulátor régi lehet, és akkor a készülék nem jön létre: *system image is incomplete*. Az app ettől még az újabb telefonokon is fut.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Windows Machine, F5 | ablak nyílik, benne kép és a *Click me* gomb |
| emulátor, F5 | a virtuális telefonon ugyanaz az app jelenik meg |
| a gombra koppintasz háromszor | a gomb felirata: *Clicked 3 times* |
| leállítod a futást (Shift+F5), majd az emulátorban megnyitod az alkalmazások listáját | a `Hello` app ott van a telepített appok között, és a Visual Studio nélkül is elindul |

> **Az emulátort ne zárd be két futtatás között.** Az indítása a leglassabb lépés. Hagyd nyitva egész órán: a Visual Studio a következő F5-nél a már futó emulátorra telepít.

<!-- pdf-page-break -->

**Képernyőkép:** a sablonapp az emulátoron és Windowson. Ugyanaz a projekt, két külön ablakban; a Windows-ablak a rendszer sötét módját követi.

<p class="figure"><img class="shot" src="img/shot_first_app.png" alt="A sablonapp az emulátoron és Windowson" width="620"></p>

**Továbbfejlesztési lehetőségek:**

- Az emulátor ablaka melletti eszköztáron forgasd el a telefont. Mi történik az app felületével?
- Nyisd meg a **Tools → Android → Android Device Manager** ablakot. Itt látod a virtuális készülékeidet, és itt tudsz újat létrehozni, például egy táblagépet.

---

## 1.3 Mi van a projektben?

**Cél:** tudod, melyik fájl mire való, és melyik felel meg annak, amit a WinForms-projektből ismersz.

Nyisd meg a **Solution Explorer** ablakot. A projekt több fájlból áll, mint egy WinForms-projekt, de a legtöbbhöz sokáig nem kell hozzányúlnod.

| Fájl vagy mappa | Mire való? | WinFormsban ez volt |
|---|---|---|
| `MainPage.xaml` | a kezdőképernyő felületének leírása | `Form1.Designer.cs` (csak azt a tervező írta, ezt te írod) |
| `MainPage.xaml.cs` | a kezdőképernyő kódja: eseménykezelők, változók | `Form1.cs` |
| `AppShell.xaml` | az app váza: milyen képernyők vannak, hogyan lehet köztük váltani (06. fejezet) | nem volt megfelelője |
| `App.xaml`, `App.xaml.cs` | az egész appra érvényes beállítások, például a színek és a stílusok; itt jön létre az ablak | részben a `Program.cs` |
| `MauiProgram.cs` | az app indítása: itt áll össze az alkalmazás | `Program.cs` |
| `Resources` mappa | képek (`Images`), betűtípusok (`Fonts`), az ikon (`AppIcon`), az indítóképernyő (`Splash`), stílusok (`Styles`), egyéb fájlok (`Raw`) | `Resources.resx`, illetve a `data` mappa |
| `Platforms` mappa | platformonként egy mappa azzal a kevés kóddal és beállítással, ami csak ott érvényes (például `Platforms\Android\AndroidManifest.xml`) | nem volt megfelelője |
| `Hello.csproj` | a projekt beállításai: célplatformok, az app neve és verziója | `Form1`-es projekt `.csproj` fájlja |

> **Új elem: a képernyő két fájlja**
>
> WinFormsban egy ablak két fájlból állt: a `Form1.cs`-be te írtál, a `Form1.Designer.cs`-t a tervező írta. A kettő együtt adta ki a `Form1` osztályt, ezért állt mindkettőben a `partial class` kulcsszó.
>
> MAUI-ban ugyanez a helyzet, csak a felület leírása nem C# nyelvű:
>
> - a `MainPage.xaml` írja le, **mi van a képernyőn**: ez egy XAML-fájl;
> - a `MainPage.xaml.cs` írja le, **mi történjen**: ez a mögöttes kód, angolul **code-behind**.
>
> A kettőt a fordító egyetlen `MainPage` osztállyá gyúrja össze. A konstruktorban álló `InitializeComponent();` hívás építi fel a felületet a XAML alapján, pontosan úgy, mint WinFormsban.

> **WinFormsban:** egy ablak a `Form` osztályból származott. MAUI-ban egy képernyő neve **oldal** (page), és a `ContentPage` osztályból származik.

**Működés:**

1. Nyisd meg a `MainPage.xaml` fájlt. Keresd meg benne a `Text="Hello, World!"` részt. Ez a képernyő nagy betűs felirata.
2. Nyisd meg a `MainPage.xaml.cs` fájlt (a Solution Explorerben a `MainPage.xaml` előtti kis nyíllal nyitható le). Keresd meg az `OnCounterClicked` metódust: ez fut le, amikor a gombra koppintasz.
3. Nyisd meg a `Hello.csproj` fájlt (dupla kattintás a projekt nevén). Keresd meg a `<TargetFrameworks>` sorokat: itt áll, mely platformokra készül az app. Keresd meg az `<ApplicationTitle>` sort is: ez a név jelenik meg a telefonon az ikon alatt.

**Ellenőrizd:**

| Kérdés | Válasz |
|---|---|
| Melyik fájlban írnád át a képernyő feliratát? | `MainPage.xaml` |
| Melyik fájlban van a gomb eseménykezelője? | `MainPage.xaml.cs` |
| Hol állítható be az app neve? | a `.csproj` fájlban, `ApplicationTitle` |
| Hová tennél egy képet, amit az app megjelenít? | `Resources\Images` |

---

## 1.4 Saját kezdőképernyő

**Cél:** a sablon képernyője helyett a saját, kétsoros üdvözlőképernyőd jelenik meg.

**UI-vázlat:**

<p class="figure"><img src="img/ui_hello.svg" alt="Az első saját képernyő" width="201"></p>

> **Új elem: XAML Hot Reload**
>
> Amíg az app fut (F5), a XAML-fájl módosításai mentés után azonnal megjelennek a futó appban: nem kell leállítani és újrafordítani. Ennek a neve **XAML Hot Reload**. Így a felületet futás közben, élőben alakíthatod.
>
> A C# kód módosításához viszont legtöbbször újra kell indítani az appot.

**Felület:** töröld ki a `MainPage.xaml` teljes tartalmát, és írd be ezt. Hogy melyik sor mit jelent, azt a következő fejezet magyarázza el; most az a cél, hogy lásd: amit ide írsz, az jelenik meg a képernyőn.

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             x:Class="Hello.MainPage"
             Title="Első app">

    <VerticalStackLayout Padding="30" Spacing="20">

        <Label Text="Szia, MAUI!"
               FontSize="32"
               HorizontalOptions="Center" />

        <Label Text="Ez az első saját képernyőm."
               HorizontalOptions="Center" />

    </VerticalStackLayout>

</ContentPage>
```

**Működés:**

1. A `MainPage.xaml.cs` fájlból töröld ki a `count` változót és az `OnCounterClicked` metódust: a gombot kivettük, a kódja sem kell. Ennyi marad:

```csharp
namespace Hello;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }
}
```

2. Indítsd el az appot az emulátoron.
3. Futás közben írd át a XAML-ben az első `Label` szövegét a saját nevedre, és mentsd el a fájlt (Ctrl+S). Figyeld az emulátort.

**A teljes kód:** [`samples/Ch01/Hello`](samples/Ch01/Hello), benne: [`MainPage.xaml`](samples/Ch01/Hello/MainPage.xaml), [`MainPage.xaml.cs`](samples/Ch01/Hello/MainPage.xaml.cs).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| elindítod az appot | két felirat jelenik meg, vízszintesen középen |
| futás közben átírod a `FontSize` értékét 48-ra, és mentesz | a felirat újraindítás nélkül megnő |
| a `Text` értékéből kitörlöd a záró idézőjelet, és mentesz | a Visual Studio hibát jelez a XAML-ben; a futó app nem változik, amíg ki nem javítod |

**Továbbfejlesztési lehetőségek:**

- Adj az első `Label` elemnek színt: `TextColor="DarkGreen"`. Próbálj ki más színneveket is: a szerkesztő felajánlja őket.
- Vegyél fel egy harmadik `Label` elemet a mai dátummal (egyelőre kézzel beírva).

---

## Gyakorló feladatok

1. Hozz létre egy új MAUI-projektet `AboutMe` néven. A kezdőképernyőn négy felirat legyen egymás alatt: a neved, az osztályod, az iskolád és a kedvenc programozási nyelved. A neved legyen nagyobb betűs, mint a többi.
2. Hozz létre az Android Device Managerben egy második virtuális készüléket, egy táblagépet, és futtasd rajta az `AboutMe` appot. Miben más a kép, mint a telefonon?
3. Írd le a saját szavaiddal három mondatban, mi a különbség a *Windows Machine* és az *Android Emulator* célpont között, és mikor melyiket használnád.

> **Vizsgaremekhez**
>
> A vizsgaremek mobil kliense lehet natív alkalmazás: a .NET MAUI-val készült app annak számít. A környezet felállítását érdemes a csapat minden tagjának a saját gépén megcsinálnia, mert a letöltések miatt az első nap ezzel telik.

---

# 02 – XAML: a felület leírása

| | |
|---|---|
| **Témakör** | az XML alapjai; XAML; `Label`, `Button`, `Entry`, `Slider`, `Picker`, `CheckBox`, `Switch`, `Stepper`; elnevezés (`x:Name`); eseménykezelés; felugró üzenet (`DisplayAlertAsync`) |
| **Előfeltétel** | eseménykezelő metódus (`Click`); szöveg számmá alakítása (`int.TryParse`); tömb (`string[]`) |
| **Becsült idő** | 6–8 tanóra |

WinFormsban a felületet egérrel raktad össze: a tervező (Designer) közben megírta helyetted a kódot, amely az ablakot felépíti. MAUI-ban nincs tervező. A felületet egy leírónyelven fogalmazod meg, amelynek a neve XAML (kiejtve: „zemöl”). Elsőre lassabbnak tűnik, mint az egér, de néhány óra után gyorsabb: a szerkesztő kiegészíti, amit gépelsz, és a változást futás közben azonnal látod.

A XAML az XML nyelvre épül, ezért azzal kezdünk.

---

## 2.1 XML öt percben

**Cél:** el tudsz olvasni egy XML-fájlt, és meg tudod mondani, mi benne az elem, az attribútum és a tartalom.

Az XML (eXtensible Markup Language) adatok leírására való szöveges formátum. Semmi mást nem tud, csak azt, hogy **dolgokat egymásba ágyazva, névvel ellátva** leír. Egy osztály névsora például így:

```xml
<SchoolClass Name="13.A" Room="204">
    <Student Name="Kovács Boglárka" Age="19" />
    <Student Name="Szabó Máté" Age="20" />
    <Teacher Name="Nagy Katalin">
        <Subject>Programozás</Subject>
    </Teacher>
</SchoolClass>
```

> **Új elem: elem, attribútum, tartalom**
>
> - Az **elem** (element) egy dolog leírása. Egy **nyitó tag** és egy **záró tag** fogja közre: `<Subject>` … `</Subject>`. A záró tagban a név előtt perjel áll.
> - Ami a nyitó és a záró tag között van, az az elem **tartalma**: szöveg vagy további elemek. A belül lévő elem a **gyerek** (child), a kívül lévő a **szülő** (parent).
> - Ha egy elemnek nincs tartalma, a nyitó és a záró tag összevonható: `<Student ... />`. A perjel ilyenkor a végén áll. Ez az **önlezáró tag**.
> - Az **attribútum** (attribute) az elem egy tulajdonsága: a nyitó tagban áll, `név="érték"` alakban. Az érték mindig idézőjelben van, akkor is, ha szám.
>
> Négy szabály, amelyet a gép szigorúan számon kér:
>
> 1. Minden megnyitott elemet le kell zárni.
> 2. Az elemek nem keresztezhetik egymást: amelyiket később nyitottad, azt kell előbb lezárni.
> 3. Az egész fájlnak **egyetlen gyökéreleme** (root element) van, minden más ezen belül áll.
> 4. A kis- és nagybetű számít: a `<student>` és a `<Student>` két külön név.

A fájl legelső sora gyakran ez: `<?xml version="1.0" encoding="utf-8" ?>`. Ez nem elem, csak azt közli, hogy a fájl XML, és milyen kódolású. Megjegyzést így írhatsz: `<!-- ez egy megjegyzés -->`.

> **Új elem: XAML**
>
> A **XAML** (eXtensible Application Markup Language) olyan XML, amelyben **minden elem egy objektum, és minden attribútum annak egy tulajdonsága**. Ez a sor:
>
> ```xml
> <Button Text="Mentés" FontSize="18" />
> ```
>
> pontosan ugyanazt jelenti, mint C#-ban ez:
>
> ```csharp
> Button button = new Button();
> button.Text = "Mentés";
> button.FontSize = 18;
> ```
>
> Az egymásba ágyazás azt jelenti: a belső vezérlő a külsőben van. A tulajdonságok neve ismerős lesz, mert sok megegyezik a WinFormsban megszokottal.

Nézd meg újra az 1.4 feladat képernyőjét, most már értő szemmel:

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             x:Class="Hello.MainPage"
             Title="Első app">

    <VerticalStackLayout Padding="30" Spacing="20">

        <Label Text="Szia, MAUI!"
               FontSize="32"
               HorizontalOptions="Center" />

        <Label Text="Ez az első saját képernyőm."
               HorizontalOptions="Center" />

    </VerticalStackLayout>

</ContentPage>
```

- A gyökérelem a `ContentPage`: maga a képernyő. A `Title` attribútuma a képernyő címe.
- Az `xmlns` kezdetű két sor a **névtér** (namespace) megadása: azt mondja meg, honnan ismeri a fordító a `Label`, a `Button` és a többi elem nevét. Olyan, mint C#-ban a `using`. Minden XAML-fájl elején ott van, a sablon beírja helyetted, nem kell fejből tudnod.
- Az `x:Class` adja meg, melyik C# osztályhoz tartozik ez a leírás: a `Hello` névtér `MainPage` osztályához. Ez köti össze a `.xaml` fájlt a `.xaml.cs` fájllal.
- A `ContentPage` tartalma egyetlen elem lehet. Ez most egy `VerticalStackLayout`: egy láthatatlan tároló, amely a gyerekeit egymás alá rakja. A 03. fejezet róla és a társairól szól.
- A `VerticalStackLayout` két gyereke a két `Label`.

> **WinFormsban:** a `Label` ugyanúgy `Label`, a `Text` ugyanúgy `Text`. A betűméretet a `Font` tulajdonságon belül állítottad, itt külön `FontSize` tulajdonság van. A `Location` és a `Size` hiányzik: a vezérlő helyét és méretét az a tároló dönti el, amelyikben van.

**Ellenőrizd:** válaszolj a névsoros XML-példa alapján.

| Kérdés | Válasz |
|---|---|
| Mi a gyökérelem neve? | `SchoolClass` |
| Hány gyereke van a gyökérelemnek? | három: két `Student` és egy `Teacher` |
| Melyik elemnek van szöveges tartalma? | a `Subject` elemnek: `Programozás` |
| Hány attribútuma van az első `Student` elemnek? | kettő: `Name` és `Age` |
| Mi a hiba ebben: `<Student Name=Kiss Anna>`? | hiányzik az idézőjel az érték körül, és az elem nincs lezárva |

---

## 2.2 Számláló

**Cél:** egy gomb, amely számolja, hányszor koppintottak rá, és egy másik, amely nulláz.

**UI-vázlat:**

<p class="figure"><img src="img/ui_counter.svg" alt="Számláló" width="201"></p>

> **Új elem: név a vezérlőnek (`x:Name`)**
>
> WinFormsban a vezérlő nevét a Properties ablak `(Name)` sorába írtad. XAML-ben ez az `x:Name` attribútum:
>
> ```xml
> <Label x:Name="countLabel" Text="0" />
> ```
>
> Ettől kezdve a code-behind fájlban `countLabel` néven éred el, ugyanúgy, mint WinFormsban: `countLabel.Text = "5";`. Nevet csak annak a vezérlőnek kell adnod, amelyre a kódból hivatkozol.
>
> A név **camelCase** formájú: kisbetűvel kezdődik, és minden további szó nagybetűvel. Elöl áll, **mire való** a vezérlő, a végén a **típusa**: `countLabel`, `resetButton`. Ez a Microsoft saját mintáinak szokása, és a szakmában is ezzel találkozol.
>
> | Vezérlő | Példa |
> |---|---|
> | `Button` | `saveButton` |
> | `CheckBox` | `cheeseCheckBox` |
> | `CollectionView` | `productsCollectionView` |
> | `DatePicker` | `birthdayDatePicker` |
> | `Editor` | `noteEditor` |
> | `Entry` | `nameEntry` |
> | `Image` | `logoImage` |
> | `Label` | `resultLabel` |
> | `Picker` | `sizePicker` |
> | `SearchBar` | `filterSearchBar` |
> | `Slider` | `percentSlider` |
> | `Stepper` | `countStepper` |
> | `Switch` | `deliverySwitch` |
>
> Ha az oldalon egy fajtából csak egy van, és a szerepe magától értetődik, a típus neve egyedül is elég: `datePicker`, `searchBar`. Sorszámozott név (`button1`, `label2`) továbbra sincs.

> **Új elem: eseménykezelő (`Clicked`)**
>
> A gomb eseményének neve itt `Clicked` (WinFormsban `Click` volt). Az eseményre a **XAML-ben** iratkozol fel: az esemény neve az attribútum, az értéke a metódus neve.
>
> ```xml
> <Button x:Name="okButton" Text="OK" Clicked="OnOkClicked" />
> ```
>
> A metódus, vagyis az eseménykezelő (event handler) a code-behind fájlba kerül:
>
> ```csharp
> private void OnOkClicked(object? sender, EventArgs e)
> {
> }
> ```
>
> Az eseménykezelő neve `On` szóval kezdődik, utána jön, **min** történt az esemény, a végén pedig az esemény neve: `OnOkClicked`, `OnResetClicked`, később `OnPercentValueChanged`. Kiolvasva: „amikor az OK gombra koppintottak”.
>
> Az esemény attribútumát mindig az elem **utolsó** attribútumaként írd. Hogy miért, az a 2.4 feladatban derül ki.
>
> Az `object` utáni kérdőjel azt jelzi, hogy a `sender` értéke `null` is lehet. A MAUI-sablonban be van kapcsolva a null-ellenőrzés (nullable reference types), ezért a fordító figyelmeztet, ha lemarad.

**Felület:** új projekt `Counter` néven; a `MainPage.xaml` tartalma:

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             x:Class="Counter.MainPage"
             Title="Számláló">

    <VerticalStackLayout Padding="30" Spacing="20">

        <Label x:Name="countLabel"
               Text="0"
               FontSize="64"
               HorizontalOptions="Center" />

        <Button Text="Koppints ide!"
                Clicked="OnCountClicked" />

        <Button Text="Nullázás"
                Clicked="OnResetClicked" />

    </VerticalStackLayout>

</ContentPage>
```

Mindkét gomb a XAML-ben iratkozik fel a saját eseménykezelőjére. Nevet egyik gomb sem kapott, mert a kód nem hivatkozik rájuk: csak a `countLabel` feliratot írja át.

**Működés:**

1. A számláló értékét egy `int` típusú mező tárolja az osztályban.
2. A felső gomb eseménykezelője (`OnCountClicked`) eggyel növeli, és kiírja a `countLabel` feliratba.
3. A *Nullázás* gomb eseménykezelője (`OnResetClicked`) nullára állítja, és kiírja.

A teljes `MainPage.xaml.cs`:

```csharp
namespace Counter;

public partial class MainPage : ContentPage
{
    int count = 0;

    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCountClicked(object? sender, EventArgs e)
    {
        count++;
        countLabel.Text = count.ToString();
    }

    private void OnResetClicked(object? sender, EventArgs e)
    {
        count = 0;
        countLabel.Text = "0";
    }
}
```

> **Tipp:** az eseménykezelőt nem kell fejből begépelned. Amikor a XAML-ben az esemény nevét és az egyenlőségjelet beírod, a Visual Studio felkínálja a `<New Event Handler>` sort: ha ezt választod, létrehozza az üres metódust a code-behind fájlban. A nevet, amelyet ad, írd át a fenti forma szerint a XAML-ben és a kódban is.

**A teljes kód:** [`samples/Ch02/Counter`](samples/Ch02/Counter), benne: [`MainPage.xaml`](samples/Ch02/Counter/MainPage.xaml), [`MainPage.xaml.cs`](samples/Ch02/Counter/MainPage.xaml.cs).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| elindítod az appot | a felirat: `0` |
| ötször koppintasz a felső gombra | a felirat: `5` |
| a *Nullázás* gombra koppintasz | a felirat: `0` |
| elforgatod a telefont | a felirat és a gombok az új szélességhez igazodnak, a számláló értéke megmarad |

**Továbbfejlesztési lehetőségek:**

- Legyen egy harmadik gomb, amely eggyel csökkent, de nulla alá ne menjen.
- Tíz fölött a szám legyen piros: `countLabel.TextColor = Colors.Red;`

---

<!-- pdf-page-break -->

## Eddig így volt, innentől így lesz

A 2.2 feladatban két szokás megváltozott ahhoz képest, amit Windows Formsban tanultál. Ez nem a MAUI szeszélye. A WinForms-szokások egy harmincéves hagyományt követtek, amely kezdőként sokat segít. A MAUI-világ a Microsoft mai elnevezési szokásait használja, és egy munkahelyen is ezekkel fogsz találkozni. A jegyzet innentől végig ezeket követi.

| | Eddig (Windows Forms) | Innentől (.NET MAUI) |
|---|---|---|
| **A vezérlő neve** | elöl a típus rövidítése: `btnSave`, `lblResult`, `txtName` | camelCase, a típus a végén, kiírva: `saveButton`, `resultLabel`, `nameEntry` |
| **Melyik vezérlő kap nevet?** | amelyikre a kód hivatkozik | ugyanúgy: amelyikre a kód hivatkozik |
| **Az eseménykezelő neve** | a vezérlő neve, aláhúzás, az esemény: `btnSave_Click` | `On`, a vezérlő szerepe, az esemény: `OnSaveClicked` |
| **Hol iratkozol fel az eseményre?** | a konstruktorban: `btnSave.Click += …;` vagy a tervezőben, dupla kattintással | a XAML-ben, az elem utolsó attribútumaként: `Clicked="OnSaveClicked"` |
| **Az ablak, illetve az oldal neve** | `Frm` előtag: `FrmDetails` | `Page` a végén: `DetailsPage` |

**Miért változik a név?** Az előtagos forma (Hungarian notation) abból az időből való, amikor a fejlesztőeszköz még nem mutatta meg egy változó típusát, ezért a névbe írták bele. Ma elég a név fölé vinni az egeret. A Microsoft a saját kódjában és mintáiban régóta a kiírt, olvasható formát használja: a `saveButton` kimondva is értelmes, a `btnSave` nem. A lényeg közben ugyanaz maradt: a névből továbbra is látszik, **mire való** a vezérlő, és **mi a típusa**; csak a sorrend fordult meg, és nincs rövidítés.

**Miért a XAML-ben van a feliratkozás?** Mert így egy helyen látod, hogyan néz ki az elem, és mi történik vele: aki a XAML-t olvassa, rögtön tudja, melyik metódust keresse. WinFormsban ugyanezt a tervező tette meg helyetted, csak egy rejtett fájlban (`Designer.cs`). A `+=` operátor MAUI-ban is működik, de csak ritkán kell: akkor, ha a vezérlőt a kód hozza létre, vagy ha az eseményről később le is akarsz iratkozni (`-=`).

> **Figyelem:** egy eseményre csak **egy** helyen iratkozz fel. Ha a XAML-ben is ott a `Clicked="OnSaveClicked"`, és a konstruktorba is beírod a `+=` sort, a metódus minden koppintásra kétszer fut le.

**És az iparban?** Egy valódi MAUI-alkalmazásban kevés eseménykezelőt találsz. A vezérlő értéke adatkötéssel (data binding) jut el egy külön osztályba, a gomb pedig parancsot (command) indít: ilyenkor a vezérlőnek sokszor neve sincs. Ezt az 05. fejezet mutatja meg. Addig az eseménykezelőkkel dolgozunk, mert ez áll a legközelebb ahhoz, amit már tudsz.

---

## 2.3 Köszöntő

**Cél:** a felhasználó beírja a nevét, az app név szerint köszönti; ha a mező üres, felugró üzenet figyelmeztet.

**UI-vázlat:**

<p class="figure"><img src="img/ui_greeter.svg" alt="Köszöntő" width="201"></p>

> **Új elem: `Entry`**
>
> Az `Entry` egysoros beviteli mező. A beírt szöveget a `Text` tulajdonsága adja vissza. A `Placeholder` a halvány segítő szöveg, amely eltűnik, amint a felhasználó gépelni kezd.
>
> Figyelj: amíg a felhasználó semmit nem írt a mezőbe, a `Text` értéke `null` is lehet, nem csak üres szöveg. Ezért az ellenőrzéshez a `string.IsNullOrWhiteSpace()` metódust használd: ez igazat ad `null`, üres és csupa szóköz esetén is.
>
> Többsoros szöveghez az `Editor` vezérlő való.

> **WinFormsban:** az `Entry` megfelelője a `TextBox` volt, az `Editor` megfelelője a `Multiline` módba kapcsolt `TextBox`.

> **Új elem: felugró üzenet (`DisplayAlertAsync`)**
>
> A `MessageBox.Show()` megfelelője a `DisplayAlertAsync()`. Három szöveget vár: a címet, az üzenetet és a gomb feliratát.
>
> ```csharp
> await DisplayAlertAsync("Hiányzó adat", "Írd be a neved!", "Rendben");
> ```
>
> Négy szöveggel kétgombos kérdés lesz belőle, és a válasz `bool` érték: `true`, ha a felhasználó az első gombot választotta.
>
> ```csharp
> bool confirmed = await DisplayAlertAsync("Törlés", "Biztosan törlöd?", "Igen", "Nem");
> ```
>
> Régebbi leírásokban `DisplayAlert` néven találod: az a név elavult.

> **Új elem: `async` és `await`, egyelőre receptként**
>
> A telefonon az app nem állhat meg addig, amíg a felhasználó az üzenetet olvassa: közben is rajzolnia kell a képernyőt. Ezért a `DisplayAlertAsync()` nem „megvárja” a választ, hanem **később folytatja** a metódust, amikor a válasz megérkezett. Ezt jelzi a hívás elé írt **`await`** kulcsszó.
>
> A recept két lépés:
>
> 1. az `Async` végű metódus hívása elé írd oda: `await`;
> 2. annak a metódusnak a fejébe, amelyben az `await` áll, írd be a `void` elé: `async`.
>
> Ha a második lépés lemarad, a fordító szól. Ha az első marad le, az app nem várja meg a választ, és a kód rögtön továbbfut. Hogy mi történik a háttérben, azt a 07. fejezet mondja el.

**Felület:** új projekt `Greeter` néven.

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             x:Class="Greeter.MainPage"
             Title="Köszöntő">

    <VerticalStackLayout Padding="30" Spacing="15">

        <Label Text="Hogy hívnak?" />

        <Entry x:Name="nameEntry"
               Placeholder="a neved" />

        <Button Text="Köszönj!"
                Clicked="OnGreetClicked" />

        <Label x:Name="greetingLabel"
               FontSize="24" />

        <Button Text="Törlés"
                Clicked="OnClearClicked" />

    </VerticalStackLayout>

</ContentPage>
```

**Működés:**

1. A *Köszönj!* gomb megnézi, van-e név a mezőben. Ha nincs, felugró üzenetet mutat, és a `return` utasítással kilép a metódusból.
2. Ha van, a `greetingLabel` feliratba kiírja a köszöntést. A `Trim()` levágja a név elejéről és végéről a szóközöket.

```csharp
private async void OnGreetClicked(object? sender, EventArgs e)
{
    if (string.IsNullOrWhiteSpace(nameEntry.Text))
    {
        await DisplayAlertAsync("Hiányzó adat", "Írd be a neved!", "Rendben");
        return;
    }

    greetingLabel.Text = $"Szia, {nameEntry.Text.Trim()}!";
}
```

3. A *Törlés* gomb előbb megkérdezi, biztos-e a felhasználó a dolgában, és csak igen válasz esetén üríti ki a mezőt és a feliratot.

```csharp
private async void OnClearClicked(object? sender, EventArgs e)
{
    bool confirmed = await DisplayAlertAsync(
        "Törlés", "Biztosan törlöd a nevet?", "Igen", "Nem");

    if (confirmed)
    {
        nameEntry.Text = "";
        greetingLabel.Text = "";
    }
}
```

**A teljes kód:** [`samples/Ch02/Greeter`](samples/Ch02/Greeter), benne: [`MainPage.xaml`](samples/Ch02/Greeter/MainPage.xaml), [`MainPage.xaml.cs`, 10–23. sor](samples/Ch02/Greeter/MainPage.xaml.cs#L10-L23).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| üres mezővel koppintasz a *Köszönj!* gombra | felugró üzenet: *Írd be a neved!* |
| három szóközt írsz be, és úgy koppintasz | ugyanaz a felugró üzenet |
| beírod: `Boglárka` | a felirat: *Szia, Boglárka!* |
| beírod: `  Máté  ` (szóközökkel) | a felirat: *Szia, Máté!* |
| *Törlés*, majd *Nem* | minden marad, ahogy volt |
| *Törlés*, majd *Igen* | a mező és a felirat is üres |

**Továbbfejlesztési lehetőségek:**

- A köszönés függjön a napszaktól: `DateTime.Now.Hour` alapján *Jó reggelt*, *Szia* vagy *Jó estét*.
- A billentyűzet *Kész* gombja is köszönjön: az `Entry` elem `Completed` eseménye akkor fut le, amikor a felhasználó befejezte a gépelést. Kösd rá ugyanazt a metódust.

---

## 2.4 Borravaló

**Cél:** a felhasználó beírja a számla összegét, csúszkával beállítja a borravaló százalékát, és az app gépelés közben, azonnal mutatja a fizetendő összeget.

**UI-vázlat:**

<p class="figure"><img src="img/ui_tip.svg" alt="Borravaló" width="201"></p>

> **Új elem: a képernyő-billentyűzet típusa (`Keyboard`)**
>
> A telefonnak nincs igazi billentyűzete: a képernyőn jelenik meg egy, amikor a felhasználó beviteli mezőbe koppint. Az `Entry` elem `Keyboard` tulajdonsága megmondja, milyen legyen. A `Keyboard="Numeric"` számbillentyűzetet ad, a `Keyboard="Email"` olyat, amelyen kéznél van a `@` jel.
>
> A számbillentyűzet megkönnyíti a bevitelt, de az ellenőrzést nem váltja ki: a mező lehet üres. Az átalakításhoz továbbra is az `int.TryParse()` kell.

> **Új elem: `Slider` és a változás-események**
>
> A `Slider` csúszka, amellyel egy számot lehet beállítani két határ között (`Minimum`, `Maximum`). A pillanatnyi érték a `Value` tulajdonság, a típusa `double`. Ha a felhasználó elhúzza, a `ValueChanged` esemény fut le.
>
> Ugyanilyen változás-esemény az `Entry` elem `TextChanged` eseménye: minden leütés után lefut.

> **WinFormsban:** a `Slider` megfelelője a `TrackBar` volt. `ValueChanged` eseménye annak is van, de a tervező dupla kattintásra a `Scroll` eseményt kínálta. A `TextChanged` ugyanaz.

> **Miért az esemény az utolsó attribútum?** A rendszer a XAML-t fentről lefelé építi fel, egy elemen belül pedig az attribútumokat abban a sorrendben állítja be, ahogy leírtad őket. A `Value="10"` beállítása **megváltoztatja** a csúszka értékét, tehát kiváltja a `ValueChanged` eseményt.
>
> - Ha a `ValueChanged` attribútum a `Value` **előtt** áll, az eseménykezelő már az oldal felépítése közben lefut, pedig a felhasználó semmihez nem nyúlt. A kezelő ilyenkor félkész oldalon dolgozik: a lejjebb álló vezérlők még nem kapták meg az értéküket, ezért hibás eredményt írhat ki. A MAUI korábbi változataiban ugyanez `NullReferenceException` hibával állította meg az appot.
> - Ha az esemény az **utolsó** attribútum, a feliratkozás akkor történik meg, amikor az elem minden értéke a helyén van. Az eseménykezelő így csak akkor fut, amikor a felhasználó (vagy a kódod) változtat valamin.
>
> A szabály minden eseményre érvényes, de a **változás-eseményeknél** számít igazán: `TextChanged`, `ValueChanged`, `CheckedChanged`, `Toggled`, `SelectedIndexChanged`. A `Clicked` nem tud idő előtt lefutni, mert koppintani csak a kész képernyőn lehet.

**Felület:** új projekt `Tip` néven.

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             x:Class="Tip.MainPage"
             Title="Borravaló">

    <VerticalStackLayout Padding="30" Spacing="15">

        <Label Text="A számla összege (Ft)" />

        <Entry x:Name="billEntry"
               Keyboard="Numeric"
               Placeholder="például 8400"
               TextChanged="OnBillTextChanged" />

        <Label x:Name="percentLabel"
               Text="Borravaló: 10%" />

        <Slider x:Name="percentSlider"
                Minimum="0"
                Maximum="25"
                Value="10"
                ValueChanged="OnPercentValueChanged" />

        <Label x:Name="tipLabel"
               Text="Borravaló: –" />

        <Label x:Name="totalLabel"
               Text="Fizetendő: –"
               FontSize="28" />

    </VerticalStackLayout>

</ContentPage>
```

**Működés:**

1. A két változás-eseményre a XAML iratkozik fel, a konstruktorban ezért csak az `InitializeComponent();` hívás áll. Mindkét eseménykezelő ugyanazt teszi: meghívja az `UpdateResult()` metódust.

```csharp
public MainPage()
{
    InitializeComponent();
}

private void OnBillTextChanged(object? sender, TextChangedEventArgs e)
{
    UpdateResult();
}

private void OnPercentValueChanged(object? sender, ValueChangedEventArgs e)
{
    UpdateResult();
}
```

2. Az `UpdateResult()` kiolvassa a csúszka értékét, és egészre kerekíti. Ha a mezőben pozitív egész szám áll, kiszámolja és kiírja a borravalót és a fizetendő összeget; ha nem, gondolatjelet ír ki.

```csharp
private void UpdateResult()
{
    int percent = (int)Math.Round(percentSlider.Value);
    percentLabel.Text = $"Borravaló: {percent}%";

    if (int.TryParse(billEntry.Text, out int bill) && bill > 0)
    {
        int tip = bill * percent / 100;
        tipLabel.Text = $"Borravaló: {tip} Ft";
        totalLabel.Text = $"Fizetendő: {bill + tip} Ft";
    }
    else
    {
        tipLabel.Text = "Borravaló: –";
        totalLabel.Text = "Fizetendő: –";
    }
}
```

**A teljes kód:** [`samples/Ch02/Tip`](samples/Ch02/Tip), benne: [`MainPage.xaml`](samples/Ch02/Tip/MainPage.xaml), [`MainPage.xaml.cs`, 21–40. sor](samples/Ch02/Tip/MainPage.xaml.cs#L21-L40).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| elindítod az appot | *Borravaló: 10%*, a két eredménysorban gondolatjel |
| a mezőbe koppintasz | számbillentyűzet jelenik meg |
| beírod: `8400` | *Borravaló: 840 Ft*, *Fizetendő: 9240 Ft* |
| a csúszkát a jobb szélére húzod | *Borravaló: 25%*, *Borravaló: 2100 Ft*, *Fizetendő: 10500 Ft* |
| a csúszkát a bal szélére húzod | *Borravaló: 0%*, *Fizetendő: 8400 Ft* |
| kitörlöd a mező tartalmát | a két eredménysorban újra gondolatjel, az app nem áll le hibával |

**Továbbfejlesztési lehetőségek:**

- Legyen egy második csúszka: hányan fizetnek (1–10). Az app írja ki az egy főre jutó összeget is.
- A fizetendő összeget kerekítsd százasra.

---

## 2.5 Pizzarendelés

**Cél:** a felhasználó méretet választ, feltétet és kiszállítást kér, beállítja a darabszámot; az app folyamatosan mutatja az árat, és a rendelést felugró üzenetben összegzi.

**UI-vázlat:**

<p class="figure"><img src="img/ui_pizza.svg" alt="Pizzarendelés" width="201"></p>

> **Új elem: `Picker`**
>
> A `Picker` választólista: koppintásra felkínálja a lehetőségeket. A lehetőségeket az `ItemsSource` tulajdonságának adod át, ez lehet tömb vagy lista. A `Title` a felirat, amely addig látszik, amíg nincs választás.
>
> A választott elem sorszáma a `SelectedIndex`: az első elemé 0, és **-1**, ha még semmi nincs kiválasztva. Változáskor a `SelectedIndexChanged` esemény fut le.

> **Új elem: `CheckBox`, `Switch`, `Stepper`**
>
> | Vezérlő | Mire való? | Az értéke | Változás-esemény |
> |---|---|---|---|
> | `CheckBox` | jelölőnégyzet | `IsChecked` (`bool`) | `CheckedChanged` |
> | `Switch` | kapcsoló: ugyanaz, mint a jelölőnégyzet, telefonon ez a megszokottabb | `IsToggled` (`bool`) | `Toggled` |
> | `Stepper` | két gomb (− és +), amely egy számot léptet `Minimum` és `Maximum` között | `Value` (`double`) | `ValueChanged` |
>
> A `CheckBox` és a `Switch` mellé nem lehet feliratot írni: a felirat külön `Label`. Hogy egymás mellé kerüljenek, mindkettőt egy `HorizontalStackLayout` tárolóba tesszük, amely a gyerekeit egymás mellé rakja.

> **Új elem: letiltás (`IsEnabled`)**
>
> Az `IsEnabled="False"` beállítással a vezérlő látszik, de nem használható. Kódból: `orderButton.IsEnabled = true;`. WinFormsban ez az `Enabled` tulajdonság volt.

> **WinFormsban:** a `Picker` megfelelője a `ComboBox`, a `Stepper` megfelelője nagyjából a `NumericUpDown` volt, a `CheckBox` ugyanaz. A `Switch` vezérlőnek nem volt megfelelője.

**Felület:** új projekt `PizzaOrder` néven.

A `MainPage.xaml` három darabban következik; a darabok egymás után, ugyanabba a fájlba kerülnek. Az eleje a méretválasztó:

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             x:Class="PizzaOrder.MainPage"
             Title="Pizzarendelés">

    <VerticalStackLayout Padding="30" Spacing="12">

        <Picker x:Name="sizePicker"
                Title="Válassz méretet!"
                SelectedIndexChanged="OnOrderChanged" />
```

Utána három vízszintes sor: a sajt jelölőnégyzete, a kiszállítás kapcsolója és a darabszám léptetője, mindegyik mellett a felirata. A léptető 1 és 10 között egyesével lép.

```xml
        <HorizontalStackLayout Spacing="10">
            <CheckBox x:Name="cheeseCheckBox"
                      CheckedChanged="OnOrderChanged" />
            <Label Text="Extra sajt (+400 Ft)"
                   VerticalOptions="Center" />
        </HorizontalStackLayout>

        <HorizontalStackLayout Spacing="10">
            <Switch x:Name="deliverySwitch"
                    Toggled="OnOrderChanged" />
            <Label Text="Házhoz szállítás (+600 Ft)"
                   VerticalOptions="Center" />
        </HorizontalStackLayout>

        <HorizontalStackLayout Spacing="10">
            <Stepper x:Name="countStepper"
                     Minimum="1"
                     Maximum="10"
                     Increment="1"
                     ValueChanged="OnOrderChanged" />
            <Label x:Name="countLabel"
                   Text="1 db"
                   VerticalOptions="Center" />
        </HorizontalStackLayout>
```

A végén a fizetendő összeg és a gomb. A gomb letiltva indul, mert méret nélkül nem lehet rendelni.

```xml
        <Label x:Name="totalLabel"
               Text="Válassz méretet!"
               FontSize="24" />

        <Button x:Name="orderButton"
                Text="Megrendelem"
                IsEnabled="False"
                Clicked="OnOrderClicked" />

    </VerticalStackLayout>

</ContentPage>
```

**Működés:**

1. Az árak és a méretek az osztály elején állnak. A méretek neve és ára két párhuzamos tömb: az azonos sorszámú elemek tartoznak össze.

```csharp
const int CheesePrice = 400;
const int DeliveryPrice = 600;

string[] sizeNames = { "Kicsi (26 cm)", "Normál (32 cm)", "Családi (45 cm)" };
int[] sizePrices = { 2400, 3200, 5900 };
```

2. A konstruktor átadja a méretek nevét a `Picker` elemnek. A XAML-ben mind a négy változás-esemény **ugyanarra** a metódusra iratkozik fel (`OnOrderChanged`): bármi változik, újra kell számolni. Ez azért működik, mert a metódus második paramétere `EventArgs` típusú, és ebbe minden esemény saját adata belefér.

```csharp
public MainPage()
{
    InitializeComponent();

    sizePicker.ItemsSource = sizeNames;
}

private void OnOrderChanged(object? sender, EventArgs e)
{
    UpdateTotal();
}
```

3. A `CalculateTotal()` kiszámolja az árat: a méret ára, plusz a sajt, szorozva a darabszámmal, plusz a kiszállítás. Az `UpdateTotal()` frissíti a feliratokat; amíg nincs méret, a gomb le van tiltva.

```csharp
private int CalculateTotal()
{
    int count = (int)countStepper.Value;
    int price = sizePrices[sizePicker.SelectedIndex];

    if (cheeseCheckBox.IsChecked)
    {
        price += CheesePrice;
    }

    int total = price * count;

    if (deliverySwitch.IsToggled)
    {
        total += DeliveryPrice;
    }

    return total;
}

private void UpdateTotal()
{
    countLabel.Text = $"{(int)countStepper.Value} db";

    if (sizePicker.SelectedIndex == -1)
    {
        totalLabel.Text = "Válassz méretet!";
        orderButton.IsEnabled = false;
        return;
    }

    totalLabel.Text = $"Fizetendő: {CalculateTotal()} Ft";
    orderButton.IsEnabled = true;
}
```

4. A *Megrendelem* gomb felugró üzenetben összegzi a rendelést.

```csharp
private async void OnOrderClicked(object? sender, EventArgs e)
{
    string size = sizeNames[sizePicker.SelectedIndex];
    int count = (int)countStepper.Value;

    await DisplayAlertAsync(
        "Köszönjük a rendelést!",
        $"{count} db {size} pizza, összesen {CalculateTotal()} Ft.",
        "Rendben");
}
```

**A teljes kód:** [`samples/Ch02/PizzaOrder`](samples/Ch02/PizzaOrder), benne: [`MainPage.xaml`](samples/Ch02/PizzaOrder/MainPage.xaml), [`MainPage.xaml.cs`, 26–61. sor](samples/Ch02/PizzaOrder/MainPage.xaml.cs#L26-L61).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| elindítod az appot | *Válassz méretet!*, a *Megrendelem* gomb le van tiltva |
| méret nélkül bepipálod a sajtot | az app nem áll le hibával, a gomb továbbra is tiltott |
| *Normál (32 cm)* | *Fizetendő: 3200 Ft*, a gomb használható |
| extra sajt bepipálva | *Fizetendő: 3600 Ft* |
| a darabszám 2 | *2 db*, *Fizetendő: 7200 Ft* |
| házhoz szállítás bekapcsolva | *Fizetendő: 7800 Ft* (a kiszállítás díja nem szorzódik a darabszámmal) |
| *Megrendelem* | felugró üzenet: *2 db Normál (32 cm) pizza, összesen 7800 Ft.* |
| a darabszámot 10 fölé próbálod vinni | a + gomb 10-nél letilt |

**Továbbfejlesztési lehetőségek:**

- A rendelés után álljon vissza minden az alaphelyzetbe.
- Legyen egy `Entry` a szállítási címnek, de csak akkor lehessen írni bele, ha a kiszállítás be van kapcsolva.
- A két párhuzamos tömb helyett készíts `PizzaSize` osztályt `Name` és `Price` tulajdonsággal, és tárold a méreteket egy listában.

---

## 2.6 Kő, papír, olló

**Cél:** a felhasználó a gép ellen játszik az első három győzelemig; a játék végén a választógombok letiltanak, és megjelenik az *Új játék* gomb.

**UI-vázlat:**

<p class="figure"><img src="img/ui_rps.svg" alt="Kő, papír, olló" width="201"></p>

> **Új elem: megjelenés átírása kódból (`TextColor`, `IsVisible`)**
>
> Amit a XAML-ben attribútumként beállíthatsz, azt a kódból is átírhatod, hiszen az attribútum az objektum tulajdonsága.
>
> - A színeket a `Colors` osztály adja: `resultLabel.TextColor = Colors.Green;`. A gomb vagy a felirat hátterét a `BackgroundColor` tulajdonság állítja.
> - Az `IsVisible` elrejti vagy megmutatja a vezérlőt: `newGameButton.IsVisible = true;`. Az elrejtett vezérlő helyet sem foglal: a többi vezérlő úgy rendeződik, mintha ott sem volna. WinFormsban ez a `Visible` tulajdonság volt, és ott az elrejtett vezérlő helye üresen maradt.

> **Új elem: véletlen szám**
>
> A `Random.Shared.Next(3)` egy véletlen egész számot ad 0 és 2 között (a felső határ nem tartozik bele). A `Random.Shared` egy készen kapott véletlenszám-generátor: nem kell saját `Random` objektumot létrehoznod.

**Felület:** új projekt `RockPaperScissors` néven. A gombok feliratában emoji is van: ezek ugyanolyan karakterek, mint a betűk. Windowson a `Win` + `.` billentyűkkel szúrhatod be őket.

A `MainPage.xaml` első fele a három választógomb:

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             x:Class="RockPaperScissors.MainPage"
             Title="Kő, papír, olló">

    <VerticalStackLayout Padding="30" Spacing="15">

        <Label Text="Az első három győzelemig játszunk."
               HorizontalOptions="Center" />

        <Button x:Name="rockButton"
                Text="✊ Kő"
                Clicked="OnRockClicked" />

        <Button x:Name="paperButton"
                Text="✋ Papír"
                Clicked="OnPaperClicked" />

        <Button x:Name="scissorsButton"
                Text="✌ Olló"
                Clicked="OnScissorsClicked" />
```

A folytatása az eredmény. A gép választásának és az eredménynek a felirata üresen indul, a kód ír beléjük; az *Új játék* gomb rejtve van.

```xml
        <Label x:Name="computerLabel"
               HorizontalOptions="Center" />

        <Label x:Name="resultLabel"
               FontSize="28"
               HorizontalOptions="Center" />

        <Label x:Name="scoreLabel"
               Text="Te 0 : 0 Gép"
               HorizontalOptions="Center" />

        <Button x:Name="newGameButton"
                Text="Új játék"
                IsVisible="False"
                Clicked="OnNewGameClicked" />

    </VerticalStackLayout>

</ContentPage>
```

**Működés:**

1. A mezők az osztály elején állnak: hány győzelemig tart a játék, a három választás neve és a két számláló. A választás sorszáma 0 (kő), 1 (papír) vagy 2 (olló), ez egyben a neve indexe a tömbben.

```csharp
const int WinsNeeded = 3;

string[] names = { "kő", "papír", "olló" };
int playerWins = 0;
int computerWins = 0;
```

2. A három gomb eseménykezelője csak annyit tesz, hogy a saját sorszámával meghívja a `Play()` metódust.

```csharp
private void OnRockClicked(object? sender, EventArgs e)
{
    Play(0);
}

private void OnPaperClicked(object? sender, EventArgs e)
{
    Play(1);
}

private void OnScissorsClicked(object? sender, EventArgs e)
{
    Play(2);
}
```

3. A `Play()` sorsol a gépnek, eldönti az eredményt, színnel is jelzi, frissíti az állást, és megnézi, vége van-e a játéknak.

```csharp
private void Play(int player)
{
    int computer = Random.Shared.Next(3);
    computerLabel.Text = $"A gép választása: {names[computer]}";

    bool playerBeatsComputer =
        (player == 0 && computer == 2) ||   // a kő üti az ollót
        (player == 1 && computer == 0) ||   // a papír üti a követ
        (player == 2 && computer == 1);     // az olló üti a papírt

    if (player == computer)
    {
        resultLabel.Text = "Döntetlen";
        resultLabel.TextColor = Colors.Gray;
    }
    else if (playerBeatsComputer)
    {
        playerWins++;
        resultLabel.Text = "Nyertél!";
        resultLabel.TextColor = Colors.Green;
    }
    else
    {
        computerWins++;
        resultLabel.Text = "Vesztettél";
        resultLabel.TextColor = Colors.Red;
    }

    scoreLabel.Text = $"Te {playerWins} : {computerWins} Gép";

    if (playerWins == WinsNeeded || computerWins == WinsNeeded)
    {
        SetGameOver(true);
    }
}
```

4. A `SetGameOver()` egy helyen kapcsolja át a négy gombot. Az *Új játék* gomb nulláz, és visszakapcsol.

```csharp
private void SetGameOver(bool isOver)
{
    rockButton.IsEnabled = !isOver;
    paperButton.IsEnabled = !isOver;
    scissorsButton.IsEnabled = !isOver;
    newGameButton.IsVisible = isOver;
}

private void OnNewGameClicked(object? sender, EventArgs e)
{
    playerWins = 0;
    computerWins = 0;
    scoreLabel.Text = "Te 0 : 0 Gép";
    computerLabel.Text = "";
    resultLabel.Text = "";
    SetGameOver(false);
}
```

**A teljes kód:** [`samples/Ch02/RockPaperScissors`](samples/Ch02/RockPaperScissors), benne: [`MainPage.xaml`](samples/Ch02/RockPaperScissors/MainPage.xaml), [`MainPage.xaml.cs`, 35–70. sor](samples/Ch02/RockPaperScissors/MainPage.xaml.cs#L35-L70).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| elindítod az appot | három választógomb, az állás *Te 0 : 0 Gép*, az *Új játék* gomb nem látszik |
| a *Kő* gombra koppintasz | megjelenik a gép választása és az eredmény; nyerésnél zöld, vesztésnél piros, döntetlennél szürke |
| addig játszol, amíg valaki eléri a hármat | a három választógomb letilt, megjelenik az *Új játék* gomb |
| döntetlen után megnézed az állást | nem változott |
| *Új játék* | az állás *Te 0 : 0 Gép*, a választógombok újra használhatók, az *Új játék* gomb eltűnt |

**Továbbfejlesztési lehetőségek:**

- A játék végén felugró üzenet gratuláljon vagy vigasztaljon.
- A győzelmek száma legyen állítható egy `Stepper` vezérlővel (1–5), de csak két játék között.
- Írd ki, hány kört játszottatok összesen, és ebből hány lett döntetlen.

---

## Gyakorló feladatok

1. **Hőmérséklet-átváltó.** Egy `Entry` mezőbe egész Celsius-fokot ír a felhasználó, az app gépelés közben mutatja Fahrenheitben, egy tizedesjeggyel (F = C × 9 / 5 + 32; a 21 °C például 69,8 °F). Figyelj: két egész szám osztása levágja a tizedeseket. Üres vagy hibás bevitelnél gondolatjel jelenjen meg.
2. **Jelszóellenőr.** Két `Entry` mező (az `IsPassword="True"` attribútum pontokat mutat a betűk helyett). A *Regisztráció* gomb csak akkor használható, ha a két jelszó egyezik, és legalább 8 karakter hosszú. Egy felirat írja ki, mi a baj.
3. **Mozijegy.** `Picker`: a film, mindegyiknek saját jegyára van; `Stepper`: a jegyek száma (1–6); `Switch`: diákjegy (20% kedvezmény a jegyárból); `CheckBox`: 3D (+500 Ft jegyenként, erre nem jár kedvezmény). Az app folyamatosan mutatja a végösszeget, a *Foglalás* gomb felugró üzenetben összegez.
4. **Gondoltam egy számra.** A gép 1 és 100 között sorsol. A felhasználó tippel, az app megmondja, hogy a gondolt szám kisebb vagy nagyobb. Találatnál kiírja, hány tippből sikerült, és megjelenik az *Új játék* gomb.
5. **Hibakeresés.** Mi a hiba az alábbi XAML-részletben? Három is van.

```xml
<VerticalStackLayout>
    <Label text="Név:" />
    <Entry x:Name="nameEntry" Placeholder=neved>
    <Button Text="OK" Clicked="OnOkClicked" />
</VerticalStackLayout>
```

> **Vizsgaremekhez**
>
> Az űrlapok a legtöbb mobil kliens gerincét adják: bejelentkezés, regisztráció, új elem felvétele. Ami ebben a fejezetben szerepelt, azzal ezek mind megírhatók. Figyelj a részletekre: a megfelelő `Keyboard`, az értelmes `Placeholder` és a letiltott gomb hiányzó adatnál mind a könnyű használatot szolgálja, és ezt a vizsgán is értékelik.

---

# 03 – Elrendezés

| | |
|---|---|
| **Témakör** | elrendezés koordináták nélkül; `VerticalStackLayout`, `HorizontalStackLayout`, `Grid`, `ScrollView`, `Border`; `Padding`, `Margin`, `Spacing`; igazítás; stílusok; világos és sötét téma |
| **Előfeltétel** | a 02. fejezet vezérlői; `switch` utasítás; típuskényszerítés (`(Button)sender`) |
| **Becsült idő** | 6–8 tanóra |

WinFormsban minden vezérlőnek megmondtad, hol legyen: a `Location` két számmal megadta a bal felső sarkát, a `Size` a méretét. Ez addig működik, amíg az ablak mérete állandó. A telefonok képernyője viszont ezerféle: kicsi, nagy, álló, fekvő. Ezért MAUI-ban **nincs koordináta**. A vezérlőket tárolókba (layout) teszed, és a tároló szabálya dönti el, mi hova kerül.

Három tárolóval szinte minden képernyő megépíthető:

**UI-vázlat:**

<p class="figure"><img src="img/ui_layouts.svg" alt="A három legfontosabb tároló" width="660"></p>

---

## 3.1 Névjegykártya

**Cél:** egy névjegy képpel, névvel és keretezett elérhetőségekkel. Kód nem kell hozzá, csak XAML.

**UI-vázlat:**

<p class="figure"><img src="img/ui_card.svg" alt="Névjegykártya" width="201"></p>

> **Új elem: `VerticalStackLayout` és `HorizontalStackLayout`**
>
> A `VerticalStackLayout` egymás alá, a `HorizontalStackLayout` egymás mellé rakja a gyerekeit, abban a sorrendben, ahogy a XAML-ben állnak. A tárolók egymásba ágyazhatók: egy függőleges tároló egyik gyereke lehet egy vízszintes tároló.
>
> A `Spacing` a gyerekek közötti távolság.

> **Új elem: `Padding` és `Margin`**
>
> - A **`Padding`** belső margó: a tároló széle és a tartalma közötti távolság. Van a tárolóknak, a `Border` elemnek, és néhány vezérlőnek is, például a `Label` és a `Button` elemnek.
> - A **`Margin`** külső margó: a vezérlő és a szomszédai közötti távolság. Minden vezérlőnek van.
>
> Mindkettő megadható egy számmal (minden oldalra ugyanannyi), két számmal (`"vízszintes,függőleges"`) vagy néggyel (`"bal,felső,jobb,alsó"`). A `Margin="0,20,0,0"` tehát csak fölül hagy 20 egységnyi helyet.

> **Új elem: eszközfüggetlen egység**
>
> A méretek nem képpontok (pixelek). Egy mai telefon képernyője akár 1080 képpont széles, mégis csak nagyjából 400 **eszközfüggetlen egység** (device-independent unit). A rendszer számolja át: a `FontSize="28"` minden telefonon körülbelül ugyanakkorának látszik, akármilyen sűrű a képernyő. Ökölszabály: egy álló telefon 360–430 egység széles.

> **Új elem: `Image` és `Border`**
>
> - Az `Image` képet jelenít meg. A `Source` a fájl neve: a képfájlt a `Resources\Images` mappába kell tenni, a neve csak kisbetűt, számot és aláhúzást tartalmazhat. A sablon `dotnet_bot.png` képe már ott van. A `HeightRequest` a kért magasság.
> - A `Border` keretet rajzol egyetlen gyereke köré. A `StrokeShape="RoundRectangle 12"` lekerekíti a sarkait.

> **WinFormsban:** az `Image` megfelelője a `PictureBox`, a `Border` megfelelője nagyjából a `GroupBox` vagy a `Panel` volt. A `Padding` és a `Margin` ott is létezett, csak ritkán kellett.

**Felület:** új projekt `BusinessCard` néven.

A `MainPage.xaml` eleje a kép és a két középre igazított felirat:

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             x:Class="BusinessCard.MainPage"
             Title="Névjegy">

    <VerticalStackLayout Padding="24" Spacing="12">

        <Image Source="dotnet_bot.png"
               HeightRequest="140" />

        <Label Text="Kovács Boglárka"
               FontSize="28"
               FontAttributes="Bold"
               HorizontalOptions="Center" />

        <Label Text="szoftverfejlesztő és -tesztelő tanuló"
               HorizontalOptions="Center" />
```

Alatta a keretes doboz. A `Border` elemnek egyetlen gyereke lehet, ezért a három sort egy `VerticalStackLayout` fogja össze, a sorokon belül pedig egy-egy `HorizontalStackLayout` teszi egymás mellé a jelet és a szöveget. A `Margin="0,20,0,0"` csak fölül hagy helyet.

```xml
        <Border Padding="16"
                Margin="0,20,0,0"
                StrokeShape="RoundRectangle 12">

            <VerticalStackLayout Spacing="10">

                <HorizontalStackLayout Spacing="12">
                    <Label Text="✉" />
                    <Label Text="boglarka@example.com" />
                </HorizontalStackLayout>

                <HorizontalStackLayout Spacing="12">
                    <Label Text="☎" />
                    <Label Text="+36 30 555 0142" />
                </HorizontalStackLayout>

                <HorizontalStackLayout Spacing="12">
                    <Label Text="⌂" />
                    <Label Text="Budapest" />
                </HorizontalStackLayout>

            </VerticalStackLayout>

        </Border>

    </VerticalStackLayout>

</ContentPage>
```

**Működés:** a code-behind fájlban a sablon gombjának kódját töröld ki; más teendő nincs.

**A teljes kód:** [`samples/Ch03/BusinessCard`](samples/Ch03/BusinessCard), benne: [`MainPage.xaml`](samples/Ch03/BusinessCard/MainPage.xaml).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| elindítod az appot | fölül a kép, alatta a név félkövéren, majd a keretes doboz három sorral |
| futás közben a `Spacing="12"` értékét átírod 30-ra | a kép, a név és a doboz távolabb kerül egymástól |
| a `Border` elem `Padding` értékét 0-ra írod | a szöveg hozzáér a kerethez |
| elforgatod a telefont | minden vízszintesen középen marad, a keret szélesebb lesz; a doboz alja viszont lelóg a képernyőről, mert az oldal nem görgethető (a megoldás a 3.4 feladat) |

**Továbbfejlesztési lehetőségek:**

- Tedd be a saját képedet a `Resources\Images` mappába, és azt jelenítsd meg.
- A kép legyen kör alakú: tedd egy `Border` elembe, amelynek `StrokeShape="Ellipse"` az alakja, a `WidthRequest` és a `HeightRequest` értéke pedig egyforma.
- Adj a névjegyhez egy negyedik sort a GitHub-felhasználóneveddel.

---

## 3.2 Bejelentkezés

**Cél:** bejelentkező űrlap, amelyen a feliratok és a beviteli mezők két rendezett oszlopban állnak, az üzenet pedig a képernyő aljára kerül.

**UI-vázlat:**

<p class="figure"><img src="img/ui_login.svg" alt="Bejelentkezés és a Grid cellái" width="430"></p>

> **Új elem: `Grid`**
>
> A `Grid` rács: sorokra és oszlopokra osztja a területét, és minden gyereke egy cellába kerül.
>
> - A sorokat a `RowDefinitions`, az oszlopokat a `ColumnDefinitions` adja meg, vesszővel elválasztott méretekkel.
> - Egy méret háromféle lehet:
>   - **`Auto`**: akkora, amekkora a benne lévő tartalomnak kell;
>   - **`*`** (csillag): megkapja a maradék helyet. Ha több csillagos sor vagy oszlop van, arányosan osztoznak: a `2*` kétszer akkora, mint a `*`;
>   - egy **szám**: pontosan ennyi egység.
> - A gyerek a `Grid.Row` és a `Grid.Column` attribútummal mondja meg, melyik cellába kér helyet. A számozás **0-tól** indul. Ami elmarad, az 0.
> - A `Grid.ColumnSpan="2"` azt jelenti: a vezérlő két oszlopot foglal el. Sorokra ugyanez a `Grid.RowSpan`.
> - A `RowSpacing` és a `ColumnSpacing` a sorok, illetve az oszlopok közötti távolság.

> **WinFormsban:** a `Grid` megfelelője a `TableLayoutPanel` volt: ott az `AutoSize` felelt meg az `Auto`, a `Percent` a csillagos méretnek. Ha azzal nem dolgoztál, nem baj: a `Grid` önmagában is megérthető, és MAUI-ban sokkal többet fogod használni.

> **Új elem: igazítás a cellán belül (`HorizontalOptions`, `VerticalOptions`)**
>
> Ha egy vezérlő kisebb, mint a hely, amit kapott, ez a két tulajdonság mondja meg, hova kerüljön a helyén belül: `Start` (balra, illetve fölülre), `Center` (középre), `End` (jobbra, illetve alulra), `Fill` (töltse ki). A `VerticalOptions="Center"` ezért állítja a feliratot függőlegesen a mellette lévő beviteli mező közepéhez.

**Felület:** új projekt `Login` néven. Négy sor: három `Auto` és egy csillagos, amely az összes maradék magasságot megkapja. Az üzenet ebben az utolsó sorban áll, alulra igazítva: így kerül a képernyő aljára.

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             x:Class="Login.MainPage"
             Title="Bejelentkezés">

    <Grid Padding="24"
          RowDefinitions="Auto,Auto,Auto,*"
          ColumnDefinitions="Auto,*"
          RowSpacing="12"
          ColumnSpacing="12">

        <Label Grid.Row="0" Grid.Column="0"
               Text="E-mail"
               VerticalOptions="Center" />
        <Entry Grid.Row="0" Grid.Column="1"
               x:Name="emailEntry"
               Keyboard="Email"
               Placeholder="nev@example.com" />

        <Label Grid.Row="1" Grid.Column="0"
               Text="Jelszó"
               VerticalOptions="Center" />
        <Entry Grid.Row="1" Grid.Column="1"
               x:Name="passwordEntry"
               IsPassword="True" />

        <Button Grid.Row="2" Grid.Column="1"
                Text="Belépés"
                Clicked="OnLoginClicked" />

        <Label Grid.Row="3" Grid.Column="0" Grid.ColumnSpan="2"
               x:Name="messageLabel"
               Text="A jelszó legalább 8 karakter."
               HorizontalOptions="Center"
               VerticalOptions="End" />

    </Grid>

</ContentPage>
```

**Működés:**

1. A *Belépés* gomb kiolvassa a két mezőt. A `?.` és a `??` együtt azt mondja: ha a `Text` értéke `null`, legyen helyette üres szöveg.
2. Ha az e-mail-címben nincs `@`, vagy a jelszó 8 karakternél rövidebb, piros üzenet jelenik meg alul, és a metódus kilép.
3. Ha minden rendben, felugró üzenet köszönti a felhasználót.

```csharp
private async void OnLoginClicked(object? sender, EventArgs e)
{
    string email = emailEntry.Text?.Trim() ?? "";
    string password = passwordEntry.Text ?? "";

    if (!email.Contains('@'))
    {
        messageLabel.Text = "Az e-mail-címben nincs @ jel.";
        messageLabel.TextColor = Colors.Red;
        return;
    }

    if (password.Length < 8)
    {
        messageLabel.Text = "A jelszó túl rövid.";
        messageLabel.TextColor = Colors.Red;
        return;
    }

    messageLabel.Text = "";
    await DisplayAlertAsync("Sikeres belépés", $"Üdv, {email}!", "Rendben");
}
```

> **Fontos:** ez az app senkit nem léptet be, csak a bevitel formáját ellenőrzi. Valódi alkalmazásban a jelszót a szerver ellenőrzi, az app csak elküldi neki (07. fejezet). Jelszót soha ne írj bele a program kódjába.

**A teljes kód:** [`samples/Ch03/Login`](samples/Ch03/Login), benne: [`MainPage.xaml`](samples/Ch03/Login/MainPage.xaml), [`MainPage.xaml.cs`, 10–34. sor](samples/Ch03/Login/MainPage.xaml.cs#L10-L34).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| elindítod az appot | a két felirat egymás alatt, a két mező pontosan egy vonalban kezdődik; az üzenet a képernyő alján áll |
| a jelszómezőbe gépelsz | betűk helyett pontok látszanak |
| e-mail: `boglarka`, *Belépés* | piros üzenet: *Az e-mail-címben nincs @ jel.* |
| e-mail: `boglarka@example.com`, jelszó: `abc`, *Belépés* | piros üzenet: *A jelszó túl rövid.* |
| jelszó: `abcdefgh`, *Belépés* | felugró üzenet: *Üdv, boglarka@example.com!* |
| elforgatod a telefont | a mezők szélesebbek lesznek, a feliratok oszlopa ugyanolyan keskeny marad |

**Továbbfejlesztési lehetőségek:**

- Tegyél a jelszó sora alá egy `CheckBox` vezérlőt *Jelszó mutatása* felirattal: bepipálva a `passwordEntry.IsPassword` legyen `false`.
- A *Belépés* gomb foglalja el mindkét oszlopot.

---

## 3.3 Számológép

**Cél:** négy alapműveletes számológép egész számokkal. A gombok rácsban állnak, és bármekkora a képernyő, kitöltik.

**UI-vázlat:**

<p class="figure"><img src="img/ui_calculator.svg" alt="Számológép" width="201"></p>

> **Új elem: egy eseménykezelő több gombhoz (`sender`)**
>
> A tíz számgombhoz nem kell tíz metódus. Mindegyik `Clicked` eseményére ugyanazt a metódust kötjük, és a metódus a **`sender`** paraméterből tudja meg, melyik gomb küldte az eseményt.
>
> A `sender` típusa `object`, ezért előbb gombbá kell alakítani (típuskényszerítés, cast):
>
> ```csharp
> Button button = (Button)sender!;
> string digit = button.Text;
> ```
>
> A felkiáltójel azt mondja a fordítónak: tudom, hogy itt a `sender` biztosan nem `null`.

**Felület:** új projekt `Calculator` néven. Öt sor és négy oszlop, mind csillagos: a rács kitölti a képernyőt, a gombok egyforma szélesek. A kijelző sora kétszer olyan magas (`2*`), és mind a négy oszlopot elfoglalja.

A rács és a kijelző:

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             x:Class="Calculator.MainPage"
             Title="Számológép">

    <Grid Padding="16"
          RowDefinitions="2*,*,*,*,*"
          ColumnDefinitions="*,*,*,*"
          RowSpacing="8"
          ColumnSpacing="8">

        <Label Grid.Row="0" Grid.Column="0" Grid.ColumnSpan="4"
               x:Name="displayLabel"
               Text="0"
               FontSize="56"
               HorizontalOptions="End"
               VerticalOptions="End" />
```

A tizenhat gomb ugyanebbe a rácsba kerül, soronként négy. A tíz számgomb egyetlen közös eseménykezelőt kap, a négy műveleti gomb szintén egyet:

```xml
        <Button Grid.Row="1" Grid.Column="0" Text="7" Clicked="OnDigitClicked" />
        <Button Grid.Row="1" Grid.Column="1" Text="8" Clicked="OnDigitClicked" />
        <Button Grid.Row="1" Grid.Column="2" Text="9" Clicked="OnDigitClicked" />
        <Button Grid.Row="1" Grid.Column="3" Text="÷" Clicked="OnOperatorClicked" />

        <Button Grid.Row="2" Grid.Column="0" Text="4" Clicked="OnDigitClicked" />
        <Button Grid.Row="2" Grid.Column="1" Text="5" Clicked="OnDigitClicked" />
        <Button Grid.Row="2" Grid.Column="2" Text="6" Clicked="OnDigitClicked" />
        <Button Grid.Row="2" Grid.Column="3" Text="×" Clicked="OnOperatorClicked" />

        <Button Grid.Row="3" Grid.Column="0" Text="1" Clicked="OnDigitClicked" />
        <Button Grid.Row="3" Grid.Column="1" Text="2" Clicked="OnDigitClicked" />
        <Button Grid.Row="3" Grid.Column="2" Text="3" Clicked="OnDigitClicked" />
        <Button Grid.Row="3" Grid.Column="3" Text="−" Clicked="OnOperatorClicked" />

        <Button Grid.Row="4" Grid.Column="0" Text="C" Clicked="OnClearClicked" />
        <Button Grid.Row="4" Grid.Column="1" Text="0" Clicked="OnDigitClicked" />
        <Button Grid.Row="4" Grid.Column="2" Text="=" Clicked="OnEqualsClicked" />
        <Button Grid.Row="4" Grid.Column="3" Text="+" Clicked="OnOperatorClicked" />

    </Grid>

</ContentPage>
```

**Működés:**

1. Három mező tárolja a számológép állapotát: az első számot, a kiválasztott műveletet, és azt, hogy a következő számjegy új számot kezd-e.

```csharp
long firstNumber = 0;
string pendingOperator = "";
bool startNewNumber = true;
```

2. A számgombok közös eseménykezelője a gomb feliratát fűzi a kijelzőhöz. Új szám kezdetén (vagy ha a kijelzőn csak egy 0 áll) lecseréli a kijelző tartalmát. Kilenc számjegynél többet nem enged.

```csharp
private void OnDigitClicked(object? sender, EventArgs e)
{
    Button button = (Button)sender!;

    if (startNewNumber || displayLabel.Text == "0")
    {
        displayLabel.Text = button.Text;
        startNewNumber = false;
    }
    else if (displayLabel.Text.Length < 9)
    {
        displayLabel.Text += button.Text;
    }
}
```

3. A műveleti gombok közös eseménykezelője előbb elvégzi a függőben lévő műveletet (így láncolható: `2 + 3 × 4`), majd megjegyzi a kijelző értékét és az új műveletet. Az `=` elvégzi a műveletet, a `C` mindent alaphelyzetbe állít.

```csharp
private void OnOperatorClicked(object? sender, EventArgs e)
{
    Button button = (Button)sender!;

    if (!startNewNumber)
    {
        Calculate();
    }

    long.TryParse(displayLabel.Text, out firstNumber);
    pendingOperator = button.Text;
    startNewNumber = true;
}

private void OnEqualsClicked(object? sender, EventArgs e)
{
    Calculate();
    pendingOperator = "";
    startNewNumber = true;
}

private void OnClearClicked(object? sender, EventArgs e)
{
    firstNumber = 0;
    pendingOperator = "";
    startNewNumber = true;
    displayLabel.Text = "0";
}
```

4. A `Calculate()` végzi el a műveletet. Nullával osztáskor a kijelzőre a *Hiba* szó kerül.

```csharp
private void Calculate()
{
    if (pendingOperator == "")
    {
        return;
    }

    long.TryParse(displayLabel.Text, out long secondNumber);

    if (pendingOperator == "÷" && secondNumber == 0)
    {
        displayLabel.Text = "Hiba";
        return;
    }

    long result = 0;
    switch (pendingOperator)
    {
        case "+": result = firstNumber + secondNumber; break;
        case "−": result = firstNumber - secondNumber; break;
        case "×": result = firstNumber * secondNumber; break;
        case "÷": result = firstNumber / secondNumber; break;
    }

    displayLabel.Text = result.ToString();
}
```

A kijelző szövegét a `long.TryParse()` alakítja számmá: ha a kijelzőn éppen a *Hiba* szó áll, az eredmény 0 lesz, és az app nem áll le.

**A teljes kód:** [`samples/Ch03/Calculator`](samples/Ch03/Calculator), benne: [`MainPage.xaml`](samples/Ch03/Calculator/MainPage.xaml), [`MainPage.xaml.cs`, 63–89. sor](samples/Ch03/Calculator/MainPage.xaml.cs#L63-L89).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `1`, `2`, `5`, `0` | a kijelzőn: `1250` |
| `C` | a kijelzőn: `0` |
| `0`, `0`, `7` | a kijelzőn: `7` (nincs vezető nulla) |
| `1`, `2`, `+`, `8`, `=` | `20` |
| `2`, `+`, `3`, `×`, `4`, `=` | `20` (balról jobbra számol, mint egy egyszerű zsebszámológép) |
| `7`, `÷`, `2`, `=` | `3` (egész osztás) |
| `5`, `÷`, `0`, `=` | `Hiba` |
| a *Hiba* után: `4` | a kijelzőn: `4` |
| elforgatod a telefont | a gombok szélesebbek és alacsonyabbak, de mind látszik |

**Továbbfejlesztési lehetőségek:**

- A műveleti gombok legyenek más színűek, mint a számgombok (`BackgroundColor`).
- Legyen `±` gomb, amely előjelet vált.
- Írd át `double` típusra, és vegyél fel tizedesvessző gombot. Figyelj: egy számban csak egy tizedesvessző lehet.

---

## 3.4 Regisztráció

**Cél:** hosszú űrlap, amely nem fér ki egy képernyőre, ezért görgethető; a végén ellenőrzés.

**UI-vázlat:**

<p class="figure"><img src="img/ui_registration.svg" alt="Regisztráció" width="430"></p>

> **Új elem: `ScrollView`**
>
> Ha a tartalom nem fér ki, a tárolók maguktól **nem** görgetnek: ami kilóg, az egyszerűen nem látszik. A görgetést a `ScrollView` adja: egyetlen gyereke lehet (többnyire egy `VerticalStackLayout`), és azt teszi görgethetővé.
>
> Űrlapnál mindig használd. Ha most ki is fér minden, a képernyő-billentyűzet megjelenésekor a képernyő fele eltűnik, és fekvő helyzetben még kevesebb a hely.

> **Új elem: `DatePicker` és `Editor`**
>
> - A `DatePicker` dátumválasztó: koppintásra naptárat nyit. A választott dátum a `Date` tulajdonság. A típusa `DateTime?`, vagyis `null` is lehet, ezért ha számolni akarsz vele, előbb alakítsd dátummá: `DateTime birthday = birthdayDatePicker.Date ?? DateTime.Today;` (a `??` a 3.2 feladatból ismerős). A `MinimumDate` és a `MaximumDate` korlátozza a választható napokat.
> - Az `Editor` többsoros beviteli mező. Magasságot a `HeightRequest` ad neki.

> **WinFormsban:** a `DatePicker` megfelelője a `DateTimePicker` volt. A görgetést a `Panel` vagy a `Form` `AutoScroll` tulajdonsága adta.

**Felület:** új projekt `Registration` néven.

A `MainPage.xaml` gyökéreleme alatt a `ScrollView` áll, és minden mező azon belül van. Az első négy mező a 3.2 feladatból ismerős:

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             x:Class="Registration.MainPage"
             Title="Regisztráció">

    <ScrollView>

        <VerticalStackLayout Padding="24" Spacing="10">

            <Label Text="Név" />
            <Entry x:Name="nameEntry" />

            <Label Text="E-mail" />
            <Entry x:Name="emailEntry" Keyboard="Email" />

            <Label Text="Jelszó" />
            <Entry x:Name="passwordEntry" IsPassword="True" />

            <Label Text="Jelszó még egyszer" />
            <Entry x:Name="passwordAgainEntry" IsPassword="True" />
```

A folytatás a dátumválasztó, a többsoros mező, a feltételek kapcsolója és a gomb:

```xml
            <Label Text="Születési dátum" />
            <DatePicker x:Name="birthdayDatePicker"
                        HorizontalOptions="Start" />

            <Label Text="Bemutatkozás" />
            <Editor HeightRequest="120"
                    Placeholder="Írj magadról néhány mondatot!" />

            <HorizontalStackLayout Spacing="10">
                <Switch x:Name="termsSwitch" />
                <Label Text="Elfogadom a feltételeket"
                       VerticalOptions="Center" />
            </HorizontalStackLayout>

            <Button Text="Regisztráció"
                    HorizontalOptions="Fill"
                    Clicked="OnRegisterClicked" />

        </VerticalStackLayout>

    </ScrollView>

</ContentPage>
```

**Működés:**

1. A konstruktorban, az `InitializeComponent();` után: `birthdayDatePicker.MaximumDate = DateTime.Today;`. Jövőbeli születési dátum így nem választható.
2. A *Regisztráció* gomb sorban ellenőrzi a mezőket. Az első hibánál megjegyzi a hibaüzenetet; a végén, ha van hiba, felugró üzenetben mutatja.

```csharp
private async void OnRegisterClicked(object? sender, EventArgs e)
{
    string error = "";

    if (string.IsNullOrWhiteSpace(nameEntry.Text))
    {
        error = "A név nem lehet üres.";
    }
    else if (emailEntry.Text == null || !emailEntry.Text.Contains('@'))
    {
        error = "Az e-mail-cím hibás.";
    }
    else if (passwordEntry.Text == null || passwordEntry.Text.Length < 8)
    {
        error = "A jelszó legalább 8 karakter legyen.";
    }
    else if (passwordEntry.Text != passwordAgainEntry.Text)
    {
        error = "A két jelszó nem egyezik.";
    }
    else if (!termsSwitch.IsToggled)
    {
        error = "A feltételeket el kell fogadni.";
    }

    if (error != "")
    {
        await DisplayAlertAsync("Hiányos adatok", error, "Rendben");
        return;
    }

    await DisplayAlertAsync("Kész", $"Üdv, {nameEntry.Text!.Trim()}!", "Rendben");
}
```

**A teljes kód:** [`samples/Ch03/Registration`](samples/Ch03/Registration), benne: [`MainPage.xaml`](samples/Ch03/Registration/MainPage.xaml), [`MainPage.xaml.cs`, 12–45. sor](samples/Ch03/Registration/MainPage.xaml.cs#L12-L45).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| elindítod az appot | az űrlap alja nem látszik; ujjal (az emulátoron egérrel húzva) görgethető |
| a *Bemutatkozás* mezőbe koppintasz | megjelenik a billentyűzet, és a mező látható marad fölötte |
| a dátumra koppintasz | naptár nyílik; holnapi nap nem választható |
| üresen hagysz mindent, *Regisztráció* | *A név nem lehet üres.* |
| név és e-mail jó, jelszó `abc` | *A jelszó legalább 8 karakter legyen.* |
| a két jelszó eltér | *A két jelszó nem egyezik.* |
| minden jó, de a kapcsoló kikapcsolva | *A feltételeket el kell fogadni.* |
| minden jó | *Üdv, …!* a beírt névvel |
| elforgatod a telefont | az űrlap fekvő helyzetben is végiggörgethető |

**Továbbfejlesztési lehetőségek:**

- Csak 16 éven felüliek regisztrálhassanak: a `birthdayDatePicker.Date` alapján számold ki az életkort.
- Az `Editor` alatt egy felirat mutassa, hány karaktert írt be a felhasználó a megengedett 200-ból (`TextChanged`, `MaxLength`).

---

## 3.5 Egységes kinézet

**Cél:** az app gombjai és címei egyformán néznek ki, és a kinézetük egyetlen helyen állítható; az app sötét témában is olvasható.

**UI-vázlat:**

<p class="figure"><img src="img/ui_styled.svg" alt="Egységes kinézet" width="201"></p>

> **Új elem: erőforrás (resource) és `{StaticResource}`**
>
> Ha ugyanazt a színt tíz helyre beírod, és később meg kell változtatni, tíz helyen kell átírnod. Ehelyett a színt egyszer, névvel ellátva felveszed az oldal **erőforrásai** közé, és mindenhol a nevével hivatkozol rá:
>
> ```xml
> <Color x:Key="BrandColor">#14506B</Color>
> ...
> <Label TextColor="{StaticResource BrandColor}" />
> ```
>
> Az `x:Key` az erőforrás neve. A kapcsos zárójeles írásmód új: azt jelenti, hogy az attribútum értéke nem maga a szöveg, hanem **valami, amit ki kell keresni vagy ki kell számolni**. Ennek a neve jelölőkiterjesztés (markup extension). A következő fejezetekben a `{Binding}` ugyanilyen lesz.
>
> A színt megadhatod névvel (`White`, `DarkGreen`) vagy hexadecimális kóddal (`#14506B`), ahogy a weboldalaknál.

> **Új elem: stílus (`Style`)**
>
> A **stílus** tulajdonság-beállítások névvel ellátott csomagja. A `TargetType` mondja meg, milyen vezérlőre való, a `Setter` elemek pedig egy-egy tulajdonságot állítanak be.
>
> - Ha a stílusnak **van** `x:Key` neve, azt a vezérlőn kérni kell: `Style="{StaticResource TitleStyle}"`.
> - Ha **nincs** neve, az oldal minden ilyen típusú vezérlőjére magától érvényes.
>
> Amit a vezérlőn közvetlenül megadsz, az erősebb a stílusnál.

> **Új elem: világos és sötét téma (`AppThemeBinding`)**
>
> A telefonok világos és sötét témája között a felhasználó vált. Az `{AppThemeBinding Light=..., Dark=...}` kétféle értéket ad meg, és a rendszer azt használja, amelyik az éppen beállított témához tartozik.

> **WinFormsban:** stílus nem volt: minden vezérlőn külön állítottad be a színt és a betűt, vagy ciklussal jártad végig a vezérlőket. A weboldalaknál a CSS ugyanezt a szerepet tölti be, mint itt a stílus.

**Felület:** új projekt `Styled` néven. Az erőforrások a `ContentPage` elején állnak, a tartalom előtt:

```xml
<ContentPage.Resources>

    <Color x:Key="BrandColor">#14506B</Color>

    <Style x:Key="TitleStyle" TargetType="Label">
        <Setter Property="FontSize" Value="28" />
        <Setter Property="FontAttributes" Value="Bold" />
        <Setter Property="TextColor"
                Value="{AppThemeBinding Light={StaticResource BrandColor}, Dark=#8CC8E0}" />
        <Setter Property="HorizontalOptions" Value="Center" />
    </Style>

    <Style TargetType="Button">
        <Setter Property="BackgroundColor" Value="{StaticResource BrandColor}" />
        <Setter Property="TextColor" Value="White" />
        <Setter Property="CornerRadius" Value="22" />
        <Setter Property="HeightRequest" Value="44" />
    </Style>

</ContentPage.Resources>
```

A tartalom ezután rövid: a gombokon semmilyen formázás nincs, mégis egyformák, mert a név nélküli stílus mindegyikre érvényes.

```xml
<VerticalStackLayout Padding="24" Spacing="14">

    <Label Text="Üdv újra!"
           Style="{StaticResource TitleStyle}" />

    <Entry Placeholder="e-mail" Keyboard="Email" />
    <Entry Placeholder="jelszó" IsPassword="True" />

    <Button Text="Belépés" />
    <Button Text="Regisztráció" />

</VerticalStackLayout>
```

A sötét téma háttérszínét a gyökérelem adja meg, a `Title` után:

```xml
BackgroundColor="{AppThemeBinding Light=White, Dark=#1B2330}"
```

A cím színe ezért a stílusban is kétféle: a sötét kékeszöld fehér háttéren jól olvasható, a sötét háttérbe viszont beleveszne, ott világosabb árnyalat kell. A gombok színe maradhat, mert a fehér felirat a saját hátterükön áll.

> **Figyelem:** a név nélküli stílus **leváltja** a sablon gombstílusát, nem kiegészíti. Amit a sablon beállított, és te nem adsz meg újra, az elvész: például a gomb belső margója, és az is, hogy a gomb elszürkül, amikor a kód futás közben letiltja (`IsEnabled = false`).

> **Az egész appra érvényes stílusok.** Amit a `ContentPage.Resources` elembe írsz, az csak azon az egy oldalon él. A projekt `Resources\Styles` mappájában két fájl van: a `Colors.xaml` az app színeit, a `Styles.xaml` az összes vezérlő alapstílusát tartalmazza. Amit ott írsz át, az **minden oldalon** megváltozik. Nyisd meg a `Colors.xaml` fájlt, és keresd meg a `Primary` nevű színt: ettől lilák a sablon gombjai.

**A teljes kód:** [`samples/Ch03/Styled`](samples/Ch03/Styled), benne: [`MainPage.xaml`, 10–32. sor](samples/Ch03/Styled/MainPage.xaml#L10-L32).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| elindítod az appot | a cím nagy, félkövér, kékeszöld (világos témában); a két gomb egyforma, lekerekített |
| a `BrandColor` értékét átírod `#8B1E3F`-re, és mentesz | a cím és mindkét gomb színe egyszerre megváltozik |
| az egyik gombra ráírod: `BackgroundColor="Gray"` | csak az az egy gomb lesz szürke |
| az emulátoron a *Settings → Display → Dark theme* kapcsolót átváltod | az app háttere sötét, a cím világoskék lesz, és jól olvasható |
| a `Resources\Styles\Colors.xaml` fájlban átírod a `Primary` színt | a beviteli mezők kiemelése és a többi alapértelmezett szín is megváltozik |

**Továbbfejlesztési lehetőségek:**

- A gombok színe is függjön a témától: sötét témában legyen világosabb a hátterük és sötét a feliratuk.
- Készíts `HintStyle` néven stílust kis betűs, szürke segítő szövegekhez, és használd a gombok alatt.
- Vidd át a `BrandColor` színt és a gombstílust a `Colors.xaml`, illetve a `Styles.xaml` fájlba, hogy az app minden oldalán érvényes legyen.

---

## Gyakorló feladatok

1. **Profiloldal.** Fölül kör alakú kép, alatta név és egy mondatos bemutatkozás, alatta egy sorban három szám felirattal (*bejegyzés*, *követő*, *követett*). A három számot egy háromoszlopos `Grid` rendezze el egyforma szélesen.
2. **Telefontárcsázó.** Fölül kijelző, alatta 3×4-es rácsban a számok, a `*` és a `#`, legalul zöld *Hívás* gomb teljes szélességben. A gombok a kijelzőhöz fűzik a karakterüket; egy `⌫` gomb az utolsót törli (üres kijelzőnél ne történjen semmi). A számgomboknak egyetlen közös eseménykezelőjük legyen.
3. **Beállítások.** Görgethető oldal három keretezett (`Border`) csoporttal: *Értesítések* (három kapcsoló), *Megjelenés* (betűméret csúszka, alatta mintaszöveg, amely a csúszkát követi), *Fiók* (név, e-mail). Legalul *Mentés* gomb.
4. **Fizetés felosztása.** Kétoszlopos `Grid`: a számla összege, a résztvevők száma (`Stepper`, legalább 1), a borravaló százaléka (`Slider`). Legalul nagy betűkkel az egy főre jutó összeg, egész forintra felfelé kerekítve, a képernyő aljához igazítva.
5. **Mi a hiba?** Az alábbi rácsban a gomb nem a második sorba kerül, hanem ráül a feliratra. Miért?

```xml
<Grid RowDefinitions="Auto,Auto">
    <Label Text="Név" />
    <Button Text="OK" Grid.Column="1" />
</Grid>
```

> **Vizsgaremekhez**
>
> A mobil kliens értékelésénél számít, hogy az app különböző képernyőméreteken és elforgatva is használható-e. Három szokás, amely ezt szinte magától megoldja: űrlap mindig `ScrollView` elemben; fix szélesség helyett `Grid` csillagos oszlopokkal; a színek és a betűméretek stílusban, nem vezérlőnként.

---

# 04 – Listák és adatok

| | |
|---|---|
| **Témakör** | `CollectionView`; `ObservableCollection<T>`; saját osztály megjelenítése (`DataTemplate`, `{Binding}`); adatfájl az app csomagjában; keresés és szűrés; mentés a telefonra |
| **Előfeltétel** | saját osztály tulajdonságokkal; `List<T>`; LINQ (`Where`, `Select`, `OrderBy`, `Distinct`); szövegfájl beolvasása és darabolása (`Split`) |
| **Becsült idő** | 6–8 tanóra |

A legtöbb telefonos app képernyője egy lista: üzenetek, termékek, dalok, teendők. Ebben a fejezetben listát jelenítesz meg, előbb egyszerű szövegekből, aztán saját osztály objektumaiból, végül fájlból beolvasva, kereséssel és mentéssel.

---

## 4.1 Bevásárlólista

**Cél:** a felhasználó tételeket vesz fel egy listára, és a kijelölt tételt törölni tudja.

**UI-vázlat:**

<p class="figure"><img src="img/ui_shopping.svg" alt="Bevásárlólista" width="201"></p>

> **Új elem: `CollectionView`**
>
> A `CollectionView` görgethető listát jelenít meg. Az elemeit nem egyenként adod hozzá: az **`ItemsSource`** tulajdonságának átadsz egy gyűjteményt (collection), és a vezérlő annak minden elemét megjeleníti.
>
> - A `SelectionMode="Single"` bekapcsolja a kijelölést (alapból nincs). A kijelölt elem a `SelectedItem` tulajdonság; ha nincs kijelölés, az értéke `null`.
> - A `CollectionView` magától görget, ezért **ne tedd `ScrollView` vagy `VerticalStackLayout` elembe**: azokban végtelen magasnak hiszi magát, és nem görget. A jó helye egy `Grid` csillagos sora, amely megmondja neki, mennyi helye van.

> **Új elem: `ObservableCollection<T>`**
>
> Ha a `CollectionView` egy sima `List<string>` listát kap, akkor megjeleníti, de **nem veszi észre**, ha később új elemet adsz a listához. Az `ObservableCollection<T>` olyan lista, amely **szól a felületnek**, amikor elem kerül bele vagy törlődik belőle, és a `CollectionView` azonnal frissül.
>
> Ugyanúgy használod, mint a listát: `Add()`, `Remove()`, `Contains()`, `Count`, index. A névtere `System.Collections.ObjectModel`, ezért a fájl elejére kell: `using System.Collections.ObjectModel;`

> **WinFormsban:** a `CollectionView` megfelelője a `ListBox` volt, és az elemeket a `listBox.Items.Add()` hívással adtad hozzá. Itt az adat (a gyűjtemény) és a megjelenítése (a vezérlő) külön van: **az adatot módosítod, és a felület követi**. Ez a gondolat az egész fejezeten végigvonul.

**Felület:** új projekt `ShoppingList` néven. A középső sor csillagos: a lista megkapja az összes helyet a felső és az alsó sor között.

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             x:Class="ShoppingList.MainPage"
             Title="Bevásárlólista">

    <Grid Padding="16"
          RowDefinitions="Auto,*,Auto"
          ColumnDefinitions="*,Auto"
          RowSpacing="12"
          ColumnSpacing="8">

        <Entry Grid.Row="0" Grid.Column="0"
               x:Name="itemEntry"
               Placeholder="mit vegyünk?" />
        <Button Grid.Row="0" Grid.Column="1"
                Text="Hozzáad"
                Clicked="OnAddClicked" />

        <CollectionView Grid.Row="1" Grid.Column="0" Grid.ColumnSpan="2"
                        x:Name="itemsCollectionView"
                        SelectionMode="Single" />

        <Label Grid.Row="2" Grid.Column="0"
               x:Name="countLabel"
               Text="A lista üres."
               VerticalOptions="Center" />
        <Button Grid.Row="2" Grid.Column="1"
                Text="Töröl"
                Clicked="OnDeleteClicked" />

    </Grid>

</ContentPage>
```

**Működés:**

1. A tételeket egy `ObservableCollection<string>` mező tárolja. A konstruktor ezt adja át a `CollectionView` elemnek.

```csharp
ObservableCollection<string> items = new();

public MainPage()
{
    InitializeComponent();
    itemsCollectionView.ItemsSource = items;
}
```

2. A *Hozzáad* gomb üres szöveget nem vesz fel; ha a tétel már szerepel, felugró üzenetben szól. Egyébként a gyűjteményhez adja, és kiüríti a mezőt.

```csharp
private async void OnAddClicked(object? sender, EventArgs e)
{
    string item = itemEntry.Text?.Trim() ?? "";

    if (item == "")
    {
        return;
    }

    if (items.Contains(item))
    {
        await DisplayAlertAsync("Már szerepel", $"A listán már van: {item}", "Rendben");
        return;
    }

    items.Add(item);
    itemEntry.Text = "";
    UpdateCount();
}
```

3. A *Töröl* gomb a kijelölt tételt veszi ki a gyűjteményből, utána megszünteti a kijelölést. Enélkül a `SelectedItem` a már törölt tételre mutatna, és a következő *Töröl* nem szólna, hogy nincs kijelölés. Az `UpdateCount()` a darabszámot írja ki.

```csharp
private async void OnDeleteClicked(object? sender, EventArgs e)
{
    string? selected = (string?)itemsCollectionView.SelectedItem;

    if (selected == null)
    {
        await DisplayAlertAsync("Nincs kijelölés", "Előbb koppints egy elemre!", "Rendben");
        return;
    }

    items.Remove(selected);
    itemsCollectionView.SelectedItem = null;
    UpdateCount();
}

private void UpdateCount()
{
    if (items.Count == 0)
    {
        countLabel.Text = "A lista üres.";
    }
    else
    {
        countLabel.Text = $"{items.Count} tétel";
    }
}
```

Figyeld meg: a kód sehol nem nyúl az `itemsCollectionView` tartalmához. Csak az `items` gyűjteményt módosítja, a képernyő magától frissül.

**A teljes kód:** [`samples/Ch04/ShoppingList`](samples/Ch04/ShoppingList), benne: [`MainPage.xaml`](samples/Ch04/ShoppingList/MainPage.xaml), [`MainPage.xaml.cs`](samples/Ch04/ShoppingList/MainPage.xaml.cs) (a 4.5 feladat utáni állapot, tehát a fájlba mentés is benne van).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| elindítod az appot | üres lista, alul: *A lista üres.* |
| beírod: `kenyér`, *Hozzáad* | a tétel megjelenik, a mező kiürül, alul: *1 tétel* |
| üres mezővel: *Hozzáad* | semmi nem történik |
| újra beírod: `kenyér`, *Hozzáad* | felugró üzenet: *A listán már van: kenyér* |
| kijelölés nélkül: *Töröl* (ha a billentyűzet takarja a gombot, előbb zárd be a *vissza* gombbal) | felugró üzenet: *Előbb koppints egy elemre!* |
| egy tételre koppintasz, *Töröl* | a tétel eltűnik, a darabszám csökken |
| kijelölés nélkül még egyszer: *Töröl* | megint felugró üzenet: *Előbb koppints egy elemre!* |
| felveszel húsz tételt | a lista görgethető, a felső és az alsó sor a helyén marad |

**Továbbfejlesztési lehetőségek:**

- Az `Entry` elem `Completed` eseménye is vegye fel a tételt, hogy a billentyűzetről ne kelljen a gombhoz nyúlni.
- Legyen *Mindent töröl* gomb megerősítő kérdéssel (`items.Clear()`).
- Cseréld az `ObservableCollection<string>` típust `List<string>` típusra, és nézd meg, mi történik hozzáadáskor. Utána állítsd vissza.

---

## 4.2 Étlap

**Cél:** egy étterem étlapja: minden sorban az étel neve, alatta a kategóriája, jobbra az ára. Egy ételre koppintva felugró üzenet mutatja a részleteit.

**UI-vázlat:**

<p class="figure"><img src="img/ui_menu.svg" alt="Étlap" width="201"></p>

> **Új elem: tulajdonság elemként**
>
> Egy tulajdonság értéke nem mindig írható le egy idézőjelek közötti szöveggel: néha egy egész felületrészlet. Ilyenkor a tulajdonságot nem attribútumként, hanem **gyerekelemként** írod, `Típus.Tulajdonság` néven:
>
> ```xml
> <CollectionView>
>     <CollectionView.ItemTemplate>
>         ...
>     </CollectionView.ItemTemplate>
> </CollectionView>
> ```
>
> Ez ugyanazt jelenti, mintha `ItemTemplate="..."` attribútum volna, csak az értéke több soros. A 3.5 feladat `<ContentPage.Resources>` eleme is ilyen volt.

> **Új elem: sablon (`DataTemplate`) és `{Binding}`**
>
> Ha a lista elemei nem szövegek, hanem saját osztály objektumai, meg kell mondanod, **hogyan nézzen ki egy sor**. Ezt írja le a `DataTemplate`: egy kis felületrészlet, amelyet a `CollectionView` minden elemhez legyárt.
>
> A sablonon belül a **`{Binding Name}`** azt jelenti: ide az aktuális elem `Name` tulajdonságának értéke kerül. Ezt hívjuk adatkötésnek (data binding): a felület egy tulajdonsága össze van kötve az adat egy tulajdonságával.
>
> - Az **`x:DataType`** megmondja a fordítónak, milyen típusú elemeket rajzol a sablon. Így a fordító figyelmeztet (warning), ha elgépelted egy tulajdonság nevét. Mindig írd ki.
> - A saját osztályod nevét a XAML alapból nem ismeri. A gyökérelembe ezért felveszed a saját névteredet: `xmlns:local="clr-namespace:MenuCard"`, és az osztályra `local:Dish` néven hivatkozol.
> - A `StringFormat` formázza az értéket: `{Binding Price, StringFormat='{0} Ft'}` eredménye például `2400 Ft`.

> **WinFormsban:** a `ListBox` azt jelenítette meg, amit az osztály `ToString()` metódusa visszaadott: egy sor egy szöveg volt. A `DataTemplate` ennél sokkal többet tud: egy sorban bármennyi felirat, kép és gomb lehet, tetszőleges elrendezésben.

**Felület:** új projekt `MenuCard` néven. Előbb az osztály: a projekten jobb gomb → **Add → Class…** → `Dish.cs`.

```csharp
namespace MenuCard;

public class Dish
{
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public int Price { get; set; }
    public bool IsVegetarian { get; set; }
}
```

Az `= "";` kezdőérték azért kell, mert a null-ellenőrzés be van kapcsolva: e nélkül a fordító figyelmeztetne, hogy a szöveges tulajdonság értéke `null` maradhat.

A `MainPage.xaml`. Egy sor sablonja egy kis `Grid`: bal oldalon egymás alatt a név és a kategória, jobb oldalon, két soron át, az ár.

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             xmlns:local="clr-namespace:MenuCard"
             x:Class="MenuCard.MainPage"
             Title="Étlap">

    <CollectionView x:Name="dishesCollectionView"
                    SelectionMode="Single"
                    SelectionChanged="OnDishesSelectionChanged">

        <CollectionView.ItemTemplate>
            <DataTemplate x:DataType="local:Dish">

                <Grid Padding="16,10"
                      RowDefinitions="Auto,Auto"
                      ColumnDefinitions="*,Auto">

                    <Label Grid.Row="0" Grid.Column="0"
                           Text="{Binding Name}"
                           FontAttributes="Bold" />

                    <Label Grid.Row="1" Grid.Column="0"
                           Text="{Binding Category}"
                           FontSize="13"
                           TextColor="Gray" />

                    <Label Grid.Row="0" Grid.Column="1" Grid.RowSpan="2"
                           Text="{Binding Price, StringFormat='{0} Ft'}"
                           VerticalOptions="Center" />

                </Grid>

            </DataTemplate>
        </CollectionView.ItemTemplate>

    </CollectionView>

</ContentPage>
```

**Működés:**

1. Az ételek egyelőre a kódban állnak, egy listában. Itt elég a sima `List<Dish>`, mert futás közben nem változik. A konstruktor átadja a listát a `CollectionView` elemnek. A kijelölés változására a XAML iratkozik fel (`SelectionChanged`).

```csharp
List<Dish> dishes = new()
{
    new Dish { Name = "Gulyásleves", Category = "Leves", Price = 2400 },
    new Dish { Name = "Gombakrémleves", Category = "Leves", Price = 1900,
               IsVegetarian = true },
    new Dish { Name = "Rántott sajt", Category = "Főétel", Price = 3600,
               IsVegetarian = true },
    new Dish { Name = "Csirkepaprikás", Category = "Főétel", Price = 4200 },
    new Dish { Name = "Somlói galuska", Category = "Desszert", Price = 1800,
               IsVegetarian = true },
};

public MainPage()
{
    InitializeComponent();
    dishesCollectionView.ItemsSource = dishes;
}
```

2. Kijelöléskor felugró üzenet mutatja az étel nevét, árát, és azt, hogy húsmentes-e. A végén a kijelölést megszüntetjük, hogy ugyanarra az ételre újra rá lehessen koppintani.

```csharp
private async void OnDishesSelectionChanged(object? sender, SelectionChangedEventArgs e)
{
    Dish? dish = (Dish?)dishesCollectionView.SelectedItem;

    if (dish == null)
    {
        return;
    }

    string note = dish.IsVegetarian ? "Húsmentes étel." : "Húst tartalmaz.";
    await DisplayAlertAsync(dish.Name, $"{dish.Price} Ft\n{note}", "Rendben");

    dishesCollectionView.SelectedItem = null;
}
```

A kijelölés megszüntetése (`SelectedItem = null`) maga is kiváltja a `SelectionChanged` eseményt: ezért kell a metódus elején a `null` vizsgálat.

**A teljes kód:** [`samples/Ch04/MenuCard`](samples/Ch04/MenuCard), benne: [`Dish.cs`](samples/Ch04/MenuCard/Dish.cs), [`MainPage.xaml`](samples/Ch04/MenuCard/MainPage.xaml) (a 4.4 feladat utáni állapot, tehát a fájlból töltés és a keresés is benne van).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| elindítod az appot | öt sor; mindegyikben név félkövéren, alatta szürkén a kategória, jobbra az ár |
| a *Rántott sajt* sorra koppintasz | felugró üzenet: *3600 Ft*, *Húsmentes étel.* |
| bezárod, és újra ugyanarra koppintasz | az üzenet újra megjelenik |
| a XAML-ben a `{Binding Name}` helyére `{Binding Nev}` kerül | az app elindul, de a nevek helye üres; az *Error List* ablakban figyelmeztetés: *MAUIG2045*, a `Dish` osztálynak nincs `Nev` tulajdonsága |

> **Tipp: legyen hiba a figyelmeztetésből.** Egy figyelmeztetés könnyen elkerüli a figyelmedet, az elgépelt kötés pedig csak annyit mutat, hogy valami üres. Ha a projektfájl (`.csproj`) első `PropertyGroup` elemébe felveszed ezt a sort, az elgépelt név megállítja a fordítást:
>
> ```xml
> <WarningsAsErrors>$(WarningsAsErrors);MAUIG2045</WarningsAsErrors>
> ```

**Továbbfejlesztési lehetőségek:**

- A húsmentes ételek sorában jelenjen meg egy zöld *V* betű. Ehhez egy `Label` kell, amelynek az `IsVisible` tulajdonsága az `IsVegetarian` tulajdonsághoz van kötve.
- A sorok kerüljenek lekerekített keretbe (`Border`), köztük legyen kis hézag (`Margin`).

---

## 4.3 Étlap fájlból

**Cél:** az étlap nem a kódban áll, hanem egy adatfájlban, amely az appal együtt települ a telefonra.

> **Új elem: adatfájl az app csomagjában (`Resources\Raw`)**
>
> WinFormsban az adatfájl a projekt `data` mappájában volt, és a program relatív útvonalon érte el. Telefonon ez nem megy: az app egyetlen csomagfájlként települ, és **nincs mellette mappa**, amelyben keresgélhetne.
>
> Az adatfájl helye a projekt **`Resources\Raw`** mappája. Ami ide kerül, azt a fordító becsomagolja az appba, és a kódból a nevével nyitható meg:
>
> ```csharp
> using Stream stream = await FileSystem.OpenAppPackageFileAsync("dishes.csv");
> using StreamReader reader = new(stream);
> ```
>
> Innentől a `StreamReader` ugyanaz, amit ismersz. A `using` kulcsszó a sor elején gondoskodik róla, hogy a fájl a metódus végén bezáródjon.
>
> Az app csomagja **csak olvasható**: ide menteni nem lehet. A mentésről a 4.5 feladat szól.

> **Új elem: `OnAppearing`**
>
> A konstruktorban nem használhatsz `await` kulcsszót. Ami az oldal megjelenésekor történjen, és várakozással jár (fájl, hálózat), annak a helye az **`OnAppearing()`** metódus: ezt a rendszer hívja meg minden alkalommal, amikor az oldal láthatóvá válik.
>
> A metódust nem te találod ki, hanem a `ContentPage` osztályé: te **felülírod** (override). Kezdd el gépelni: `override`, szóköz, és a Visual Studio felkínálja.
>
> Mivel többször is lefuthat, ügyelni kell rá, hogy az adatot csak egyszer töltsd be.

> **WinFormsban:** erre a `Form` `Load` eseményét használtad. A különbség: a `Load` egyszer fut le, az `OnAppearing()` viszont minden megjelenéskor, ebben inkább az `Activated` eseményre hasonlít.

> **Új elem: saját `async` metódus**
>
> A recept harmadik lépése: ha a saját metódusodban `await` áll, és nem eseménykezelő, akkor a `void` helyére **`Task`** kerül, a neve végére pedig az `Async` szó. Az ilyen metódust is `await` kulcsszóval hívod:
>
> ```csharp
> private async Task LoadDishesAsync() { ... }
> ...
> await LoadDishesAsync();
> ```

**Adatfájl:** [`dishes.csv`](data/dishes.csv), UTF-8 kódolású, az első sora fejléc, az elválasztó vessző. A [kiadási oldalról](https://github.com/JuhaszZoltan/DotNetMaui2026/releases/latest) letölthető `DotNetMauiFiles…` zip fájl `data` mappájában is ott van; másold a projekt `Resources\Raw` mappájába.

```text
name,category,price,vegetarian
Gulyásleves,Leves,2400,false
Gombakrémleves,Leves,1900,true
…
```

A fájl 15 ételt tartalmaz négy kategóriában (*Leves*, *Főétel*, *Desszert*, *Ital*). Van benne két azonos árú leves és két azonos árú főétel, hogy a rendezésnél legyen holtverseny, és több ékezetes név.

**Felület:** a `MainPage.xaml` nem változik.

**Működés:**

1. A `dishes` lista üresen indul, a konstruktorból kikerül az `ItemsSource` beállítása.

```csharp
List<Dish> dishes = new();

public MainPage()
{
    InitializeComponent();
}
```

2. Az `OnAppearing()` az első megjelenéskor betölti az adatokat, és csak utána adja át a listát a `CollectionView` elemnek.

```csharp
protected override async void OnAppearing()
{
    base.OnAppearing();

    if (dishes.Count == 0)
    {
        await LoadDishesAsync();
        dishesCollectionView.ItemsSource = dishes;
    }
}
```

3. A `LoadDishesAsync()` egyben beolvassa a fájlt, sorokra bontja, az első sort (a fejlécet) kihagyja, a többiből `Dish` objektumot készít.

```csharp
private async Task LoadDishesAsync()
{
    using Stream stream = await FileSystem.OpenAppPackageFileAsync("dishes.csv");
    using StreamReader reader = new(stream);

    string text = await reader.ReadToEndAsync();
    string[] lines = text.Split('\n', StringSplitOptions.RemoveEmptyEntries);

    foreach (string line in lines.Skip(1))    // az első sor a fejléc
    {
        string[] parts = line.Trim().Split(',');

        dishes.Add(new Dish
        {
            Name = parts[0],
            Category = parts[1],
            Price = int.Parse(parts[2]),
            IsVegetarian = bool.Parse(parts[3]),
        });
    }
}
```

A sor végéről a `Trim()` levágja a sortörés maradékát: a Windowson készült szövegfájlban a sorok végén két karakter áll (`\r\n`), és a `Split('\n')` csak az egyiket távolítja el.

**A teljes kód:** [`samples/Ch04/MenuCard`](samples/Ch04/MenuCard), benne: [`MainPage.xaml.cs`, 77–100. sor](samples/Ch04/MenuCard/MainPage.xaml.cs#L77-L100) (a 4.4 feladat utáni állapot).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| elindítod az appot | 15 étel jelenik meg, a lista görgethető |
| megnézed az ékezetes neveket | *Húsleves cérnametélttel*, *Túrógombóc* helyesen jelenik meg |
| a fájl nevét a kódban átírod `dish.csv`-re | az app indításkor hibával leáll: nincs ilyen fájl a csomagban |
| a *Házi limonádé* sorra koppintasz | *1100 Ft*, *Húsmentes étel.* |

**Továbbfejlesztési lehetőségek:**

- Vegyél fel a fájlba három új ételt, és nézd meg, megjelennek-e. Miért kell ehhez újrafordítani az appot?
- Mi történik, ha a fájl egyik sorában az ár helyén betűk állnak? Hogyan tennéd biztonságossá a beolvasást (`int.TryParse`)?

---

## 4.4 Keresés az étlapon

**Cél:** az étlap szűrhető: névre keresve, kategória szerint, és csak a húsmentes ételekre. Az eredmény ár szerint rendezett.

**UI-vázlat:**

<p class="figure"><img src="img/ui_menu_search.svg" alt="Keresés az étlapon" width="201"></p>

> **Új elem: `SearchBar`**
>
> A `SearchBar` keresőmező: olyan, mint az `Entry`, nagyító ikonnal és törlőgombbal. A beírt szöveg a `Text` tulajdonság, minden leütésre a `TextChanged` esemény fut le.

> **Új elem: szűrés LINQ-val**
>
> A szűrés receptje: az **összes** adat megmarad egy listában (`dishes`), és minden változáskor ebből készítesz egy **szűrt** listát, amelyet átadsz a `CollectionView` elemnek. Az eredeti listához nem nyúlsz.
>
> A szűrés maga az a LINQ, amit a konzolos programokból ismersz: `Where`, `OrderBy`, `ToList`.

> **Új elem: üres lista (`EmptyView`)**
>
> Az `EmptyView` azt adja meg, mi látsszon, ha a listának nincs eleme. Üres képernyő helyett a felhasználó megtudja, hogy a keresésnek nincs találata.

**Felület:** a `CollectionView` egy négysoros `Grid` harmadik sorába kerül. Fölötte a keresőmező és a két szűrő, alatta a találatok száma. A lista a régi attribútumait megtartja, a `SelectionChanged` eseménykezelőt is, ezért a koppintásra felugró üzenet továbbra is működik. A `MainPage.xaml` eleje:

```xml
<Grid RowDefinitions="Auto,Auto,*,Auto">

    <SearchBar Grid.Row="0"
               x:Name="searchBar"
               Placeholder="keresés az étlapon"
               TextChanged="OnFilterChanged" />

    <HorizontalStackLayout Grid.Row="1" Padding="16,0" Spacing="10">
        <Picker x:Name="categoryPicker"
                Title="Kategória"
                WidthRequest="150"
                SelectedIndexChanged="OnFilterChanged" />
        <Switch x:Name="vegetarianSwitch"
                Toggled="OnFilterChanged" />
        <Label Text="csak húsmentes"
               VerticalOptions="Center" />
    </HorizontalStackLayout>

    <CollectionView Grid.Row="2"
                    x:Name="dishesCollectionView"
                    SelectionMode="Single"
                    SelectionChanged="OnDishesSelectionChanged">
```

A sablon (`CollectionView.ItemTemplate`) ugyanaz, mint eddig. Utána, még a `CollectionView` elemen belül jön az üres lista szövege, majd a rács utolsó sora:

```xml
        <CollectionView.EmptyView>
            <Label Text="Nincs a keresésnek megfelelő étel."
                   Padding="16"
                   HorizontalOptions="Center" />
        </CollectionView.EmptyView>

    </CollectionView>

    <Label Grid.Row="3"
           x:Name="countLabel"
           Padding="16,8" />

</Grid>
```

**Működés:**

1. A XAML-ben a három szűrő változás-eseménye ugyanarra a metódusra iratkozik fel (`OnFilterChanged`), ahogy a 2.5 feladatban. Az osztály elején áll egy állandó is: `const string AllCategories = "Minden";`

```csharp
public MainPage()
{
    InitializeComponent();
}

private void OnFilterChanged(object? sender, EventArgs e)
{
    ApplyFilter();
}
```

2. Az `OnAppearing()` a betöltés után összegyűjti a kategóriákat (ismétlődés nélkül), eléjük teszi a *Minden* lehetőséget, és ezt adja a `Picker` elemnek. A `SelectedIndex = 0` beállítása kiváltja a `SelectedIndexChanged` eseményt, így az első szűrés magától lefut.

```csharp
protected override async void OnAppearing()
{
    base.OnAppearing();

    if (dishes.Count == 0)
    {
        await LoadDishesAsync();

        List<string> categories = dishes
            .Select(d => d.Category)
            .Distinct()
            .ToList();
        categories.Insert(0, AllCategories);

        categoryPicker.ItemsSource = categories;
        categoryPicker.SelectedIndex = 0;
    }
}
```

3. Az `ApplyFilter()` három feltétellel szűr, majd ár és azon belül név szerint rendez.

```csharp
private void ApplyFilter()
{
    string text = searchBar.Text?.Trim() ?? "";
    string category = (string?)categoryPicker.SelectedItem ?? AllCategories;

    List<Dish> result = dishes
        .Where(d => d.Name.Contains(text, StringComparison.OrdinalIgnoreCase))
        .Where(d => category == AllCategories || d.Category == category)
        .Where(d => !vegetarianSwitch.IsToggled || d.IsVegetarian)
        .OrderBy(d => d.Price)
        .ThenBy(d => d.Name)
        .ToList();

    dishesCollectionView.ItemsSource = result;
    countLabel.Text = $"Találat: {result.Count} / {dishes.Count}";
}
```

A `Contains()` második paramétere miatt a keresés nem különbözteti meg a kis- és nagybetűt, az ékezetesek között sem. Az üres keresőszöveget minden név tartalmazza, ezért üres mezőnél a névszűrő mindent átenged.

> **Jó tudni: a .NET ismeri a magyar kettős betűket**
>
> A nyelvi beállítást követő összehasonlítás magyar beállításnál a kettős betűt (*cs*, *dz*, *dzs*, *gy*, *ly*, *ny*, *sz*, *ty*, *zs*) **egyetlen betűnek** veszi. A *kőszívű* szóban így nincs *s*, csak *sz*. A hosszú kettős betű is egyben marad: a *ggy* két *gy*.
>
> Ha a `StringComparison` másik gyakori értékét, a `CurrentCultureIgnoreCase`-t írod a `Contains()` metódusba, akkor ugyanaz a kód a két platformon mást ad. A *Hideg meggyleves* keresése magyar beállítással:
>
> | Eddig beírtad | `CurrentCultureIgnoreCase`, Windows | ugyanaz Androidon | `OrdinalIgnoreCase` |
> |---|---|---|---|
> | `me` | megtalálja | megtalálja | megtalálja |
> | `meg` | **nem találja** | megtalálja | megtalálja |
> | `megg` | **nem találja** | megtalálja | megtalálja |
> | `meggy` | megtalálja | megtalálja | megtalálja |
> | `gy` | **nem találja** | megtalálja | megtalálja |
>
> Windowson tehát gépelés közben az étel eltűnik, majd visszatér. Ugyanígy nem találja a `kovác` a *Kovács* nevet, a `köz` pedig a *község* szót, pedig ott a *z* és az *s* két külön betű: a .NET csak a betűk sorrendjét nézi, a szó jelentését nem.
>
> Androidon is bele lehet futni: ha a kis- és nagybetű is számít (`CurrentCulture`), ott is ugyanezek a keresések maradnak találat nélkül.
>
> - **Kereséshez** az `OrdinalIgnoreCase` való: karakterről karakterre hasonlít, nyelvi szabályok nélkül, minden platformon ugyanúgy.
> - **Rendezéshez** a nyelvi szabály a jó, és az `OrderBy()` magától azt használja: magyar beállítással a *cukor* megelőzi a *csoki* szót, ahogy a szótárban.
> - A `Contains()` paraméter nélkül is karakterenként hasonlít, a `StartsWith()`, az `EndsWith()` és a szöveget kereső `IndexOf()` viszont a nyelvi beállítás szerint, Windowson és Androidon is: magyar beállítással a `"meggyleves".StartsWith("meg")` értéke `false`. Ezeknél is írd ki a második paramétert.
>
> Angol beállítással minden változat ugyanazt adja, ezért ez a hiba könnyen rejtve marad, amíg az app magyar beállítású készülékre nem kerül. Magyar nyelvű Windowson egy konzolos programban is kipróbálhatod.

**A teljes kód:** [`samples/Ch04/MenuCard`](samples/Ch04/MenuCard), benne: [`MainPage.xaml`](samples/Ch04/MenuCard/MainPage.xaml), [`MainPage.xaml.cs`, 42–59. sor](samples/Ch04/MenuCard/MainPage.xaml.cs#L42-L59).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| elindítod az appot | mind a 15 étel látszik, ár szerint növekvő sorrendben; alul: *Találat: 15 / 15* |
| megnézed az elejét | *Ásványvíz* (600 Ft), *Eszpresszó* (700 Ft), *Házi limonádé* (1100 Ft) |
| megnézed az azonos árú ételeket | az 1800 forintosak névsorban: *Somlói galuska*, *Túrógombóc* |
| beírod: `leves` | négy találat (a keresés a névben keres) |
| beírod: `LEVES` | ugyanaz a négy találat |
| beírod: `gy` | egy találat: *Hideg meggyleves* |
| törlöd a keresést; kategória: *Főétel* | öt találat |
| bekapcsolod a *csak húsmentes* kapcsolót | két találat: *Grillezett padlizsán*, *Rántott sajt* (mindkettő 3600 Ft) |
| az egyik találatra koppintasz | felugró üzenet az étel árával, ahogy eddig |
| beírod: `xyz` | *Nincs a keresésnek megfelelő étel.*, alul: *Találat: 0 / 15* |

**Képernyőkép:** a kész étlap az emulátoron: a teljes lista, keresés a `leves` szóra, és a *Főétel* kategória húsmentes tételei.

<p class="figure"><img class="shot" src="img/shot_menu.png" alt="Az étlap az emulátoron: teljes lista, keresés, szűrés" width="540"></p>

**Továbbfejlesztési lehetőségek:**

- Legyen egy második `Picker` a rendezéshez: ár szerint növekvő, ár szerint csökkenő, név szerint.
- Írd ki a találatok átlagárát is.
- A keresés a kategória nevében is keressen.

---

## 4.5 Megmaradó lista

**Cél:** a 4.1 feladat bevásárlólistája megmarad az app bezárása után is.

> **Új elem: az app saját mappája (`FileSystem.AppDataDirectory`)**
>
> Minden telefonos app kap a rendszertől egy **saját, írható mappát**, amelyet más app nem lát. Az útvonalát nem kell tudnod, mert platformonként más: a `FileSystem.AppDataDirectory` megadja. A fájl teljes útvonalát a `Path.Combine()` rakja össze:
>
> ```csharp
> string filePath = Path.Combine(FileSystem.AppDataDirectory, "shopping.txt");
> ```
>
> Ebben a mappában a megszokott fájlkezelés működik: `File.Exists()`, `File.ReadAllLines()`, `File.WriteAllLines()`, `StreamReader`, `StreamWriter`.
>
> Három dolgot jegyezz meg:
>
> - az első indításkor a fájl még nem létezik: olvasás előtt ellenőrizd;
> - ha a felhasználó eltávolítja az appot, a mappa a tartalmával együtt törlődik;
> - az app csomagjában lévő fájl (`Resources\Raw`) csak olvasható, a saját mappában lévő írható is.

> **Új elem: beállítások tárolása (`Preferences`)**
>
> Egy-egy apró értékhez (egy szám, egy szöveg, egy kapcsoló állása) nem kell fájl. A `Preferences` kulcs–érték párokat tárol:
>
> ```csharp
> Preferences.Set("user_name", "Boglárka");
> string name = Preferences.Get("user_name", "ismeretlen");
> ```
>
> A `Get()` második paramétere az alapértelmezett érték: ezt adja vissza, ha a kulcs alatt még nincs semmi. Jelszót és más titkot ne tárolj így.

> **WinFormsban:** a program a `data` mappába mentett, a `..\..\..\data` útvonalon. Telefonon nincs projektmappa: ott az app saját mappája tölti be ezt a szerepet.

**Felület:** a `ShoppingList` projekt `MainPage.xaml` fájlja nem változik.

**Működés:**

1. Az osztály elejére kerül a fájl útvonala és a beállítás kulcsa. A konstruktor a végén betölti a mentett tételeket, és a mező segítő szövegébe kiírja a legutóbb felvett tételt.

```csharp
const string LastItemKey = "last_item";

string filePath = Path.Combine(FileSystem.AppDataDirectory, "shopping.txt");

ObservableCollection<string> items = new();

public MainPage()
{
    InitializeComponent();
    itemsCollectionView.ItemsSource = items;

    LoadItems();
    itemEntry.Placeholder = Preferences.Get(LastItemKey, "mit vegyünk?");
}
```

2. A `LoadItems()` soronként beolvassa a fájlt, ha létezik. A `SaveItems()` a teljes gyűjteményt kiírja, soronként egy tételt.

```csharp
private void LoadItems()
{
    if (!File.Exists(filePath))
    {
        return;
    }

    foreach (string line in File.ReadAllLines(filePath))
    {
        items.Add(line);
    }

    UpdateCount();
}

private void SaveItems()
{
    File.WriteAllLines(filePath, items);
}
```

3. Minden módosítás után menteni kell. A hozzáadásnál ez a három sor áll az eddigi `items.Add(item);` helyén; a törlésnél az `items.Remove(selected);` után jön a `SaveItems();` hívás.

```csharp
items.Add(item);
SaveItems();
Preferences.Set(LastItemKey, $"legutóbb: {item}");
```

**A teljes kód:** [`samples/Ch04/ShoppingList`](samples/Ch04/ShoppingList), benne: [`MainPage.xaml.cs`, 25–44. sor](samples/Ch04/ShoppingList/MainPage.xaml.cs#L25-L44).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| első indítás | üres lista, az app nem áll le hibával (a fájl még nem létezik) |
| felveszel három tételt, majd leállítod az appot (Shift+F5) és újraindítod | a három tétel megvan |
| törölsz egyet, majd az emulátoron bezárod az appot (a futó appok listájában felfelé lehúzva), és az ikonjával újra megnyitod | a törölt tétel nem jön vissza |
| megnézed a mező segítő szövegét | *legutóbb:* és az utoljára felvett tétel |
| az emulátoron eltávolítod az appot, majd újra futtatod | a lista üres |

**Továbbfejlesztési lehetőségek:**

- A tétel mellé lehessen mennyiséget is megadni. Ehhez saját `ShoppingItem` osztály kell, sablon a listához, és a fájlban soronként két adat, elválasztó karakterrel.
- Egy kapcsoló állása (például: *ábécérendben*) is maradjon meg két indítás között (`Preferences`).

---

## Gyakorló feladatok

1. **Osztálynévsor.** Egy `Entry` és egy gomb nevet vesz fel a listára; a lista mindig névsorban látszik. A lista alatt: hány név van, és melyik a leghosszabb.
2. **Filmlista.** Készíts `Movie` osztályt (`Title`, `Year`, `Genre`, `Rating`; az értékelés 1 és 10 közötti egész szám). Tíz filmet vegyél fel a kódban, és jelenítsd meg sablonnal: bal oldalon a cím és alatta az év és a műfaj, jobb oldalon nagy betűvel az értékelés.
3. **Filmlista fájlból.** Az előző feladat adatai kerüljenek `movies.csv` fájlba (elválasztó: pontosvessző). Legyen keresés cím szerint, szűrés műfaj szerint, és rendezés értékelés szerint csökkenő sorrendben.
4. **Jegyzetek.** Többsoros `Editor` mező és *Mentés* gomb: a jegyzet a lista elejére kerül a mentés időpontjával (`DateTime.Now`). A jegyzetek az app bezárása után is megmaradnak. A jegyzetben sortörés is lehet: ha a fájlban egy sor egy jegyzet, mentés előtt cseréld szóközre (`text.ReplaceLineEndings(" ")`). A kijelölt jegyzet megerősítő kérdés után törölhető.
5. **Kérdés.** Miért nem lehet az app saját adatait a `Resources\Raw` mappába menteni? És miért nem jó ötlet a `C:\data` mappa?

> **Vizsgaremekhez**
>
> A mobil kliens központi képernyője szinte biztosan egy lista lesz, amelynek az adatai a saját szerveretekről jönnek (07. fejezet). A lista megjelenítése viszont pontosan az, amit itt tanultál: osztály, sablon, `{Binding}`, `x:DataType`. Érdemes a sablont már most szépre megírni egy kódba írt mintalistával, és később csak az adat forrását cserélni.

---

# 05 – Data binding

| | |
|---|---|
| **Témakör** | adatkötés (data binding) két vezérlő között és adatobjektumhoz; `BindingContext`; ViewModel; `INotifyPropertyChanged`; parancs (`ICommand`); az MVVM minta |
| **Előfeltétel** | tulajdonság (`get`, `set`); a 04. fejezet `{Binding}` jelölése; lambda kifejezés |
| **Becsült idő** | 5–6 tanóra |

Eddig úgy dolgoztál, ahogy WinFormsban: a vezérlőnek nevet adtál, és az eseménykezelőben kézzel írtad át a tulajdonságait. Minden változásnál neked kellett gondoskodnod róla, hogy a képernyő kövesse az adatot. A 04. fejezet listáiban már láttál mást is: a sablonban a `{Binding Name}` magától kiírta az étel nevét.

Ez az adatkötés (data binding): **összekötöd a felület egy tulajdonságát az adat egy tulajdonságával, és a kettő együtt változik**. Ebben a fejezetben ezt terjesztjük ki az egész képernyőre. A fejezet végére a code-behind fájl szinte üres lesz.

> **Eddig így volt, innentől így lesz: adat és felület**
>
> | | Eddig (02–04. fejezet) | Ebben a fejezetben |
> |---|---|---|
> | **Hogyan kerül az adat a felületre?** | az eseménykezelő írja át a vezérlőt: `totalLabel.Text = …;` | adatkötés: `Text="{Binding Total}"` |
> | **Hogyan jut vissza, amit a felhasználó beír?** | az eseménykezelő olvassa ki: `billEntry.Text` | a kötés beírja a tulajdonságba |
> | **Mi történik koppintáskor?** | eseménykezelő: `Clicked="OnAddClicked"` | parancs: `Command="{Binding AddCommand}"` |
> | **Hol van a számolás?** | a code-behind fájlban | külön osztályban (ViewModel) |
> | **Kell-e név a vezérlőnek?** | igen, különben a kód nem éri el | nem: a kötés név nélkül is megtalálja az adatot |
>
> **Miért váltunk?** A kézi frissítésnél neked kell észben tartanod, mi mindent kell átírni, ha egy adat megváltozik; elég egy sort kifelejteni, és a képernyő mást mutat, mint az adat. A kötésnél ezt a rendszer végzi. A másik ok az 5.4 feladatban jön elő: ha a számolás nem a képernyő kódjában van, képernyő nélkül is kipróbálható, és a felület úgy rendezhető át, hogy a logikához nem kell nyúlni. Az iparban a MAUI-alkalmazások ezért így készülnek.

Ez a fejezet elvontabb az eddigieknél. Nem baj, ha elsőre nem áll össze minden: a 06–08. fejezet a 02–04. fejezet eszközeivel dolgozik tovább. A 09. fejezet záróprojektje viszont már erre a fejezetre épül, ezért érdemes időt szánnod rá.

---

## 5.1 Csúszka és felirat

**Cél:** egy minta szöveg betűmérete követi a csúszkát, a szövege pedig a beviteli mezőt. A code-behind fájlba egyetlen sort sem írsz.

**UI-vázlat:**

<p class="figure"><img src="img/ui_fontpreview.svg" alt="Betűméret" width="201"></p>

> **Új elem: kötés két vezérlő között**
>
> A `{Binding}` két dolgot kér: **honnan** vegye az értéket (forrás, source) és annak **melyik tulajdonságát** (útvonal, path).
>
> ```xml
> <Label FontSize="{Binding Value, Source={x:Reference sizeSlider}}" />
> ```
>
> Ez azt jelenti: a felirat betűmérete legyen mindig annyi, amennyi a `sizeSlider` nevű vezérlő `Value` tulajdonsága. Az `{x:Reference sizeSlider}` egy másik vezérlőre hivatkozik az `x:Name` neve alapján.
>
> Ha a csúszka elmozdul, a felirat **magától** frissül: nincs eseménykezelő, nincs `ValueChanged`.
>
> A `StringFormat` itt is használható: a `{0:F0}` tizedesjegyek nélkül, a `{0:F1}` egy tizedesjeggyel írja ki a számot.

**Felület:** új projekt `FontPreview` néven. A code-behind fájlban csak a konstruktor marad az `InitializeComponent();` hívással.

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             x:Class="FontPreview.MainPage"
             Title="Betűméret">

    <VerticalStackLayout Padding="24" Spacing="16">

        <Entry x:Name="textEntry"
               Text="Árvíztűrő tükörfúrógép" />

        <Slider x:Name="sizeSlider"
                Maximum="60"
                Minimum="10"
                Value="24" />

        <Label Text="{Binding Value,
                              Source={x:Reference sizeSlider},
                              StringFormat='Méret: {0:F0}'}" />

        <Label Text="{Binding Text, Source={x:Reference textEntry}}"
               FontSize="{Binding Value, Source={x:Reference sizeSlider}}" />

    </VerticalStackLayout>

</ContentPage>
```

> **Figyelj a sorrendre:** a `Slider` elemnél előbb a `Maximum`, aztán a `Minimum`, és a kettő után a `Value` álljon. A csúszka alapértelmezett felső határa 1: ha a `Minimum="10"` vagy a `Value="24"` fut le előbb, az érték egy pillanatra kívül esik a határokon. A MAUI mai változatai ezt helyrehozzák, a régebbiekben viszont hibát vagy rossz kezdőértéket okozhat.

**A teljes kód:** [`samples/Ch05/FontPreview`](samples/Ch05/FontPreview), benne: [`MainPage.xaml`](samples/Ch05/FontPreview/MainPage.xaml).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| elindítod az appot | a minta szöveg 24-es méretű, fölötte: *Méret: 24* |
| a csúszkát jobbra húzod | a szöveg húzás közben nő, a méret kiírása követi |
| a beviteli mezőbe írsz | a minta szöveg betűnként követi |
| megnézed a `MainPage.xaml.cs` fájlt | a konstruktoron kívül nincs benne kód |

**Továbbfejlesztési lehetőségek:**

- Egy `Switch` kapcsolja ki és be a minta szöveg láthatóságát: az `IsVisible` tulajdonságot kösd a kapcsoló `IsToggled` tulajdonságához.
- Egy második csúszka a szöveg elforgatását állítsa (`Rotation`, 0 és 360 között).

---

## 5.2 Útiköltség

**Cél:** három csúszkával beállítható az út hossza, az autó fogyasztása és a benzin ára; az app folyamatosan mutatja az út költségét. A számolás egy külön osztályba kerül, amely semmit nem tud a képernyőről.

**UI-vázlat:**

<p class="figure"><img src="img/ui_fuel.svg" alt="Útiköltség" width="201"></p>

> **Új elem: ViewModel és `BindingContext`**
>
> A képernyő adatait és a rajtuk végzett számolást egy külön osztályba tesszük. Ennek a neve **ViewModel**: a képernyő (view) modellje. Sima C# osztály tulajdonságokkal; nem ismeri a vezérlőket, és nincs benne se `Label`, se `Slider`.
>
> A képernyőt a **`BindingContext`** tulajdonság köti a ViewModelhez. Ez az alapértelmezett forrás: ha egy `{Binding}` nem ad meg külön forrást, a `BindingContext` objektumának tulajdonságát keresi.
>
> ```csharp
> BindingContext = new FuelViewModel();
> ```
>
> A gyökérelem `x:DataType="local:FuelViewModel"` attribútuma megmondja a fordítónak a ViewModel típusát, így az elgépelt tulajdonságnévre már fordításkor figyelmeztet, vagy a 4.2 feladat tippjével hibát jelez.

> **Új elem: `INotifyPropertyChanged`**
>
> Honnan tudja a képernyő, hogy a ViewModel egy tulajdonsága megváltozott? Onnan, hogy a ViewModel **szól neki**. A megállapodást egy **interfész** (interface) írja le: az `INotifyPropertyChanged`.
>
> Az **interfész** szerződés: felsorolja, mit kell tudnia egy osztálynak, és az osztály vállalja, hogy tudja. Az osztály neve után, kettőspont mögött áll: `class FuelViewModel : INotifyPropertyChanged`. Ez az interfész egyetlen dolgot kér: legyen az osztályban egy `PropertyChanged` nevű esemény.
>
> A képernyő feliratkozik erre az eseményre. Amikor a ViewModel kiváltja, és megmondja a megváltozott tulajdonság nevét, a képernyő újra kiolvassa azt a tulajdonságot.

> **Új elem: tulajdonság saját mezővel**
>
> Az eddigi tulajdonságaid így néztek ki: `public int Price { get; set; }`. Ez a rövid alak: a fordító egy rejtett mezőt készít hozzá. Ha a `set` ágban **mást is** akarsz csinálni (itt: szólni a képernyőnek), ki kell írnod a hosszú alakot saját mezővel:
>
> ```csharp
> double distance = 100;
>
> public double Distance
> {
>     get { return distance; }
>     set
>     {
>         distance = value;
>         OnPropertyChanged(nameof(Distance));
>     }
> }
> ```
>
> A `value` az az érték, amelyet a tulajdonságnak adnak. A `nameof(Distance)` a tulajdonság nevét adja szövegként (`"Distance"`), de úgy, hogy átnevezéskor a fordító követi.

> **Új elem: a kötés iránya**
>
> A `Label` szövege csak **olvassa** a ViewModel tulajdonságát. A `Slider` értéke **írja is**: ha a felhasználó elhúzza, az új érték bekerül a ViewModelbe. Ez a kétirányú kötés (two-way binding). A beviteli vezérlők értéke (`Slider.Value`, `Entry.Text`, `Switch.IsToggled`, `CheckBox.IsChecked`) alapból kétirányú, a többi egyirányú.

**Felület:** új projekt `FuelCost` néven. Előbb a ViewModel: új osztály `FuelViewModel.cs` néven. A fájl elejére kell: `using System.ComponentModel;`. Az osztály feje és az esemény:

```csharp
public class FuelViewModel : INotifyPropertyChanged
{
```

```csharp
public event PropertyChangedEventHandler? PropertyChanged;

private void OnPropertyChanged(string propertyName)
{
    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
```

A `?.Invoke` azt jelenti: csak akkor váltsd ki az eseményt, ha van, aki feliratkozott rá. Ez a hat sor minden ViewModelben ugyanaz.

A távolság tulajdonsága tízesre kerekít, és két tulajdonság változásáról szól: a saját magáéról és a költségéről, hiszen az is megváltozott.

```csharp
double distance = 100;

public double Distance
{
    get { return distance; }
    set
    {
        distance = Math.Round(value / 10) * 10;
        OnPropertyChanged(nameof(Distance));
        OnPropertyChanged(nameof(Cost));
    }
}
```

A másik két tulajdonság ugyanilyen. A `Cost` csak olvasható: nincs `set` ága, az értékét a másik háromból számolja.

```csharp
double consumption = 6.5;

public double Consumption
{
    get { return consumption; }
    set
    {
        consumption = Math.Round(value, 1);
        OnPropertyChanged(nameof(Consumption));
        OnPropertyChanged(nameof(Cost));
    }
}

double pricePerLiter = 600;

public double PricePerLiter
{
    get { return pricePerLiter; }
    set
    {
        pricePerLiter = Math.Round(value);
        OnPropertyChanged(nameof(PricePerLiter));
        OnPropertyChanged(nameof(Cost));
    }
}

public double Cost
{
    get { return distance / 100 * consumption * pricePerLiter; }
}
```

A `MainPage.xaml`. Egyetlen vezérlőnek sincs neve, mert a kód egyikre sem hivatkozik.

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             xmlns:local="clr-namespace:FuelCost"
             x:Class="FuelCost.MainPage"
             x:DataType="local:FuelViewModel"
             Title="Útiköltség">

    <VerticalStackLayout Padding="24" Spacing="10">

        <Label Text="{Binding Distance, StringFormat='Távolság: {0:F0} km'}" />
        <Slider Maximum="1000" Minimum="0"
                Value="{Binding Distance}" />

        <Label Text="{Binding Consumption, StringFormat='Fogyasztás: {0:F1} l/100 km'}" />
        <Slider Maximum="15" Minimum="3"
                Value="{Binding Consumption}" />

        <Label Text="{Binding PricePerLiter, StringFormat='Benzinár: {0:F0} Ft/l'}" />
        <Slider Maximum="900" Minimum="400"
                Value="{Binding PricePerLiter}" />

        <Label Text="{Binding Cost, StringFormat='Az út ára: {0:F0} Ft'}"
               FontSize="28"
               Margin="0,20,0,0" />

    </VerticalStackLayout>

</ContentPage>
```

**Működés:** a code-behind fájl teljes tartalma:

```csharp
namespace FuelCost;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        BindingContext = new FuelViewModel();
    }
}
```

Kövesd végig, mi történik, amikor a felhasználó elhúzza a távolság csúszkáját:

1. a `Slider` új értéke a kétirányú kötésen át a ViewModel `Distance` tulajdonságának `set` ágába kerül;
2. a `set` ág kerekít, eltárolja az értéket, és kétszer kiváltja a `PropertyChanged` eseményt: a `Distance` és a `Cost` nevével;
3. a képernyő újra kiolvassa a két tulajdonságot, és frissíti a hozzájuk kötött feliratokat. A csúszka is visszakapja a kerekített értéket, ezért ugrál tízesével.

**A teljes kód:** [`samples/Ch05/FuelCost`](samples/Ch05/FuelCost), benne: [`FuelViewModel.cs`](samples/Ch05/FuelCost/FuelViewModel.cs), [`MainPage.xaml`](samples/Ch05/FuelCost/MainPage.xaml).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| elindítod az appot | *Távolság: 100 km*, *Fogyasztás: 6.5 l/100 km*, *Benzinár: 600 Ft/l*, *Az út ára: 3900 Ft* |
| a távolságot 220 km-re húzod | *Az út ára: 8580 Ft* |
| a távolság csúszkáját lassan húzod | az érték tízesével változik |
| a távolságot 0-ra húzod | *Az út ára: 0 Ft* |
| a `set` ágból kitörlöd az `OnPropertyChanged(nameof(Cost));` sort, és újraindítod | a távolság felirata változik, de az út ára nem követi |

A tizedesjel a telefon nyelvi beállításától függ: angol nyelvű emulátoron `6.5`, magyarra állított telefonon `6,5` jelenik meg.

**Továbbfejlesztési lehetőségek:**

- Egy `Stepper` adja meg, hányan utaznak; a ViewModel számolja ki az egy főre jutó költséget is.
- Egy `Switch` jelezze, hogy oda-vissza útról van szó: ilyenkor a költség duplázódik.
- Írd meg ugyanezt az appot a 02. fejezet módszerével, nevekkel és eseménykezelőkkel. Melyik változatban könnyebb új mezőt felvenni?

---

## 5.3 Gomb parancsra

**Cél:** a 2.2 feladat számlálója ViewModellel: a gombok nem eseménykezelőt hívnak, hanem a ViewModel parancsait. A *Nullázás* gomb magától letilt, ha a számláló nullán áll.

**UI-vázlat:**

<p class="figure"><img src="img/ui_counter_mvvm.svg" alt="Számláló parancsokkal" width="201"></p>

> **Új elem: parancs (`ICommand`, `Command`)**
>
> Az adatot már a ViewModel tárolja, de a gomb `Clicked` eseménykezelője még a code-behind fájlban volna. A **parancs** (command) arra való, hogy a gomb közvetlenül a ViewModel egy metódusát hívja.
>
> - A ViewModelben a parancs egy `ICommand` típusú tulajdonság. Az értéke egy `Command` objektum, amelynek megadod, melyik metódust futtassa: `AddCommand = new Command(Add);`
> - A XAML-ben a gomb `Command` tulajdonságát kötöd hozzá: `Command="{Binding AddCommand}"`.
> - A **`CommandParameter`** értéket ad át a metódusnak. Így több gomb használhatja ugyanazt a parancsot más-más értékkel. Ilyenkor a parancs típusa `Command<string>`, a metódus pedig egy `string` paramétert kap.
> - A `Command` második paramétere egy `bool` értéket adó metódus lehet: **végrehajtható-e** most a parancs. Ha `false`, a gomb magától letilt. Amikor a válasz megváltozhat, szólni kell a parancsnak: `ChangeCanExecute()`.
>
> A névtér: `using System.Windows.Input;`

**Felület:** új projekt `CounterMvvm` néven. A `CounterViewModel.cs` osztály eleje (az esemény és az `OnPropertyChanged()` metódus) ugyanaz, mint az előző feladatban, a `using System.ComponentModel;` mellé pedig a `using System.Windows.Input;` is kell. A számláló tulajdonsága minden változáskor szól a nullázó parancsnak is:

```csharp
int count = 0;

public int Count
{
    get { return count; }
    set
    {
        count = value;
        OnPropertyChanged(nameof(Count));
        resetCommand.ChangeCanExecute();
    }
}
```

A két parancs és a metódusaik. A `resetCommand` mező azért kell külön, mert a `ChangeCanExecute()` metódus a `Command` osztályé, az `ICommand` nem ismeri.

```csharp
Command resetCommand;

public ICommand AddCommand { get; }
public ICommand ResetCommand { get { return resetCommand; } }

public CounterViewModel()
{
    AddCommand = new Command<string>(Add);
    resetCommand = new Command(Reset, CanReset);
}

private void Add(string step)
{
    Count += int.Parse(step);
}

private void Reset()
{
    Count = 0;
}

private bool CanReset()
{
    return Count != 0;
}
```

A `MainPage.xaml`:

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             xmlns:local="clr-namespace:CounterMvvm"
             x:Class="CounterMvvm.MainPage"
             x:DataType="local:CounterViewModel"
             Title="Számláló">

    <VerticalStackLayout Padding="30" Spacing="20">

        <Label Text="{Binding Count}"
               FontSize="64"
               HorizontalOptions="Center" />

        <Button Text="+1"
                Command="{Binding AddCommand}"
                CommandParameter="1" />

        <Button Text="+10"
                Command="{Binding AddCommand}"
                CommandParameter="10" />

        <Button Text="Nullázás"
                Command="{Binding ResetCommand}" />

    </VerticalStackLayout>

</ContentPage>
```

**Működés:** a code-behind fájlban a konstruktor két sora: `InitializeComponent();` és `BindingContext = new CounterViewModel();`. Más kód nincs benne.

**A teljes kód:** [`samples/Ch05/CounterMvvm`](samples/Ch05/CounterMvvm), benne: [`CounterViewModel.cs`](samples/Ch05/CounterMvvm/CounterViewModel.cs), [`MainPage.xaml`](samples/Ch05/CounterMvvm/MainPage.xaml).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| elindítod az appot | a számláló 0, a *Nullázás* gomb le van tiltva |
| *+1* | a számláló 1, a *Nullázás* gomb használható |
| *+10* kétszer | a számláló 21 |
| *Nullázás* | a számláló 0, a gomb újra letilt |

**Továbbfejlesztési lehetőségek:**

- Legyen *−1* gomb is ugyanazzal a paranccsal: `CommandParameter="-1"`.
- A számláló ne mehessen 100 fölé: a hozzáadó parancs is kapjon feltételt.

---

## 5.4 Teendőlista

**Cél:** teendők felvétele, kipipálása, a kész teendők törlése. Lista, kötés és parancs együtt.

**UI-vázlat:**

<p class="figure"><img src="img/ui_todo.svg" alt="Teendőlista" width="201"></p>

> **Új elem: az MVVM minta**
>
> Amit az előző két feladatban csináltál, annak neve van: **MVVM** (Model–View–ViewModel). Három részre osztja az appot:
>
> | Rész | Mi tartozik ide? | Ebben a feladatban |
> |---|---|---|
> | **Model** | az adatok osztályai | `TodoItem` |
> | **View** | a képernyő: a XAML | `MainPage.xaml` |
> | **ViewModel** | a képernyő állapota és műveletei | `TodoViewModel` |
>
> A View ismeri a ViewModelt (hozzá van kötve), a ViewModel viszont **nem ismeri** a View-t. Ennek két haszna van: a ViewModel képernyő nélkül is kipróbálható (unit teszt írható hozzá), és a képernyő kinézete átalakítható úgy, hogy a logikához nem kell nyúlni.
>
> Mikor érdemes? Egy kétgombos képernyőnél a code-behind egyszerűbb. Amint a képernyőn sok, egymástól függő adat van, az MVVM átláthatóbb. A szakmában a MAUI-alkalmazások túlnyomó része így készül.

**Felület:** új projekt `Todo` néven. A modell, `TodoItem.cs`:

```csharp
namespace Todo;

public class TodoItem
{
    public string Title { get; set; } = "";
    public bool IsDone { get; set; }
}
```

A `TodoViewModel.cs` állapota: a teendők gyűjteménye, az új teendő szövege (ehhez van kötve a beviteli mező), és az összegző szöveg. Három `using` kell a fájl elejére: `System.Collections.ObjectModel`, `System.ComponentModel`, `System.Windows.Input`.

```csharp
public ObservableCollection<TodoItem> Items { get; } = new();

string newTitle = "";

public string NewTitle
{
    get { return newTitle; }
    set
    {
        newTitle = value;
        OnPropertyChanged(nameof(NewTitle));
    }
}

public string Summary
{
    get { return Items.Count == 0 ? "Nincs teendő." : $"{Items.Count} teendő"; }
}
```

A két parancs. Az `Add()` a `NewTitle` tulajdonságból olvassa az új teendő szövegét, és a végén kiüríti: a kétirányú kötés miatt ettől a beviteli mező is kiürül. A `RemoveDone()` előbb összegyűjti a kész teendőket, és csak utána törli őket: egy gyűjteményből nem lehet törölni, miközben éppen bejárod.

```csharp
public ICommand AddCommand { get; }
public ICommand RemoveDoneCommand { get; }

public TodoViewModel()
{
    AddCommand = new Command(Add);
    RemoveDoneCommand = new Command(RemoveDone);
}

private void Add()
{
    string title = NewTitle.Trim();

    if (title == "")
    {
        return;
    }

    Items.Add(new TodoItem { Title = title });
    NewTitle = "";
    OnPropertyChanged(nameof(Summary));
}

private void RemoveDone()
{
    List<TodoItem> doneItems = Items.Where(i => i.IsDone).ToList();

    foreach (TodoItem item in doneItems)
    {
        Items.Remove(item);
    }

    OnPropertyChanged(nameof(Summary));
}
```

A `MainPage.xaml` eleje a beviteli sor. Az `Entry` elem `ReturnCommand` tulajdonsága a billentyűzet *Kész* gombjára futtatja a parancsot, tehát ugyanazt, amit a *Hozzáad* gomb.

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             xmlns:local="clr-namespace:Todo"
             x:Class="Todo.MainPage"
             x:DataType="local:TodoViewModel"
             Title="Teendők">

    <Grid Padding="16"
          RowDefinitions="Auto,*,Auto"
          ColumnDefinitions="*,Auto"
          RowSpacing="12"
          ColumnSpacing="8">

        <Entry Grid.Row="0" Grid.Column="0"
               Text="{Binding NewTitle}"
               Placeholder="új teendő"
               ReturnCommand="{Binding AddCommand}" />
        <Button Grid.Row="0" Grid.Column="1"
                Text="Hozzáad"
                Command="{Binding AddCommand}" />
```

Középen a lista; az `ItemsSource` tulajdonsága is kötés. A sablonban az `x:DataType` már a `TodoItem`: a sablonon belül a `{Binding}` az aktuális teendő tulajdonságait látja.

```xml
        <CollectionView Grid.Row="1" Grid.Column="0" Grid.ColumnSpan="2"
                        ItemsSource="{Binding Items}">
            <CollectionView.ItemTemplate>
                <DataTemplate x:DataType="local:TodoItem">
                    <HorizontalStackLayout Spacing="8">
                        <CheckBox IsChecked="{Binding IsDone}" />
                        <Label Text="{Binding Title}"
                               VerticalOptions="Center" />
                    </HorizontalStackLayout>
                </DataTemplate>
            </CollectionView.ItemTemplate>
        </CollectionView>
```

Alul az összegzés és a törlés gombja:

```xml
        <Label Grid.Row="2" Grid.Column="0"
               Text="{Binding Summary}"
               VerticalOptions="Center" />
        <Button Grid.Row="2" Grid.Column="1"
                Text="Készek törlése"
                Command="{Binding RemoveDoneCommand}" />

    </Grid>

</ContentPage>
```

**Működés:** a code-behind fájlban a konstruktor két sora: `InitializeComponent();` és `BindingContext = new TodoViewModel();`.

A jelölőnégyzet kétirányú kötése a teendő `IsDone` tulajdonságába írja a pipát. A `TodoItem` osztálynak nem kell `INotifyPropertyChanged`, mert az értékét csak a képernyő változtatja, a kód nem.

**A teljes kód:** [`samples/Ch05/Todo`](samples/Ch05/Todo), benne: [`TodoViewModel.cs`](samples/Ch05/Todo/TodoViewModel.cs), [`MainPage.xaml`](samples/Ch05/Todo/MainPage.xaml).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| elindítod az appot | üres lista, alul: *Nincs teendő.* |
| beírod: `bevásárolni`, *Hozzáad* | megjelenik a teendő, a mező kiürül, alul: *1 teendő* |
| beírod: `edzés`, és a billentyűzeten *Kész* | a teendő felkerül, a gomb megnyomása nélkül |
| üres mezővel: *Hozzáad* | semmi nem történik |
| kipipálsz egy teendőt, majd *Készek törlése* | a kipipált eltűnik, a darabszám csökken |
| egyet sem pipálsz ki, *Készek törlése* | semmi nem változik |

**Képernyőkép:** az 5.2 és az 5.4 feladat kész appja az emulátoron.

<p class="figure"><img class="shot" src="img/shot_binding.png" alt="Útiköltség és teendőlista az emulátoron" width="360"></p>

**Továbbfejlesztési lehetőségek:**

- A teendők maradjanak meg az app bezárása után (4.5 feladat). A mentés és a betöltés a ViewModel dolga.
- Az összegzés mutassa azt is, hány teendő van kész. Ehhez a `TodoItem` osztálynak szólnia kell, ha az `IsDone` megváltozik, a ViewModelnek pedig figyelnie kell rá. Gondold végig, mielőtt nekilátsz: ez már nehezebb.
- Nézd meg a C függeléket: a `CommunityToolkit.Mvvm` csomaggal az ismétlődő sorok nagy része eltűnik.

---

## Gyakorló feladatok

1. **Színkeverő.** Három csúszka (piros, zöld, kék, 0–255) és egy nagy színes négyzet (`BoxView`). A ViewModel három egész számot (`int`) tárol, és van egy `Color` típusú, csak olvasható tulajdonsága: `Color.FromRgb(red, green, blue)`. A négyzet `Color` tulajdonsága ehhez van kötve. Az `int` itt számít: három `double` értéknél a `FromRgb()` 0 és 1 közötti számokat vár, vagyis már az 1 is teljes színerőt jelentene.
2. **Pizzarendelés ViewModellel.** Írd át a 2.5 feladatot: a méret, a feltét, a kiszállítás és a darabszám a ViewModel tulajdonságai, a végösszeg csak olvasható tulajdonság, a rendelés parancs, amely csak akkor hajtható végre, ha van méret kiválasztva. A ViewModel nem ismeri az oldalt, ezért az összegzés felugró üzenet helyett egy kötött feliratban jelenjen meg.
3. **Szavazás.** Három jelölt neve mellett egy-egy *Szavazok* gomb, ugyanazzal a paranccsal, a jelölt sorszámát átadó `CommandParameter` értékkel. Alul az állás és az, hogy ki vezet, vagy hogy holtverseny van az élen.
4. **Kérdések.** (a) Miért nem frissül a képernyő, ha a ViewModel tulajdonsága megváltozik, de a `set` ág nem hívja az `OnPropertyChanged()` metódust? (b) Miért nem kell `x:Name` a vezérlőknek az MVVM-es képernyőkön? (c) Mi a különbség az egyirányú és a kétirányú kötés között? Mondj mindkettőre egy-egy példát ebből a fejezetből.

> **Vizsgaremekhez**
>
> A vizsgaremek értékelésénél szempont a kód minősége és tagolása. Ha a mobil kliens képernyőinek logikája ViewModelekben van, az jól védhető: meg tudod mutatni, hol az adat, hol a megjelenítés, és a ViewModelhez unit teszt is írható. Ha a csapat ezt túl soknak érzi, a code-behind megoldás is elfogadható: működő, áttekinthető app többet ér, mint egy félig megértett minta.

---

# 06 – Több képernyő

| | |
|---|---|
| **Témakör** | `Shell` és `TabBar`: fülek; új oldal a projektben; közös adat az oldalak között; navigáció útvonallal (`GoToAsync`); adat átadása; visszalépés; modális oldal; `ToolbarItem` |
| **Előfeltétel** | a 04. fejezet (`CollectionView`, `ObservableCollection<T>`, mentés az app mappájába); LINQ (`Average`, `MaxBy`, `GroupBy`) |
| **Becsült idő** | 6–8 tanóra |

Eddig minden appod egyetlen képernyőből állt. Egy igazi alkalmazásban több van: lista, részletek, űrlap, beállítások. Ebben a fejezetben **egyetlen appot** építesz négy feladaton át: egy filmpolcot, amelyen a megnézett filmjeidet tartod számon. A végére négy képernyője lesz.

A 06–08. fejezet appjai újra eseménykezelőkkel, a code-behind fájlban készülnek, nem ViewModellel. **Miért?** Mert a navigáció, a hálózat és a kiadás önmagában is elég új dolog: így egyszerre csak egyre kell figyelned. A 09. fejezet záróprojektjében a kettő összeér: ott már minden oldal mögött ViewModel áll.

> **WinFormsban:** a második ablakot így nyitottad meg: `new FrmDetails().ShowDialog();`. Telefonon nincsenek ablakok: egyszerre egy **oldal** (page) látszik, és az app **navigál** az oldalak között. Az oldalak egymásra kerülnek, mint a kártyák egy pakliban: a *vissza* gomb a legfelsőt leveszi.

---

## 6.1 Filmpolc: két fül

**Cél:** az app alján két fül van, *Filmek* és *Statisztika*, és mindkettő a saját oldalát mutatja. Az oldalak egyelőre üresek.

**UI-vázlat:** (a tartalom a következő feladatban kerül az oldalakra)

<p class="figure"><img src="img/ui_movieshelf.svg" alt="Filmpolc: a két fül" width="430"></p>

> **Új elem: új oldal a projektben**
>
> Egy oldal két fájl, ahogy a `MainPage` is: egy `.xaml` és a hozzá tartozó `.xaml.cs`. Új oldalt így veszel fel: a *Solution Explorer* ablakban jobb gomb a projekten, *Add → New Item…*, a bal oldalon *.NET MAUI*, középen **.NET MAUI ContentPage (XAML)**. A név legyen a tartalomra utaló, `Page` végű: `MoviesPage.xaml`.
>
> **WinFormsban:** ugyanígy vettél fel új `Form` elemet. Ott a neve `Frm` előtagot kapott (`FrmDetails`), itt a `Page` szó a név végére kerül (`DetailsPage`).

> **Új elem: `Shell` és `TabBar`**
>
> Az `AppShell.xaml` fájlt az 1.3 feladatban már láttad: ez az app **váza**, itt áll, milyen oldalakból épül fel az alkalmazás. Egy oldalt a `ShellContent` elem vesz fel; a `ContentTemplate` mondja meg, melyik osztály az.
>
> Ha a `ShellContent` elemeket **`TabBar`** elembe teszed, mindegyikből egy fül lesz. A fül felirata a `Title`. Androidon a fülsor a képernyő alján van, Windowson felül.
>
> A `local:` előtag a saját névteredet jelenti: a gyökérelemben az `xmlns:local="clr-namespace:MovieShelf"` sor köti hozzá.
>
> **WinFormsban:** a füleket a `TabControl` adta, és minden fül tartalmát ugyanarra a `Form` elemre rajzoltad. Itt minden fül külön oldal, külön fájlban.

**Felület:**

1. Hozz létre új projektet `MovieShelf` néven.
2. Vegyél fel két új oldalt: `MoviesPage` és `StatsPage`.
3. Mindkét új oldalon írd át a gyökérelem `Title` tulajdonságát (`Filmek`, illetve `Statisztika`), és a sablon feliratát cseréld egy saját mondatra, például: `<Label Text="Itt lesznek a filmek." Padding="24" />`.
4. A sablon `MainPage.xaml` oldalára nincs többé szükség: töröld a *Solution Explorer* ablakban (a `.xaml.cs` fájl vele megy).
5. Az `AppShell.xaml` tartalma ez legyen:

```xml
<?xml version="1.0" encoding="UTF-8" ?>
<Shell xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
       xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
       xmlns:local="clr-namespace:MovieShelf"
       x:Class="MovieShelf.AppShell">

    <TabBar>

        <ShellContent Title="Filmek"
                      ContentTemplate="{DataTemplate local:MoviesPage}" />

        <ShellContent Title="Statisztika"
                      ContentTemplate="{DataTemplate local:StatsPage}" />

    </TabBar>

</Shell>
```

**Működés:** ebben a feladatban nincs C# kód. A füleket a `Shell` kezeli: ha a felhasználó egy fülre koppint, megjeleníti a hozzá tartozó oldalt.

**A teljes kód:** [`samples/Ch06/MovieShelf`](samples/Ch06/MovieShelf), benne: [`AppShell.xaml`](samples/Ch06/MovieShelf/AppShell.xaml) (a 6.4 feladat utáni állapot, a filmpolc mind a négy lépésével).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| elindítod az appot | a *Filmek* oldal látszik, alul két fül |
| a *Statisztika* fülre koppintasz | a másik oldal jelenik meg, a címsor *Statisztika* |
| vissza a *Filmek* fülre | újra az első oldal látszik |
| az `AppShell.xaml` fájlban elírod az egyik osztály nevét | az app le sem fordul: a hibaüzenet megnevezi az ismeretlen típust |

**Továbbfejlesztési lehetőségek:**

- Adj ikont a füleknek: a `ShellContent` elem `Icon` tulajdonsága egy képfájl neve a `Resources\Images` mappából (3.1 feladat).
- Vegyél fel egy harmadik fület *Névjegy* címmel: ki készítette az appot, és melyik verzió.
- Cseréld a `TabBar` elemet `FlyoutItem` elemekre, és nézd meg, mi történik: a fülek helyett oldalról behúzható menü jelenik meg.

---

## 6.2 Filmpolc: közös adat

**Cél:** a *Filmek* fül a filmek listáját mutatja, a *Statisztika* fül ugyanezekből az adatokból számol: hány film van, mennyi az átlagos értékelés, melyik a legjobb, és melyik műfajból hány darab van.

**UI-vázlat:** az előző feladat ábrája.

> **Új elem: `static` osztály, a közös adattár**
>
> Két oldalnak kell **ugyanazt** a listát látnia. Ha mindkettő saját listát hozna létre, nem tudnának egymás változásairól. A megoldás: a lista egy harmadik helyen lakik, amelyet mindkét oldal elér.
>
> A **`static`** osztályból nem készül példány (nincs `new`), a tagjait az osztály nevével éred el. Ilyet már sokat használtál: `Math.Round()`, `File.ReadAllLines()`, `Console.WriteLine()`. Egy `static` tulajdonságból az egész appban **egyetlen egy** van, ezért bármelyik oldal írja `MovieStore.Movies`, ugyanazt a gyűjteményt kapja.
>
> A szakmában erre a feladatra szolgáltatásosztályt (service) írnak, és a keretrendszerre bízzák, hogy eljuttassa az oldalakhoz. Erről a C függelék szól. Egy ekkora appban a `static` osztály tisztességes megoldás.

> **Új elem: `OnAppearing()`**
>
> Az oldal konstruktora **egyszer** fut le: amikor az oldal először megjelenik. Ha a felhasználó fület vált, majd visszajön, a konstruktor már nem fut újra. A statisztikának viszont minden megjelenéskor frissülnie kell, mert közben változhatott a lista.
>
> Erre való az `OnAppearing()` metódus: a keretrendszer **minden alkalommal** meghívja, amikor az oldal láthatóvá válik. Az `override` kulcsszó azt jelenti, hogy a `ContentPage` osztály meglévő metódusának a helyére a sajátodat írod; a `base.OnAppearing();` sor az eredetit is lefuttatja.
>
> **WinFormsban:** erre hasonlít a `Form` elem `Activated` eseménye.

**Felület:** először az adat. A `Movie.cs` osztály utolsó tulajdonsága csak olvasható: a lista második sorához rakja össze az évet és a műfajt.

```csharp
namespace MovieShelf;

public class Movie
{
    public string Title { get; set; } = "";
    public int Year { get; set; }
    public string Genre { get; set; } = "";
    public int Rating { get; set; }
    public string Note { get; set; } = "";

    public string Info => $"{Year} · {Genre}";
}
```

A `MovieStore.cs` a közös adattár: a filmek gyűjteménye és a fájl útvonala, ahová a polc mentődik. A fájl elejére kell: `using System.Collections.ObjectModel;`

```csharp
public static ObservableCollection<Movie> Movies { get; } = new();

static string filePath = Path.Combine(FileSystem.AppDataDirectory, "movies.txt");
```

A `Load()` betölti a filmeket. Ha még nincs mentett fájl (az app először indul), három mintafilmet tesz a polcra. A fájl sorai úgy épülnek fel, ahogy a `data` mappa adatfájljai: egy sor egy film, a mezőket pontosvessző választja el.

```csharp
public static void Load()
{
    if (Movies.Count > 0)
    {
        return;
    }

    if (!File.Exists(filePath))
    {
        Movies.Add(new Movie
        {
            Title = "Kontroll", Year = 2003, Genre = "thriller", Rating = 8,
        });
        Movies.Add(new Movie
        {
            Title = "Macskafogó", Year = 1986, Genre = "animáció", Rating = 9,
        });
        Movies.Add(new Movie
        {
            Title = "A tanú", Year = 1969, Genre = "szatíra", Rating = 9,
        });
        return;
    }

    foreach (string line in File.ReadAllLines(filePath))
    {
        string[] parts = line.Split(';');

        Movies.Add(new Movie
        {
            Title = parts[0],
            Year = int.Parse(parts[1]),
            Genre = parts[2],
            Rating = int.Parse(parts[3]),
            Note = parts[4],
        });
    }
}
```

A `Save()` a teljes listát kiírja. Egyelőre senki nem hívja meg, a következő két feladatban lesz rá szükség.

```csharp
public static void Save()
{
    List<string> lines = Movies
        .Select(m => $"{m.Title};{m.Year};{m.Genre};{m.Rating};{m.Note}")
        .ToList();

    File.WriteAllLines(filePath, lines);
}
```

A `MoviesPage.xaml` egy lista a 4.2 feladatból ismert módon, saját sablonnal. A kijelölést (`SelectionMode`) már most bekapcsoljuk, a következő feladatban lesz szerepe.

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             xmlns:local="clr-namespace:MovieShelf"
             x:Class="MovieShelf.MoviesPage"
             Title="Filmek">

    <CollectionView x:Name="moviesCollectionView"
                    SelectionMode="Single">

        <CollectionView.ItemTemplate>
            <DataTemplate x:DataType="local:Movie">

                <Grid Padding="16,10"
                      RowDefinitions="Auto,Auto"
                      ColumnDefinitions="*,Auto">

                    <Label Grid.Row="0" Grid.Column="0"
                           Text="{Binding Title}"
                           FontAttributes="Bold" />

                    <Label Grid.Row="1" Grid.Column="0"
                           Text="{Binding Info}"
                           FontSize="13"
                           TextColor="Gray" />

                    <Label Grid.Row="0" Grid.Column="1" Grid.RowSpan="2"
                           Text="{Binding Rating, StringFormat='{0}/10'}"
                           FontSize="20"
                           VerticalOptions="Center" />

                </Grid>

            </DataTemplate>
        </CollectionView.ItemTemplate>
```

Az `EmptyView` azt adja meg, mi látsszon, ha a lista üres:

```xml
        <CollectionView.EmptyView>
            <Label Text="Még nincs film a polcon."
                   Padding="16"
                   HorizontalOptions="Center" />
        </CollectionView.EmptyView>

    </CollectionView>

</ContentPage>
```

A `StatsPage.xaml` három felirat és egy egyszerű lista a műfajoknak:

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             x:Class="MovieShelf.StatsPage"
             Title="Statisztika">

    <Grid Padding="24"
          RowDefinitions="Auto,Auto,Auto,Auto,*"
          RowSpacing="10">

        <Label Grid.Row="0" x:Name="countLabel" FontSize="20" />
        <Label Grid.Row="1" x:Name="averageLabel" />
        <Label Grid.Row="2" x:Name="bestLabel" />

        <Label Grid.Row="3"
               Text="Műfajok"
               FontAttributes="Bold"
               Margin="0,16,0,0" />

        <CollectionView Grid.Row="4" x:Name="genresCollectionView" />

    </Grid>

</ContentPage>
```

**Működés:**

1. A `MoviesPage` konstruktorában az `InitializeComponent();` sor után töltsd be a filmeket, és add át a gyűjteményt a listának:

   ```csharp
   MovieStore.Load();
   moviesCollectionView.ItemsSource = MovieStore.Movies;
   ```

2. A `StatsPage` oldalon a számolás az `OnAppearing()` metódusba kerül. A LINQ-kifejezések ismerősek: átlag, legnagyobb elem, csoportosítás. A fájl elejére kell: `using System.Collections.ObjectModel;`

```csharp
protected override void OnAppearing()
{
    base.OnAppearing();

    ObservableCollection<Movie> movies = MovieStore.Movies;

    countLabel.Text = $"{movies.Count} film a polcon";

    if (movies.Count == 0)
    {
        averageLabel.Text = "";
        bestLabel.Text = "";
        genresCollectionView.ItemsSource = null;
        return;
    }

    Movie best = movies.MaxBy(m => m.Rating)!;

    averageLabel.Text = $"Átlagos értékelés: {movies.Average(m => m.Rating):F1}";
    bestLabel.Text = $"A legjobb: {best.Title} ({best.Rating}/10)";

    genresCollectionView.ItemsSource = movies
        .GroupBy(m => m.Genre)
        .OrderByDescending(g => g.Count())
        .ThenBy(g => g.Key)
        .Select(g => $"{g.Key}: {g.Count()} film")
        .ToList();
}
```

**A teljes kód:** [`samples/Ch06/MovieShelf`](samples/Ch06/MovieShelf), benne: [`MovieStore.cs`](samples/Ch06/MovieShelf/MovieStore.cs), [`MoviesPage.xaml`](samples/Ch06/MovieShelf/MoviesPage.xaml), [`StatsPage.xaml.cs`](samples/Ch06/MovieShelf/StatsPage.xaml.cs) (a 6.4 feladat utáni állapot, a részletekkel és az űrlappal együtt).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| elindítod az appot | három film: *Kontroll*, *Macskafogó*, *A tanú*, mindegyik alatt az év és a műfaj, jobbra az értékelés |
| a *Statisztika* fülre váltasz | *3 film a polcon*, *Átlagos értékelés: 8.7*, *A legjobb: Macskafogó (9/10)* |
| megnézed a műfajok listáját | *animáció: 1 film*, *szatíra: 1 film*, *thriller: 1 film*, ebben a sorrendben |
| a `MovieStore.Load()` metódusban átírod az egyik mintafilm értékelését 10-re, és újraindítod az appot | az átlag és a legjobb film ennek megfelelően változik |

Az átlagban a tizedesjel itt is a telefon nyelvétől függ (5.2 feladat).

**Továbbfejlesztési lehetőségek:**

- A statisztika mutassa a legrégebbi és a legújabb filmet is (`MinBy`, `MaxBy`).
- A műfajok listája mutassa a műfaj átlagos értékelését is: *animáció: 1 film, átlag 9.0*.
- A *Filmek* oldal címsorában jelenjen meg a darabszám: az oldal `Title` tulajdonsága kódból is átírható. Hol a jó helye ennek a sornak: a konstruktorban vagy az `OnAppearing()` metódusban?

---

## 6.3 Filmpolc: részletek

**Cél:** ha a felhasználó a listában egy filmre koppint, új oldal nyílik a film adataival. Innen a film törölhető is. A *vissza* nyíl a listához visz.

**UI-vázlat:**

<p class="figure"><img src="img/ui_moviedetails.svg" alt="Filmpolc: lista és részletek" width="430"></p>

> **Új elem: navigáció útvonallal (`GoToAsync`)**
>
> A részletek oldal nem fül: csak akkor jelenik meg, ha odanavigálsz. Ehhez két lépés kell.
>
> 1. **Regisztráld az útvonalat (route).** Az `AppShell` konstruktorában megmondod, melyik névhez melyik oldal tartozik. A `nameof()` a típus nevét adja szövegként, így nem tudod elgépelni:
>
>    ```csharp
>    Routing.RegisterRoute(nameof(MovieDetailsPage), typeof(MovieDetailsPage));
>    ```
>
> 2. **Navigálj oda.** A `Shell.Current` a futó app váza, a `GoToAsync()` a megadott útvonalra visz:
>
>    ```csharp
>    await Shell.Current.GoToAsync(nameof(MovieDetailsPage));
>    ```
>
> Az új oldal rákerül az előzőre, a címsorban pedig magától megjelenik a *vissza* nyíl. Visszalépni kódból is lehet: a `".."` útvonal jelentése „egy szinttel vissza”, ahogy a mappáknál.
>
> ```csharp
> await Shell.Current.GoToAsync("..");
> ```
>
> A `GoToAsync()` neve `Async` végű, ezért a 2.3 feladat szabálya érvényes: elé `await`, a metódus fejébe `async`.

> **Új elem: adat átadása a következő oldalnak**
>
> A részletek oldalnak tudnia kell, **melyik** filmet mutassa. A `GoToAsync()` második paramétere egy `Dictionary<string, object>`: kulcs–érték párok gyűjteménye, ahol a kulcs egy általad választott név, az érték pedig bármilyen objektum.
>
> A fogadó oldal úgy veszi át, hogy megvalósítja az `IQueryAttributable` **interfészt**. Az interfészt az 5.2 feladatból ismered: szerződés, amely felsorolja, mit kell tudnia az osztálynak. Az osztály fejében a `ContentPage` után, vesszővel írod ki, és a szerződésben szereplő metódust meg kell írnod. Itt egyetlen metódus van, az `ApplyQueryAttributes()`: ezt hívja meg a keretrendszer az átadott adatokkal, közvetlenül a navigáció után.
>
> A szótárból a kulccsal veszed ki az értéket. Mivel az érték típusa `object`, vissza kell alakítanod: `(Movie)query["Movie"]`.
>
> **WinFormsban:** a második ablaknak a konstruktorán vagy egy tulajdonságán keresztül adtál át adatot, mielőtt megnyitottad. Itt az oldalt nem te hozod létre, hanem a `Shell`, ezért kell ez a kerülőút.

**Felület:** vegyél fel új oldalt `MovieDetailsPage` néven. Csupa névvel ellátott felirat és egy gomb:

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             x:Class="MovieShelf.MovieDetailsPage"
             Title="Részletek">

    <ScrollView>

        <VerticalStackLayout Padding="24" Spacing="12">

            <Label x:Name="titleLabel"
                   FontSize="28"
                   FontAttributes="Bold" />

            <Label x:Name="infoLabel"
                   TextColor="Gray" />

            <Label x:Name="ratingLabel"
                   FontSize="22" />

            <Label x:Name="noteLabel" />

            <Button Text="Törlés a polcról"
                    BackgroundColor="DarkRed"
                    Margin="0,24,0,0"
                    Clicked="OnDeleteClicked" />

        </VerticalStackLayout>

    </ScrollView>

</ContentPage>
```

**Működés:**

1. Regisztráld az útvonalat az `AppShell.xaml.cs` konstruktorában, az `InitializeComponent();` sor után (lásd a dobozt).
2. A `MoviesPage.xaml` fájlban a lista iratkozzon fel a kijelölés-eseményre. A `CollectionView` elem utolsó attribútuma legyen: `SelectionChanged="OnMoviesSelectionChanged"`
3. Az eseménykezelő elkéri a kijelölt filmet, megszünteti a kijelölést, és a filmet `"Movie"` kulccsal átadva a részletek oldalra navigál:

```csharp
private async void OnMoviesSelectionChanged(object? sender, SelectionChangedEventArgs e)
{
    Movie? movie = (Movie?)moviesCollectionView.SelectedItem;

    if (movie == null)
    {
        return;
    }

    moviesCollectionView.SelectedItem = null;

    Dictionary<string, object> parameters = new()
    {
        { "Movie", movie },
    };

    await Shell.Current.GoToAsync(nameof(MovieDetailsPage), parameters);
}
```

   Miért kell a `moviesCollectionView.SelectedItem = null;` sor? Ha a kijelölés megmaradna, visszalépés után ugyanarra a filmre koppintva nem történne semmi, mert a kijelölés nem változna. A sor maga is kiváltja az eseményt, ezért kell elé a `null` vizsgálat.

4. A részletek oldal megvalósítja az interfészt, és az átvett film adatait kiírja. A filmet adattagban is megjegyzi, mert a törléshez kelleni fog:

```csharp
public partial class MovieDetailsPage : ContentPage, IQueryAttributable
{
    Movie movie = new();

    public MovieDetailsPage()
    {
        InitializeComponent();
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        movie = (Movie)query["Movie"];

        titleLabel.Text = movie.Title;
        infoLabel.Text = movie.Info;
        ratingLabel.Text = $"Értékelés: {movie.Rating}/10";
        noteLabel.Text = movie.Note == "" ? "Nincs megjegyzés." : movie.Note;
    }
```

5. A törlés előbb megerősítést kér. A `DisplayAlertAsync()` négyparaméteres változata két gombot mutat, és `bool` értékkel tér vissza: `true`, ha a felhasználó az elsőt választotta. Törlés után mentünk, és visszalépünk a listához:

```csharp
private async void OnDeleteClicked(object? sender, EventArgs e)
{
    bool confirmed = await DisplayAlertAsync(
        "Törlés", $"Biztosan törlöd: {movie.Title}?", "Igen", "Nem");

    if (!confirmed)
    {
        return;
    }

    MovieStore.Movies.Remove(movie);
    MovieStore.Save();

    await Shell.Current.GoToAsync("..");
}
```

   A listát nem kell frissíteni: az `ObservableCollection<T>` szól a `CollectionView` vezérlőnek, hogy egy elem eltűnt.

**A teljes kód:** [`samples/Ch06/MovieShelf`](samples/Ch06/MovieShelf), benne: [`MoviesPage.xaml.cs`, 15–36. sor](samples/Ch06/MovieShelf/MoviesPage.xaml.cs#L15-L36), [`MovieDetailsPage.xaml`](samples/Ch06/MovieShelf/MovieDetailsPage.xaml), [`MovieDetailsPage.xaml.cs`](samples/Ch06/MovieShelf/MovieDetailsPage.xaml.cs) (a 6.4 feladat utáni állapot).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| a *Macskafogó* sorára koppintasz | megnyílik a *Részletek* oldal: cím, *1986 · animáció*, *Értékelés: 9/10*, *Nincs megjegyzés.* |
| a címsor *vissza* nyilára koppintasz | újra a lista látszik, egyik sor sincs kijelölve |
| megnyitod ugyanazt a filmet, és az emulátor *vissza* gombját nyomod meg | ugyanúgy visszalép |
| megnyitod *A tanú* oldalát, *Törlés a polcról*, majd *Nem* | nem történik semmi, az oldal nyitva marad |
| *Törlés a polcról*, majd *Igen* | visszalép a listához, a film eltűnt |
| a *Statisztika* fülre váltasz | *2 film a polcon*, *Átlagos értékelés: 8.5* |
| bezárod és újraindítod az appot | a törölt film nem jön vissza |

**Továbbfejlesztési lehetőségek:**

- A részletek oldalon tűnjön el az alsó fülsor: a `ContentPage` gyökérelembe írd be a `Shell.TabBarIsVisible="False"` tulajdonságot.
- A részletek oldal címsora a film címe legyen: a `Title` kódból is beállítható.
- Tegyél a részletek oldalra egy `Stepper` vezérlőt, amellyel az értékelés módosítható. A változást mentsd. Mit veszel észre a listában visszalépés után? (A `Movie` osztály nem szól a felületnek a változásról: 5.2 feladat.)

---

## 6.4 Filmpolc: új film

**Cél:** a *Filmek* oldal címsorában *Új film* gomb van. Űrlap nyílik, amelyen megadható a cím, az év, a műfaj, az értékelés és egy megjegyzés. Mentés után az új film megjelenik a listában, és az app újraindítása után is megmarad.

**UI-vázlat:**

<p class="figure"><img src="img/ui_addmovie.svg" alt="Filmpolc: új film felvétele" width="430"></p>

> **Új elem: `ToolbarItem`**
>
> Az oldal címsorába gombot a `ContentPage.ToolbarItems` gyűjteménybe tett `ToolbarItem` elem ad. Felirata a `Text`, eseménye a `Clicked`, ahogy a gombnál. Ide azok a műveletek valók, amelyek az egész oldalra vonatkoznak: új elem, keresés, beállítások.
>
> **WinFormsban:** ez a szerep a `MenuStrip` és a `ToolStrip` vezérlőké volt.

> **Új elem: modális oldal**
>
> Az űrlap nem egy újabb állomás az appban, hanem egy **kérdés**, amelyre a felhasználó vagy válaszol (*Mentés*), vagy nem (*Mégse*). Az ilyen oldal **modális** (modal): eltakarja az egész képernyőt, nincs címsora, nincs *vissza* nyila, a fülsor sem látszik. A saját gombjaival lehet elhagyni, Androidon pedig a rendszer *vissza* gombjával vagy mozdulatával is: ez ugyanúgy bezárja, mint a *Mégse*.
>
> Modálissá egyetlen tulajdonság teszi az oldalt, a gyökérelemben: `Shell.PresentationMode="Modal"`. A navigáció ugyanaz, mint eddig: útvonal regisztrálása, `GoToAsync()`, bezárás a `".."` útvonallal.
>
> Az űrlapnál ez így jó. Ha egy oldalról nem szabad visszalépni (például bejelentkezés), az oldal osztályában írd felül az `OnBackButtonPressed()` metódust. A `true` azt jelenti: a gombnyomást elintéztük, a rendszernek nincs vele dolga.
>
> ```csharp
> protected override bool OnBackButtonPressed()
> {
>     return true;
> }
> ```
>
> **WinFormsban:** ugyanez volt a különbség a `Show()` és a `ShowDialog()` között.

**Felület:** a `MoviesPage.xaml` gyökéreleme után, a `CollectionView` elé kerül a címsor gombja:

```xml
<ContentPage.ToolbarItems>
    <ToolbarItem Text="Új film"
                 Clicked="OnAddClicked" />
</ContentPage.ToolbarItems>
```

Vegyél fel új oldalt `AddMoviePage` néven. Minden vezérlője ismerős a 02–03. fejezetből. A gyökérelem utolsó attribútuma teszi modálissá:

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             x:Class="MovieShelf.AddMoviePage"
             Title="Új film"
             Shell.PresentationMode="Modal">

    <ScrollView>

        <VerticalStackLayout Padding="24" Spacing="10">

            <Label Text="Új film"
                   FontSize="24"
                   FontAttributes="Bold" />

            <Entry x:Name="titleEntry"
                   Placeholder="cím" />

            <Entry x:Name="yearEntry"
                   Placeholder="megjelenés éve"
                   Keyboard="Numeric" />

            <Picker x:Name="genrePicker"
                    Title="műfaj" />
```

A folytatás az értékelés csúszkája, a megjegyzés és a két gomb. A csúszkánál a `Maximum` megint megelőzi a `Minimum` tulajdonságot (5.1 feladat). A gombok egy kétoszlopos rácsban állnak, így egyforma szélesek.

```xml
            <Label x:Name="ratingLabel"
                   Text="Értékelés: 5/10" />
            <Slider x:Name="ratingSlider"
                    Maximum="10"
                    Minimum="1"
                    Value="5"
                    ValueChanged="OnRatingValueChanged" />

            <Editor x:Name="noteEditor"
                    Placeholder="megjegyzés"
                    HeightRequest="100" />

            <Grid ColumnDefinitions="*,*" ColumnSpacing="10">
                <Button Grid.Column="0"
                        Text="Mégse"
                        Clicked="OnCancelClicked" />
                <Button Grid.Column="1"
                        Text="Mentés"
                        Clicked="OnSaveClicked" />
            </Grid>

        </VerticalStackLayout>

    </ScrollView>

</ContentPage>
```

**Működés:**

1. Regisztráld az új oldal útvonalát az `AppShell` konstruktorában, a másik mellé.
2. A `MoviesPage` gombja az űrlapra navigál:

```csharp
private async void OnAddClicked(object? sender, EventArgs e)
{
    await Shell.Current.GoToAsync(nameof(AddMoviePage));
}
```

3. Az `AddMoviePage` konstruktora feltölti a műfajok listáját. A csúszka `ValueChanged` eseményére a XAML iratkozik fel; az eseménykezelő kiírja az értékelést:

```csharp
public AddMoviePage()
{
    InitializeComponent();

    genrePicker.ItemsSource = new string[]
    {
        "akció", "animáció", "dráma", "sci-fi", "szatíra", "thriller", "vígjáték",
    };
}

private void OnRatingValueChanged(object? sender, ValueChangedEventArgs e)
{
    ratingLabel.Text = $"Értékelés: {(int)Math.Round(ratingSlider.Value)}/10";
}
```

4. A *Mentés* gomb előbb ellenőriz: hibás adatnál üzen, és az űrlap nyitva marad. Ha minden rendben, a filmet hozzáadja a közös gyűjteményhez, ment, és bezárja az oldalt. A *Mégse* csak bezár.

```csharp
private async void OnSaveClicked(object? sender, EventArgs e)
{
    if (string.IsNullOrWhiteSpace(titleEntry.Text))
    {
        await DisplayAlertAsync("Hiányzó adat", "A cím nem lehet üres.", "Rendben");
        return;
    }

    bool yearIsValid = int.TryParse(yearEntry.Text, out int year)
        && year >= 1900 && year <= DateTime.Today.Year;

    if (!yearIsValid)
    {
        await DisplayAlertAsync("Hibás adat", "Az évszám nem megfelelő.", "Rendben");
        return;
    }

    if (genrePicker.SelectedIndex == -1)
    {
        await DisplayAlertAsync("Hiányzó adat", "Válassz műfajt!", "Rendben");
        return;
    }

    MovieStore.Movies.Add(new Movie
    {
        Title = titleEntry.Text.Trim().Replace(';', ','),
        Year = year,
        Genre = (string)genrePicker.SelectedItem,
        Rating = (int)Math.Round(ratingSlider.Value),
        Note = (noteEditor.Text ?? "").Replace(';', ',').ReplaceLineEndings(" "),
    });
    MovieStore.Save();

    await Shell.Current.GoToAsync("..");
}

private async void OnCancelClicked(object? sender, EventArgs e)
{
    await Shell.Current.GoToAsync("..");
}
```

   Miért van a címnél és a megjegyzésnél `Replace()`? A fájlban a pontosvessző választja el a mezőket, és egy sor egy film. Ha a felhasználó pontosvesszőt vagy sortörést gépel, a mentett fájl a következő betöltésnél szétesne. Ezért a pontosvesszőt vesszőre, a sortörést szóközre cseréljük.

**A teljes kód:** [`samples/Ch06/MovieShelf`](samples/Ch06/MovieShelf), benne: [`AddMoviePage.xaml`](samples/Ch06/MovieShelf/AddMoviePage.xaml), [`AddMoviePage.xaml.cs`, 21–64. sor](samples/Ch06/MovieShelf/AddMoviePage.xaml.cs#L21-L64).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| a címsorban: *Új film* | megnyílik az űrlap, címsor és fülsor nélkül |
| *Mégse* | az űrlap bezárul, a lista nem változik |
| újra *Új film*, majd az emulátor *vissza* gombja | az űrlap ugyanúgy bezárul, a lista nem változik (nyitott billentyűzetnél az első *vissza* csak a billentyűzetet zárja be) |
| üres űrlapon: *Mentés* | üzenet: *A cím nem lehet üres.*; az űrlap nyitva marad |
| cím: `Mephisto`, év: `1800`, *Mentés* | üzenet: *Az évszám nem megfelelő.* |
| az évet `1981`-re javítod, *Mentés* | üzenet: *Válassz műfajt!* |
| műfaj: *dráma*, a csúszkát 8-ra húzod | a felirat: *Értékelés: 8/10* |
| *Mentés* | az űrlap bezárul, a lista végén ott a *Mephisto*, *1981 · dráma*, *8/10* |
| a *Statisztika* fülre váltasz | eggyel több film, a műfajok között megjelent a *dráma: 1 film* |
| felveszel még egy drámát | a műfajok listájának élén: *dráma: 2 film* |
| bezárod és újraindítod az appot | minden felvett film megvan |
| felveszel egy filmet, amelynek a megjegyzésében pontosvessző van, és újraindítod az appot | az app rendben elindul, a megjegyzésben vessző áll |

**Képernyőkép:** a kész Filmpolc négy képernyője az emulátoron: lista, részletek, új film, statisztika.

<p class="figure"><img class="shot" src="img/shot_movieshelf.png" alt="A Filmpolc négy képernyője" width="700"></p>

**Továbbfejlesztési lehetőségek:**

- A lista legyen cím szerint rendezve. Figyelj: az `ObservableCollection<T>` gyűjteménynek nincs `Sort()` metódusa. Keresd meg, hová kell beszúrni az új filmet (`Insert()`), vagy a mentés előtt rendezd a sorokat.
- Ugyanaz a cím ne kerülhessen fel kétszer (`Any()`).
- A részletek oldalról lehessen **szerkeszteni** a filmet: ugyanaz az űrlap nyíljon meg kitöltve. Az űrlapnak át kell adnod a filmet (6.3 feladat), és mentéskor nem új elemet veszel fel, hanem a meglévőt írod át.
- Keresőmező a *Filmek* oldalra (4.4 feladat).

---

## Gyakorló feladatok

1. **Receptfüzet.** Két fül: *Receptek* és *Kedvencek*. A receptek adatfájlból jönnek (`Resources\Raw`, 4.3 feladat): név, elkészítési idő, hozzávalók (az elválasztó pontosvessző legyen, mert a hozzávalók között vessző áll). A listából a részletek oldal nyílik, ahol egy `Switch` jelöli kedvencnek a receptet. A *Kedvencek* fül csak a megjelölteket mutatja. Gondold végig: hol tárolod, mi kedvenc, és mikor frissül a második fül?
2. **Kvíz.** Kezdőoldal egy *Indítás* gombbal; kérdésoldal négy válaszgombbal, amely tíz kérdésen megy végig; eredményoldal a pontszámmal és egy *Újra* gombbal. A kérdésoldalról ne lehessen visszalépni: legyen modális, és a *vissza* gomb se zárja be (6.4 feladat). A pontszámot add át az eredményoldalnak. Az utolsó válasz után előbb zárd be a kérdésoldalt (`..`), és csak utána nyisd meg az eredményoldalt: különben az eredményről visszalépve a már befejezett kérdésekhez jutsz.
3. **Kiadásnapló.** A lista a kiadásokat mutatja (dátum, megnevezés, összeg, kategória), a címsor gombja űrlapot nyit, a második fül kategóriánként összesít. Minden megmarad az app bezárása után is.
4. **Kérdések.** (a) Mi a különbség a `TabBar` egyik füle és egy regisztrált útvonalú oldal között? (b) Miért az `OnAppearing()` metódusban számol a statisztika, és nem a konstruktorban? (c) Mikor érdemes egy oldalt modálissá tenni? (d) Miért nem kell a filmek listáját frissíteni törlés vagy felvétel után?

> **Vizsgaremekhez**
>
> A mobil kliens jellemzően így áll össze: bejelentkezés (modális oldal, amelyet a *vissza* gomb sem zár be), utána fülek a fő funkcióknak, a listákból részletek oldal nyílik. Ezzel a szakmai tanterv ajánlása is teljesül, amely legalább három különböző képernyőből álló mobilalkalmazást vár. Rajzoljátok le a képernyőket és a köztük lévő nyilakat papíron, mielőtt kódolni kezdtek: ez a **képernyőtérkép** a dokumentációba is bekerülhet.

---

# 07 – Hálózat: HTTP és JSON

| | |
|---|---|
| **Témakör** | `async` és `await` részletesen; `ActivityIndicator`; `HttpClient`; JSON és a `System.Text.Json`; `RefreshView`; kivételkezelés hálózati hibánál; `Connectivity`; a válasz mentése; saját API elérése az emulátorból; adat küldése (`POST`) |
| **Előfeltétel** | a 04. és a 06. fejezet; saját osztály, lista; a `for` ciklus |
| **Becsült idő** | 8–10 tanóra |

Egy telefonos app ritkán dolgozik csak a saját adataival: az időjárás, az üzenetek, a menetrend mind egy szerverről érkezik. Ebben a fejezetben az appod adatot kér le az internetről, megjeleníti, elmenti, és a végén a saját gépeden futó szervernek is küld adatot. Ugyanez történik majd a vizsgaremekben a mobil kliens és a backend között.

---

## 7.1 Miért `async`?

**Cél:** kipróbálod, mi történik, ha egy gomb eseménykezelője sokáig dolgozik, és megérted, mit old meg az `await`.

**UI-vázlat:**

<p class="figure"><img src="img/ui_slowbutton.svg" alt="Lassú gomb" width="201"></p>

> **Új elem: a felület szála**
>
> Az appban van egy kitüntetett **szál** (thread), a felület szála: ez rajzolja a képernyőt, ez veszi észre a koppintást, **és ez futtatja az eseménykezelőidet is**. Egyszerre egy dolgot tud csinálni. Amíg az eseménykezelőd fut, a képernyő nem frissül, és az app nem reagál semmire.
>
> Ha az eseménykezelő egy pillanat alatt végez, ebből semmit nem veszel észre. A hálózat viszont lassú: egy kérésre a válasz tizedmásodpercek, rossz térerőnél másodpercek múlva jön meg. Ha az app ezalatt áll, a felhasználó azt hiszi, lefagyott, az Android pedig néhány másodperc után felajánlja, hogy bezárja.
>
> **WinFormsban:** ugyanez volt a helyzet: hosszú számolás közben az ablak „(Nem válaszol)” feliratot kapott.

> **Új elem: mit csinál az `await`?**
>
> Az `await` ennyit mond: **„itt félbehagyom ezt a metódust; ha megvan az eredmény, innen folytatom.”** A várakozás idejére a felület szála felszabadul: rajzol, görget, fogadja a koppintásokat. Amikor az eredmény megérkezik, a metódus a következő sorral folytatódik, mintha mi sem történt volna.
>
> Amit eddig receptként használtál (2.3 és 4.3 feladat), annak ez az értelme:
>
> - Az `Async` végű metódus nem az eredményt adja vissza, hanem egy **`Task`** objektumot: ígéretet arra, hogy az eredmény meg fog érkezni. A `Task<string>` egy szöveget ígér, a sima `Task` csak azt, hogy a munka egyszer elkészül.
> - Az `await` ezt az ígéretet várja meg, és kibontja belőle az eredményt.
> - Az `async` szó a metódus fejében csak engedély: ebben a metódusban szabad `await` kulcsszót írni.
> - A saját `async` metódusod visszatérési típusa `Task` vagy `Task<T>`. Egyetlen kivétel van: az eseménykezelő, amely `async void` marad, mert az esemény ilyet vár.

> **Új elem: `ActivityIndicator`**
>
> Az `ActivityIndicator` a forgó „dolgozom” jelzés. Az `IsRunning` tulajdonsága kapcsolja be és ki; kikapcsolva nem látszik, de a helyét megtartja.

**Felület:** új projekt `SlowButton` néven.

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             x:Class="SlowButton.MainPage"
             Title="Lassú gomb">

    <VerticalStackLayout Padding="24" Spacing="14">

        <Button x:Name="counterButton"
                Text="Koppintások: 0"
                Clicked="OnCounterClicked" />

        <Button Text="Lassú munka: rosszul"
                Clicked="OnBlockingClicked" />

        <Button Text="Lassú munka: jól"
                Clicked="OnAsyncClicked" />

        <ActivityIndicator x:Name="workingIndicator" />

        <Label x:Name="statusLabel"
               Text="Várok a feladatra."
               HorizontalOptions="Center" />

    </VerticalStackLayout>

</ContentPage>
```

**Működés:** a számláló gomb a 2.2 feladatból ismert. A két „lassú” gomb ugyanazt csinálja: kiírja, hogy dolgozik, öt másodpercig vár, aztán kiírja, hogy kész. Az első **megállítja a felület szálát**:

```csharp
private void OnBlockingClicked(object? sender, EventArgs e)
{
    statusLabel.Text = "Dolgozom…";
    workingIndicator.IsRunning = true;

    Thread.Sleep(5000);

    workingIndicator.IsRunning = false;
    statusLabel.Text = "Kész (rosszul).";
}
```

A második az `await` kulcsszóval vár:

```csharp
private async void OnAsyncClicked(object? sender, EventArgs e)
{
    statusLabel.Text = "Dolgozom…";
    workingIndicator.IsRunning = true;

    await Task.Delay(5000);

    workingIndicator.IsRunning = false;
    statusLabel.Text = "Kész (jól).";
}
```

**A teljes kód:** [`samples/Ch07/SlowButton`](samples/Ch07/SlowButton), benne: [`MainPage.xaml.cs`](samples/Ch07/SlowButton/MainPage.xaml.cs).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| a számláló gombra koppintasz néhányszor | a szám nő |
| *Lassú munka: rosszul*, és közben a számlálóra koppintasz | öt másodpercig semmi nem történik: a *Dolgozom…* felirat és a forgó jelzés **meg sem jelenik**, a számláló nem reagál; a végén egyszerre jelenik meg a *Kész (rosszul).* felirat |
| *Lassú munka: jól*, és közben a számlálóra koppintasz | azonnal megjelenik a *Dolgozom…* és a forgó jelzés, a számláló közben is működik; öt másodperc múlva: *Kész (jól).* |

Az első esetben a felirat azért nem jelenik meg, mert a képernyőt ugyanaz a szál rajzolná ki, amelyik éppen alszik.

**Továbbfejlesztési lehetőségek:**

- A *jól* gombot a várakozás alatt tiltsd le (`IsEnabled`), hogy ne lehessen kétszer elindítani. Mi történik, ha nem tiltod le, és kétszer gyorsan megnyomod?
- Írj visszaszámlálót: a felirat másodpercenként változzon 5-től 0-ig. Egy ciklusban `await Task.Delay(1000);` áll.

---

## 7.2 Időjárás most

**Cél:** a felhasználó várost választ, az app lekéri az internetről a pillanatnyi időjárást, és kiírja a hőmérsékletet, az időjárás leírását és a szélsebességet.

**UI-vázlat:**

<p class="figure"><img src="img/ui_weather.svg" alt="Időjárás most" width="201"></p>

> **Új elem: JSON öt percben**
>
> A szerverek ma szinte mindig **JSON** (JavaScript Object Notation) formában küldenek adatot. A JSON szöveg, amely objektumokat ír le:
>
> ```json
> {
>   "name": "Kékestető körút",
>   "lengthKm": 12.5,
>   "isCircular": true,
>   "tags": ["erdő", "kilátó"],
>   "start": { "latitude": 47.87, "longitude": 20.01 }
> }
> ```
>
> - A kapcsos zárójel egy **objektum**: név–érték párok, vesszővel elválasztva. A név mindig idézőjelben áll.
> - Az érték lehet szöveg (`"…"`), szám (tizedesponttal), `true` vagy `false`, `null`, **tömb** (szögletes zárójelben), vagy egy újabb objektum.
>
> A C# osztályaidhoz könnyű hozzáilleszteni: az objektum egy osztály példánya, a nevek a tulajdonságok, a tömb egy lista. A JSON szövegből objektumot készíteni: **deszerializálás** (deserialization); objektumból JSON szöveget: **szerializálás** (serialization).

> **Új elem: `HttpClient` és `GetFromJsonAsync()`**
>
> A `HttpClient` osztály HTTP-kéréseket küld. A `GetFromJsonAsync<T>()` metódusa egy lépésben lekéri a megadott címet, és a válasz JSON szövegéből `T` típusú objektumot készít:
>
> ```csharp
> WeatherResponse? weather = await client.GetFromJsonAsync<WeatherResponse>(url);
> ```
>
> - A metódus névtere: `using System.Net.Http.Json;`
> - A `HttpClient` objektumból **egy** kell az egész appnak: `static` adattagként hozd létre, ne kérésenként.
> - A JSON neveit a tulajdonságok nevével párosítja, a kis- és nagybetű nem számít: a `"current"` értéke a `Current` tulajdonságba kerül. Ami a JSON-ban benne van, de az osztályodban nincs, azt kihagyja: elég azokat a tulajdonságokat felvenned, amelyekre szükséged van.
> - Ha a JSON neve eltér attól, ahogyan a tulajdonságot elneveznéd (például `temperature_2m`), a tulajdonság fölé írt `[JsonPropertyName("…")]` **attribútum** (attribute) mondja meg, melyik névhez tartozik.

**Az adatforrás:** az [Open-Meteo](https://open-meteo.com/) ingyenes időjárás-szolgáltatás, regisztráció és kulcs nélkül használható (nem üzleti célra). Nyisd meg ezt a címet a böngészőben:

```text
https://api.open-meteo.com/v1/forecast?latitude=48.08&longitude=19.30&current=temperature_2m,wind_speed_10m,weather_code
```

A válasz lényege (a többi mezőre most nincs szükség):

```json
{
  "latitude": 48.08,
  "longitude": 19.3,
  "current": {
    "time": "2026-12-08T01:30",
    "temperature_2m": 3.4,
    "wind_speed_10m": 7.9,
    "weather_code": 3
  }
}
```

A cím kérdőjel utáni része a **lekérdezés** (query string): `név=érték` párok `&` jellel elválasztva. A `latitude` és a `longitude` a hely szélességi és hosszúsági foka, a `current` után azt soroltuk fel, mit kérünk.

**Felület:** új projekt `Weather` néven.

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             x:Class="Weather.MainPage"
             Title="Időjárás">

    <VerticalStackLayout Padding="24" Spacing="12">

        <Picker x:Name="cityPicker"
                Title="város" />

        <Button x:Name="loadButton"
                Text="Lekérdezés"
                Clicked="OnLoadClicked" />

        <ActivityIndicator x:Name="loadingIndicator" />

        <Label x:Name="temperatureLabel"
               FontSize="56"
               HorizontalOptions="Center" />

        <Label x:Name="descriptionLabel"
               FontSize="20"
               HorizontalOptions="Center" />

        <Label x:Name="windLabel"
               HorizontalOptions="Center" />

    </VerticalStackLayout>

</ContentPage>
```

**Működés:**

1. A `City.cs` egy város neve és koordinátái. A `ToString()` azért kell, mert a `Picker` ezt írja ki a listájában:

```csharp
namespace Weather;

public class City
{
    public string Name { get; set; } = "";
    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public override string ToString()
    {
        return Name;
    }
}
```

2. A `WeatherData.cs` két osztálya a JSON két objektumát követi: a külső objektumból csak a `current` kell, a belsőből három érték. Mindhárom neve attribútumot kap.

```csharp
using System.Text.Json.Serialization;

namespace Weather;

public class WeatherResponse
{
    public CurrentWeather? Current { get; set; }
}

public class CurrentWeather
{
    [JsonPropertyName("temperature_2m")]
    public double Temperature { get; set; }

    [JsonPropertyName("wind_speed_10m")]
    public double WindSpeed { get; set; }

    [JsonPropertyName("weather_code")]
    public int WeatherCode { get; set; }
}
```

3. A `weather_code` egy szám, az időjárás nemzetközi kódja. A `WeatherCodes.cs` magyar szöveget ad hozzá. A `switch` kifejezés a kód értéke szerint választ; az `or`, az `and` és a relációs jelek értéktartományt adnak meg, az aláhúzás a „minden más”.

```csharp
namespace Weather;

public static class WeatherCodes
{
    public static string Describe(int code)
    {
        return code switch
        {
            0 => "derült",
            1 or 2 => "kevés felhő",
            3 => "borult",
            45 or 48 => "köd",
            >= 51 and <= 57 => "szitálás",
            >= 61 and <= 67 => "eső",
            >= 71 and <= 77 => "havazás",
            >= 80 and <= 82 => "zápor",
            85 or 86 => "hózápor",
            >= 95 => "zivatar",
            _ => "ismeretlen",
        };
    }
}
```

4. A `WeatherService.cs` állítja össze a címet, és küldi el a kérést:

```csharp
using System.Globalization;
using System.Net.Http.Json;

namespace Weather;

public static class WeatherService
{
    static HttpClient client = new();

    public static async Task<WeatherResponse?> GetAsync(City city)
    {
        string latitude = city.Latitude.ToString(CultureInfo.InvariantCulture);
        string longitude = city.Longitude.ToString(CultureInfo.InvariantCulture);

        string url = "https://api.open-meteo.com/v1/forecast"
            + $"?latitude={latitude}&longitude={longitude}"
            + "&current=temperature_2m,wind_speed_10m,weather_code";

        return await client.GetFromJsonAsync<WeatherResponse>(url);
    }
}
```

   Miért kell a `CultureInfo.InvariantCulture`? Magyar nyelvű telefonon a `48.08` szám szöveggé alakítva `48,08` lenne, és a szerver a vesszős számot nem érti. Az *invariant culture* mindig tizedespontot ír. **Amit gépnek küldesz, azt mindig így alakítsd szöveggé.**

5. A `MainPage` adattagja a városok listája; a konstruktor ezt adja a `Picker` vezérlőnek, és kiválasztja az elsőt:

```csharp
List<City> cities = new()
{
    new City { Name = "Balassagyarmat", Latitude = 48.08, Longitude = 19.30 },
    new City { Name = "Salgótarján", Latitude = 48.10, Longitude = 19.80 },
    new City { Name = "Budapest", Latitude = 47.50, Longitude = 19.04 },
    new City { Name = "Szeged", Latitude = 46.25, Longitude = 20.15 },
    new City { Name = "Reykjavík", Latitude = 64.15, Longitude = -21.94 },
    new City { Name = "Sydney", Latitude = -33.87, Longitude = 151.21 },
};

public MainPage()
{
    InitializeComponent();

    cityPicker.ItemsSource = cities;
    cityPicker.SelectedIndex = 0;
}
```

6. A gomb eseménykezelője a kérés idejére bekapcsolja a forgó jelzést, és letiltja a gombot. A kerekítés után `int` típusra alakítunk, hogy a −0,4 fokból ne `-0` legyen.

```csharp
private async void OnLoadClicked(object? sender, EventArgs e)
{
    City city = (City)cityPicker.SelectedItem;

    loadingIndicator.IsRunning = true;
    loadButton.IsEnabled = false;

    WeatherResponse? weather = await WeatherService.GetAsync(city);

    loadingIndicator.IsRunning = false;
    loadButton.IsEnabled = true;

    if (weather == null || weather.Current == null)
    {
        descriptionLabel.Text = "Nem érkezett adat.";
        return;
    }

    temperatureLabel.Text = $"{(int)Math.Round(weather.Current.Temperature)} °C";
    descriptionLabel.Text = WeatherCodes.Describe(weather.Current.WeatherCode);
    windLabel.Text = $"Szél: {weather.Current.WindSpeed:F0} km/h";
}
```

**A teljes kód:** [`samples/Ch07/Weather`](samples/Ch07/Weather), benne: [`WeatherService.cs`](samples/Ch07/Weather/WeatherService.cs), [`WeatherData.cs`](samples/Ch07/Weather/WeatherData.cs), [`WeatherCodes.cs`](samples/Ch07/Weather/WeatherCodes.cs) (a 7.4 feladat utáni állapot, az előrejelzéssel és a hibakezeléssel együtt).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| elindítod az appot, *Lekérdezés* | rövid ideig forog a jelzés, aztán megjelenik a hőmérséklet, a leírás és a szél |
| megnyitod a fenti címet a böngészőben | a `temperature_2m` kerekítve ugyanaz, mint az appban |
| *Reykjavík*, *Lekérdezés* | más értékek jelennek meg |
| *Sydney*, *Lekérdezés* | decemberben nyár van: jóval melegebb |
| a `WeatherData.cs` fájlban törlöd az egyik attribútumot, és újra lekérdezel | az a mező 0 marad: a JSON neve és a tulajdonság neve nem találkozott |

Az emulátor a géped internetkapcsolatát használja. Ha a gépen nincs net, az app ebben a változatban **összeomlik**: ezt a 7.4 feladat javítja.

**Továbbfejlesztési lehetőségek:**

- Kérd le és írd ki a páratartalmat is: a `current` listába vedd fel a `relative_humidity_2m` nevet, az osztályba a hozzá tartozó tulajdonságot.
- A város kiválasztása után azonnal induljon a lekérdezés, gomb nélkül (`SelectedIndexChanged`).
- Vegyél fel két új várost. A koordinátákat a térképprogramok megadják.

---

## 7.3 Előrejelzés listában

**Cél:** az app a pillanatnyi időjárás alatt a következő napok előrejelzését is mutatja listában. A lista lehúzásával az adatok frissíthetők.

**UI-vázlat:**

<p class="figure"><img src="img/ui_forecast.svg" alt="Előrejelzés listában, és ugyanez internet nélkül" width="430"></p>

> **Új elem: `RefreshView`**
>
> A telefonos appok megszokott mozdulata: a listát lefelé húzva frissül a tartalom (pull to refresh). Ezt a `RefreshView` adja: a görgethető vezérlőt (itt a `CollectionView` elemet) **bele kell tenni**.
>
> - A lehúzás a `Refreshing` eseményt váltja ki: itt töltöd újra az adatokat.
> - Közben a `RefreshView` saját forgó jelzést mutat, amíg az `IsRefreshing` tulajdonsága `true`. **Neked kell `false` értékre állítanod**, amikor a frissítés kész, különben a jelzés örökké forog.
>
> Windowson egérrel nincs lehúzás, ezért a frissítésre a címsorban egy gomb is lesz (6.4 feladat).

**A válasz új része:** ha a címhez hozzáírod a `&daily=weather_code,temperature_2m_max,temperature_2m_min&timezone=auto` részt, a válaszban megjelenik a `daily` objektum. Figyeld meg az alakját: **nem napok listája**, hanem négy egyforma hosszú tömb. Az azonos indexű elemek tartoznak egy naphoz.

```json
"daily": {
  "time": ["2026-12-08", "2026-12-09", "2026-12-10"],
  "weather_code": [3, 61, 71],
  "temperature_2m_max": [5.1, 4.4, 1.2],
  "temperature_2m_min": [0.9, -0.4, -3.6]
}
```

**Felület:** az előző feladat projektjét folytatod. A gomb helyére a címsor *Frissítés* gombja lép, a lap `Grid` lesz, hogy a lista megkapja a maradék helyet. A gyökérelembe kell az `xmlns:local="clr-namespace:Weather"` sor (a sablon `x:DataType` értéke miatt). Az oldal eleje:

```xml
<ContentPage.ToolbarItems>
    <ToolbarItem Text="Frissítés"
                 Clicked="OnRefreshClicked" />
</ContentPage.ToolbarItems>

<Grid Padding="16"
      RowDefinitions="Auto,Auto,Auto,*"
      RowSpacing="8">

    <Picker Grid.Row="0" x:Name="cityPicker"
            Title="város"
            SelectedIndexChanged="OnCitySelectedIndexChanged" />
```

Alatta a mostani időjárás:

```xml
<Grid Grid.Row="1"
      ColumnDefinitions="Auto,*"
      ColumnSpacing="16">

    <Label Grid.Column="0" x:Name="temperatureLabel"
           FontSize="44" />

    <VerticalStackLayout Grid.Column="1"
                         VerticalOptions="Center">
        <Label x:Name="descriptionLabel" FontSize="18" />
        <Label x:Name="windLabel" />
    </VerticalStackLayout>

</Grid>
```

A 2. sorban a forgó jelzés: `<ActivityIndicator Grid.Row="2" x:Name="loadingIndicator" />`. A lista a `RefreshView` belsejében, a `Grid` csillagos sorában:

```xml
<RefreshView Grid.Row="3" x:Name="refreshView"
             Refreshing="OnRefreshing">

    <CollectionView x:Name="daysCollectionView">
        <CollectionView.ItemTemplate>
            <DataTemplate x:DataType="local:DayForecast">

                <Grid Padding="4,10"
                      RowDefinitions="Auto,Auto"
                      ColumnDefinitions="*,Auto">

                    <Label Grid.Row="0" Grid.Column="0"
                           Text="{Binding Day}"
                           FontAttributes="Bold" />

                    <Label Grid.Row="1" Grid.Column="0"
                           Text="{Binding Description}"
                           TextColor="Gray" />

                    <Label Grid.Row="0" Grid.Column="1" Grid.RowSpan="2"
                           Text="{Binding Range}"
                           VerticalOptions="Center" />

                </Grid>

            </DataTemplate>
        </CollectionView.ItemTemplate>
    </CollectionView>

</RefreshView>
```

**Működés:**

1. A `WeatherData.cs` új osztálya a négy tömböt fogadja, a `WeatherResponse` pedig új tulajdonságot kap: `public DailyWeather? Daily { get; set; }`. A dátumot a `System.Text.Json` magától `DateTime` értékké alakítja.

```csharp
public class DailyWeather
{
    public List<DateTime> Time { get; set; } = new();

    [JsonPropertyName("weather_code")]
    public List<int> WeatherCode { get; set; } = new();

    [JsonPropertyName("temperature_2m_max")]
    public List<double> TemperatureMax { get; set; } = new();

    [JsonPropertyName("temperature_2m_min")]
    public List<double> TemperatureMin { get; set; } = new();
}
```

2. A listában egy sor egy nap. Ehhez saját osztály kell, amelynek a megjelenítendő szövegei csak olvasható tulajdonságok (`DayForecast.cs`). A nap nevét magyarul kérjük, akármilyen nyelvű a telefon.

```csharp
using System.Globalization;

namespace Weather;

public class DayForecast
{
    static CultureInfo hungarian = new("hu-HU");

    public DateTime Date { get; set; }
    public int WeatherCode { get; set; }
    public double Min { get; set; }
    public double Max { get; set; }

    public string Day => Date.ToString("MMM d., dddd", hungarian);
    public string Description => WeatherCodes.Describe(WeatherCode);
    public string Range => $"{(int)Math.Round(Min)} / {(int)Math.Round(Max)} °C";
}
```

3. A `WeatherService` címe kibővül:

```csharp
string url = "https://api.open-meteo.com/v1/forecast"
    + $"?latitude={latitude}&longitude={longitude}"
    + "&current=temperature_2m,wind_speed_10m,weather_code"
    + "&daily=weather_code,temperature_2m_max,temperature_2m_min"
    + "&timezone=auto";
```

4. A négy párhuzamos tömbből napok listája lesz. Ez a **`for` ciklus** klasszikus feladata: az index köti össze az összetartozó elemeket.

```csharp
public static List<DayForecast> ToDays(DailyWeather daily)
{
    List<DayForecast> days = new();

    for (int i = 0; i < daily.Time.Count; i++)
    {
        days.Add(new DayForecast
        {
            Date = daily.Time[i],
            WeatherCode = daily.WeatherCode[i],
            Min = daily.TemperatureMin[i],
            Max = daily.TemperatureMax[i],
        });
    }

    return days;
}
```

5. Az eseményekre a XAML iratkozik fel. A `MainPage` konstruktora átadja a városokat a `Picker` elemnek, és kiválasztja az elsőt. A `SelectedIndex` beállítása **kódból is kiváltja** a `SelectedIndexChanged` eseményt, így az első lekérdezés magától elindul.

```csharp
public MainPage()
{
    InitializeComponent();

    cityPicker.ItemsSource = cities;
    cityPicker.SelectedIndex = 0;
}
```

6. A 7.2 feladat `OnLoadClicked()` metódusát töröld: a gombja már nincs az oldalon, a szerepét a `LoadAsync()` veszi át. Három esemény indít lekérdezést: a városváltás, a címsor gombja és a lehúzás. Mindhárom ugyanazt a metódust hívja:

```csharp
private async void OnCitySelectedIndexChanged(object? sender, EventArgs e)
{
    await LoadAsync();
}

private async void OnRefreshClicked(object? sender, EventArgs e)
{
    await LoadAsync();
}

private async void OnRefreshing(object? sender, EventArgs e)
{
    await LoadAsync();
    refreshView.IsRefreshing = false;
}
```

7. A `LoadAsync()` lekérdez, a `Show()` megjelenít. Külön metódus, mert a következő feladatban a mentett adatot is ez írja majd ki.

```csharp
private async Task LoadAsync()
{
    City city = (City)cityPicker.SelectedItem;

    loadingIndicator.IsRunning = true;
    WeatherResponse? weather = await WeatherService.GetAsync(city);
    loadingIndicator.IsRunning = false;

    if (weather != null)
    {
        Show(weather);
    }
}

private void Show(WeatherResponse weather)
{
    if (weather.Current != null)
    {
        temperatureLabel.Text = $"{(int)Math.Round(weather.Current.Temperature)} °C";
        descriptionLabel.Text = WeatherCodes.Describe(weather.Current.WeatherCode);
        windLabel.Text = $"Szél: {weather.Current.WindSpeed:F0} km/h";
    }

    if (weather.Daily != null)
    {
        daysCollectionView.ItemsSource = WeatherService.ToDays(weather.Daily);
    }
}
```

**A teljes kód:** [`samples/Ch07/Weather`](samples/Ch07/Weather), benne: [`WeatherService.cs`, 31–48. sor](samples/Ch07/Weather/WeatherService.cs#L31-L48), [`MainPage.xaml`, 48–78. sor](samples/Ch07/Weather/MainPage.xaml#L48-L78) (a 7.4 feladat utáni állapot).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| elindítod az appot | gomb megnyomása nélkül megjelenik a pillanatnyi időjárás és hét nap előrejelzése |
| megnézed a lista első sorát | a mai dátum áll benne, magyarul, a nap nevével |
| várost váltasz | a felső rész és a lista is frissül |
| lehúzod a listát | megjelenik a frissítés jelzése, majd eltűnik |
| a címsorban: *Frissítés* | rövid ideig forog a jelzés, az adatok frissülnek |
| az `OnRefreshing` metódusból kitörlöd az `IsRefreshing = false;` sort, és lehúzod a listát | a jelzés nem tűnik el (írd vissza a sort) |

**Továbbfejlesztési lehetőségek:**

- A mai nap sora helyett a *ma* szó álljon, a holnapié helyett a *holnap*.
- Kérd le a napi csapadékösszeget is (`precipitation_sum`), és írd ki a sorban.
- A listában egy napra koppintva nyíljon részletek oldal (6.3 feladat).

---

## 7.4 Ha nincs net

**Cél:** az app nem omlik össze, ha nincs internet, vagy a szerver nem válaszol. Az utolsó sikeres választ elmenti, és baj esetén azt mutatja, egy sorban jelezve, hogy az adat nem friss.

**UI-vázlat:** az előző ábra jobb oldali képernyője.

> **Új elem: kivételkezelés (`try`, `catch`, `finally`)**
>
> Ha egy művelet nem tud lefutni, **kivételt** (exception) dob. Ha a kivételt senki nem kapja el, az app leáll. A hálózati kérés tipikusan ilyen: nem rajtad múlik, sikerül-e.
>
> ```csharp
> try
> {
>     // amit megpróbálunk
> }
> catch (HttpRequestException)
> {
>     // ide jut a vezérlés, ha a kérés nem sikerült
> }
> finally
> {
>     // ez mindenképp lefut, akár volt hiba, akár nem
> }
> ```
>
> Több `catch` ág is állhat egymás után, mindegyik más fajta kivételt kap el. Hálózati kérésnél ezekre számíts:
>
> | Kivétel | Mikor? |
> |---|---|
> | `HttpRequestException` | a szerver nem érhető el, vagy hibakóddal válaszolt |
> | `WebException` | Androidon így érkezik a hiba, ha a kapcsolat **futás közben** szakad meg (`using System.Net;`) |
> | `TaskCanceledException` | a válasz nem érkezett meg a megadott időn belül (timeout) |
> | `JsonException` | megjött a válasz, de nem olyan alakú, amilyet vártunk |
>
> Az első kettő a felhasználónak ugyanazt jelenti (a szerver nem érhető el), ezért ugyanazt az üzenetet kapják. Ha bármelyik kimarad, az app abban az esetben összeomlik.
>
> A `finally` ágba az kerül, aminek hiba esetén is meg kell történnie: itt a forgó jelzés kikapcsolása.

> **Új elem: `Connectivity`**
>
> A `Connectivity.Current.NetworkAccess` megmondja, van-e a készüléknek internetkapcsolata. Ha az értéke nem `NetworkAccess.Internet`, kár elküldeni a kérést. Vigyázz: ez csak annyit jelent, hogy a telefon **szerint** van net. A kérés ettől még meghiúsulhat, ezért a `try`–`catch` mellette is kell.

**Felület:** a forgó jelzés sorába egy állapotfelirat kerül. A `Grid` 2. sorának új tartalma:

```xml
<Grid Grid.Row="2"
      ColumnDefinitions="*,Auto">
    <Label Grid.Column="0" x:Name="statusLabel"
           FontSize="12"
           TextColor="Gray"
           VerticalOptions="Center" />
    <ActivityIndicator Grid.Column="1" x:Name="loadingIndicator"
                       HeightRequest="24" />
</Grid>
```

**Működés:**

1. A `HttpClient` kapjon időkorlátot. Alapból 100 másodpercig várna, ami telefonon túl sok:

```csharp
static HttpClient client = new()
{
    Timeout = TimeSpan.FromSeconds(10),
};
```

2. A `WeatherService` két új metódusa a választ az app saját mappájába (4.5 feladat) menti, városonként külön fájlba, és onnan olvassa vissza. A `JsonSerializer` osztály (`using System.Text.Json;`) a `Serialize()` metódussal objektumból JSON szöveget, a `Deserialize<T>()` metódussal JSON szövegből objektumot készít.

```csharp
static string PathFor(City city)
{
    return Path.Combine(FileSystem.AppDataDirectory, $"weather-{city.Name}.json");
}

public static void SaveLast(City city, WeatherResponse weather)
{
    string json = JsonSerializer.Serialize(weather);
    File.WriteAllText(PathFor(city), json);
}

public static WeatherResponse? LoadLast(City city)
{
    string path = PathFor(city);

    if (!File.Exists(path))
    {
        return null;
    }

    string json = File.ReadAllText(path);
    return JsonSerializer.Deserialize<WeatherResponse>(json);
}
```

3. A `LoadAsync()` új változata előbb megnézi, van-e net. A kérés `try` blokkba kerül; siker esetén ment is. A fájl elejére kell: `using System.Net;` (a `WebException` miatt) és `using System.Text.Json;` (a `JsonException` miatt).

```csharp
private async Task LoadAsync()
{
    City city = (City)cityPicker.SelectedItem;

    if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
    {
        ShowSaved(city, "Nincs internetkapcsolat.");
        return;
    }

    loadingIndicator.IsRunning = true;

    try
    {
        WeatherResponse? weather = await WeatherService.GetAsync(city);

        if (weather != null)
        {
            WeatherService.SaveLast(city, weather);
            Show(weather);
            statusLabel.Text = $"Frissítve: {DateTime.Now:HH:mm}";
        }
    }
```

   A metódus második fele a négy kivétel és a `finally`. Az app egyik kivételnél sem áll le, hanem a mentett adatot mutatja; a forgó jelzést a `finally` siker és hiba után is kikapcsolja.

```csharp
    catch (HttpRequestException)
    {
        ShowSaved(city, "A szerver nem érhető el.");
    }
    catch (WebException)
    {
        ShowSaved(city, "A szerver nem érhető el.");
    }
    catch (TaskCanceledException)
    {
        ShowSaved(city, "A szerver nem válaszolt időben.");
    }
    catch (JsonException)
    {
        ShowSaved(city, "A szerver válasza nem értelmezhető.");
    }
    finally
    {
        loadingIndicator.IsRunning = false;
    }
}
```

4. Baj esetén a `ShowSaved()` a mentett választ jeleníti meg, és kiírja, mi történt:

```csharp
private void ShowSaved(City city, string problem)
{
    WeatherResponse? saved = WeatherService.LoadLast(city);

    if (saved == null)
    {
        statusLabel.Text = $"{problem} Mentett adat sincs.";
        return;
    }

    Show(saved);
    statusLabel.Text = $"{problem} A legutóbb mentett adat látszik.";
}
```

**A teljes kód:** [`samples/Ch07/Weather`](samples/Ch07/Weather), benne: [`MainPage.xaml.cs`, 45–93. sor](samples/Ch07/Weather/MainPage.xaml.cs#L45-L93), [`WeatherService.cs`, 50–73. sor](samples/Ch07/Weather/WeatherService.cs#L50-L73).

**Ellenőrizd:**

A repülőgép üzemmódot az emulátoron így kapcsolod be: húzd le kétszer a képernyő tetejét, és koppints a repülő ikonra.

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| elindítod az appot, van net | megjelennek az adatok, az állapotsorban: *Frissítve:* és az idő |
| bekapcsolod a repülőgép üzemmódot, majd *Frissítés* | az app nem omlik össze; az adatok megmaradnak, az állapotsor: *Nincs internetkapcsolat. A legutóbb mentett adat látszik.* |
| olyan városra váltasz, amelyet net mellett még nem kértél le | *Nincs internetkapcsolat. Mentett adat sincs.* |
| bezárod az appot, és repülőgép üzemmódban újraindítod | az első város mentett adatai megjelennek |
| kikapcsolod a repülőgép üzemmódot, *Frissítés* | friss adatok, új időpont az állapotsorban |
| a címben elírod a szerver nevét (`api.open-meteoo.com`), és újraindítod az appot | *A szerver nem érhető el.* és a mentett adat (javítsd vissza a címet) |

**Képernyőkép:** az időjárás app az emulátoron, hálózattal és repülőgép üzemmódban. A különbség az állapotsor.

<p class="figure"><img class="shot" src="img/shot_weather.png" alt="Időjárás hálózattal és hálózat nélkül" width="360"></p>

**Továbbfejlesztési lehetőségek:**

- A mentett adat mellé mentsd el a letöltés időpontját is, és azt írd ki: *Mentett adat, 14:32*.
- Ha a mentett adat egy óránál frissebb, az app ne is küldjön kérést, csak ha a felhasználó kifejezetten frissít.
- A `Connectivity.Current.ConnectivityChanged` esemény jelzi, ha a kapcsolat megváltozik. Amint visszajön a net, az app frissítsen magától.

---

## 7.5 Saját API a gépedről

**Cél:** az app a saját gépeden futó ASP.NET Core Web API-tól kéri le a túraútvonalak listáját, tájegység szerint szűrhetően, és új túrát is tud küldeni neki. A szerver hibaüzeneteit megmutatja.

**UI-vázlat:**

<p class="figure"><img src="img/ui_trails.svg" alt="Túrák: lista és új túra küldése" width="430"></p>

**A szerver:** a kész projekt a [`samples/Ch07/TrailsApi`](samples/Ch07/TrailsApi) mappában van. Nyisd meg egy **második** Visual Studio ablakban, és indítsd el a `http` profillal, vagy a projekt mappájában add ki a `dotnet run` parancsot. Ellenőrizd a böngészőben: a `http://localhost:5080/api/trails` címen nyolc túra JSON-ja jelenik meg. Hogy egy ilyen API hogyan készül, azt az ASP.NET-jegyzet 02. fejezete (*Adatok memóriában: az első CRUD API*) mutatja be; a mobil kliens felőli oldalt a 8.3 feladata.

| Kérés | Mit csinál? | Válasz |
|---|---|---|
| `GET /api/trails` | az összes túra | `200`, a túrák tömbje |
| `GET /api/trails?region=Mátra` | egy tájegység túrái | `200`, a szűrt tömb |
| `POST /api/trails` | új túra felvétele; a törzsben a túra JSON-ja | `201`, hibás adatnál `400` és a hibák listája |

Egy túra JSON-ja: `{ "id": 1, "name": "Kékestető körút", "region": "Mátra", "lengthKm": 12.5, "isCircular": true }`

> **Új elem: a géped címe az emulátorból**
>
> Az emulátor külön gép a gépedben: nála a `localhost` **önmagát** jelenti, nem a te gépedet. A fejlesztői gépet az emulátorból a **`10.0.2.2`** címen éred el. A Windowson futó app viszont ugyanazon a gépen van, mint a szerver, ott marad a `localhost`. A `DeviceInfo.Platform` megmondja, min fut éppen az app:
>
> ```csharp
> static string baseAddress = DeviceInfo.Platform == DevicePlatform.Android
>     ? "http://10.0.2.2:5080"
>     : "http://localhost:5080";
> ```
>
> Valódi telefonról a `10.0.2.2` nem működik: ott a géped hálózati címe kell, és a szervernek is engednie kell a külső kapcsolatot. Erről a B függelék ír.

> **Új elem: titkosítatlan HTTP engedélyezése fejlesztéshez**
>
> Az Android alapból **csak HTTPS** kapcsolatot enged. A saját géped fejlesztői szervere sima HTTP-n válaszol, ezért ezt külön engedélyezni kell. Nyisd meg a `Platforms\Android\MainApplication.cs` fájlt, és az osztály fölötti `[Application]` sort cseréld erre:
>
> ```csharp
> #if DEBUG
> [Application(UsesCleartextTraffic = true)]
> #else
> [Application]
> #endif
> ```
>
> Az `#if DEBUG` miatt az engedély csak a fejlesztői (Debug) változatban él: a kiadott appban (08. fejezet) nem. Éles szerverrel mindig HTTPS-en beszélj.

> **Új elem: adat küldése (`PostAsJsonAsync`)**
>
> A `PostAsJsonAsync()` a megadott objektumot JSON szöveggé alakítja, és `POST` kérésben elküldi. Az eredménye egy `HttpResponseMessage`: ebből tudod meg, mit válaszolt a szerver.
>
> - `response.IsSuccessStatusCode`: `true`, ha a státuszkód 200 és 299 közé esik.
> - `response.StatusCode`: a pontos kód, például `HttpStatusCode.BadRequest` (400).
> - `response.Content.ReadFromJsonAsync<T>()`: a válasz törzse objektumként.
>
> Figyeld meg a különbséget: a `GetFromJsonAsync()` hibakód esetén kivételt dob, a `PostAsJsonAsync()` nem: itt neked kell megnézned a státuszkódot.

**Felület:** új projekt `Trails` néven, két füllel (6.1 feladat): `TrailsPage` és `AddTrailPage`. A `MainPage` törölhető. Az `AppShell.xaml` a 6.1 feladat mintájára készül, a fülek címe *Túrák* és *Új túra*.

A `TrailsPage.xaml`:

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             xmlns:local="clr-namespace:Trails"
             x:Class="Trails.TrailsPage"
             Title="Túrák">

    <Grid Padding="16"
          RowDefinitions="Auto,Auto,*"
          RowSpacing="8">

        <Picker Grid.Row="0" x:Name="regionPicker"
                Title="tájegység"
                SelectedIndexChanged="OnRegionSelectedIndexChanged" />

        <Label Grid.Row="1" x:Name="statusLabel"
               FontSize="12"
               TextColor="Gray" />

        <CollectionView Grid.Row="2" x:Name="trailsCollectionView">
            <CollectionView.ItemTemplate>
                <DataTemplate x:DataType="local:Trail">

                    <VerticalStackLayout Padding="4,10">
                        <Label Text="{Binding Name}"
                               FontAttributes="Bold" />
                        <Label Text="{Binding Info}"
                               TextColor="Gray" />
                    </VerticalStackLayout>

                </DataTemplate>
            </CollectionView.ItemTemplate>
        </CollectionView>

    </Grid>

</ContentPage>
```

Az `AddTrailPage.xaml`:

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             x:Class="Trails.AddTrailPage"
             Title="Új túra">

    <ScrollView>

        <VerticalStackLayout Padding="24" Spacing="10">

            <Entry x:Name="nameEntry"
                   Placeholder="a túra neve" />

            <Entry x:Name="regionEntry"
                   Placeholder="tájegység" />

            <Entry x:Name="lengthEntry"
                   Placeholder="hossz (km)"
                   Keyboard="Numeric" />

            <HorizontalStackLayout Spacing="10">
                <Switch x:Name="circularSwitch" />
                <Label Text="körtúra"
                       VerticalOptions="Center" />
            </HorizontalStackLayout>

            <Button x:Name="sendButton"
                    Text="Felvétel"
                    Clicked="OnSendClicked" />

        </VerticalStackLayout>

    </ScrollView>

</ContentPage>
```

**Működés:**

1. Állítsd be a titkosítatlan HTTP engedélyét (lásd a dobozt).
2. A `Trail.cs` tulajdonságai a JSON mezőit követik. Attribútum nem kell: a nevek csak a kezdőbetűben térnek el.

```csharp
namespace Trails;

public class Trail
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Region { get; set; } = "";
    public double LengthKm { get; set; }
    public bool IsCircular { get; set; }

    public string Info => IsCircular
        ? $"{Region} · {LengthKm} km · körtúra"
        : $"{Region} · {LengthKm} km";
}
```

3. A `TrailService.cs` eleje a cím és a `HttpClient`. A `BaseAddress` után a kérésekben elég az útvonal végét megadni. Két `using` kell: `System.Net` és `System.Net.Http.Json`.

```csharp
static string baseAddress = DeviceInfo.Platform == DevicePlatform.Android
    ? "http://10.0.2.2:5080"
    : "http://localhost:5080";

static HttpClient client = new()
{
    BaseAddress = new Uri(baseAddress),
    Timeout = TimeSpan.FromSeconds(10),
};
```

4. A lekérdezés. Az `Uri.EscapeDataString()` a címbe nem írható karaktereket (ékezet, szóköz) kódolja:

```csharp
public static async Task<List<Trail>> GetAllAsync(string region)
{
    string url = "api/trails";

    if (region != "")
    {
        url += $"?region={Uri.EscapeDataString(region)}";
    }

    List<Trail>? trails = await client.GetFromJsonAsync<List<Trail>>(url);

    return trails ?? new List<Trail>();
}
```

5. A küldés üres szöveggel tér vissza, ha sikerült, különben a hibaüzenettel. A szerver `400` válaszában az `errors` objektum mezőnként sorolja fel a hibákat; ennek a fogadására kell a kis `ValidationProblem` osztály. A `SelectMany()` a mezőnkénti üzenettömböket egyetlen sorozattá fűzi.

```csharp
namespace Trails;

public class ValidationProblem
{
    public Dictionary<string, string[]> Errors { get; set; } = new();
}
```

```csharp
public static async Task<string> AddAsync(Trail trail)
{
    HttpResponseMessage response = await client.PostAsJsonAsync("api/trails", trail);

    if (response.IsSuccessStatusCode)
    {
        return "";
    }

    if (response.StatusCode != HttpStatusCode.BadRequest)
    {
        return $"A szerver hibát jelzett: {(int)response.StatusCode}";
    }

    ValidationProblem? problem =
        await response.Content.ReadFromJsonAsync<ValidationProblem>();

    if (problem == null || problem.Errors.Count == 0)
    {
        return "A szerver nem fogadta el az adatokat.";
    }

    return string.Join("\n", problem.Errors.Values.SelectMany(messages => messages));
}
```

6. A `TrailsPage` konstruktora feltölti a tájegységek listáját (`minden tájegység`, `Mátra`, `Bükk`, `Pilis`). A `SelectedIndexChanged` eseményre a XAML iratkozik fel, az eseménykezelő a `LoadAsync()` metódust hívja. Az `OnAppearing()` az első megjelenéskor kiválasztja az első tájegységet: ez kiváltja az eseményt, tehát a betöltést is, ezért itt `return` következik, különben a lista kétszer töltődne be. A későbbi megjelenéseknél már van kiválasztott elem, ilyenkor az `OnAppearing()` maga tölt újra, így a másik fülön felvett túra is megjelenik. A betöltés ugyanazokat a kivételeket kapja el, mint a 7.4 feladatban; a fájl elejére kell: `using System.Net;` és `using System.Text.Json;`.

```csharp
protected override async void OnAppearing()
{
    base.OnAppearing();

    if (regionPicker.SelectedIndex == -1)
    {
        regionPicker.SelectedIndex = 0;
        return;
    }

    await LoadAsync();
}

private async void OnRegionSelectedIndexChanged(object? sender, EventArgs e)
{
    await LoadAsync();
}
```

```csharp
private async Task LoadAsync()
{
    string region = "";

    if (regionPicker.SelectedIndex > 0)
    {
        region = (string)regionPicker.SelectedItem;
    }

    statusLabel.Text = "Betöltés…";
    trailsCollectionView.ItemsSource = null;

    try
    {
        List<Trail> trails = await TrailService.GetAllAsync(region);

        trailsCollectionView.ItemsSource = trails;
        statusLabel.Text = $"{trails.Count} túra";
    }
    catch (HttpRequestException)
    {
        statusLabel.Text = "A szerver nem érhető el. Fut az API a gépeden?";
    }
    catch (WebException)
    {
        statusLabel.Text = "A szerver nem érhető el. Fut az API a gépeden?";
    }
    catch (TaskCanceledException)
    {
        statusLabel.Text = "A szerver nem válaszolt időben.";
    }
    catch (JsonException)
    {
        statusLabel.Text = "A szerver válasza nem értelmezhető.";
    }
}
```

7. Az `AddTrailPage` gombja először összeállítja a túrát. A fájl elejére kell: `using System.Globalization;`, `using System.Net;` és `using System.Text.Json;`. A hosszban a tizedesvesszőt pontra cseréli, és *invariant culture* szerint alakítja számmá, hogy `14,5` és `14.5` is jó legyen. (Angol nyelvű emulátoron a számbillentyűzet a vesszőt be sem engedi: ott ponttal írd.)

```csharp
private async void OnSendClicked(object? sender, EventArgs e)
{
    string lengthText = (lengthEntry.Text ?? "").Replace(',', '.');

    if (!double.TryParse(lengthText, CultureInfo.InvariantCulture, out double length))
    {
        await DisplayAlertAsync("Hibás adat", "A hossz nem szám.", "Rendben");
        return;
    }

    Trail trail = new()
    {
        Name = (nameEntry.Text ?? "").Trim(),
        Region = (regionEntry.Text ?? "").Trim(),
        LengthKm = length,
        IsCircular = circularSwitch.IsToggled,
    };
```

   Utána elküldi. **Az adatok ellenőrzését a szerverre bízza**: ha valami nem jó, a szerver üzenetét mutatja meg. Amíg a kérés tart, a gomb le van tiltva, hogy ne lehessen kétszer elküldeni.

```csharp
sendButton.IsEnabled = false;

try
{
    string error = await TrailService.AddAsync(trail);

    if (error == "")
    {
        await DisplayAlertAsync("Kész", $"Felvéve: {trail.Name}", "Rendben");
        nameEntry.Text = "";
        regionEntry.Text = "";
        lengthEntry.Text = "";
        circularSwitch.IsToggled = false;
    }
    else
    {
        await DisplayAlertAsync("A szerver válasza", error, "Rendben");
    }
}
```

   Végül a hibák, ugyanazok, mint a 7.4 feladatban. A `finally` a gombot minden esetben visszakapcsolja.

```csharp
    catch (HttpRequestException)
    {
        await DisplayAlertAsync("Hiba", "A szerver nem érhető el.", "Rendben");
    }
    catch (WebException)
    {
        await DisplayAlertAsync("Hiba", "A szerver nem érhető el.", "Rendben");
    }
    catch (TaskCanceledException)
    {
        await DisplayAlertAsync("Hiba", "A szerver nem válaszolt időben.", "Rendben");
    }
    catch (JsonException)
    {
        await DisplayAlertAsync("Hiba", "A szerver válasza nem értelmezhető.", "Rendben");
    }
    finally
    {
        sendButton.IsEnabled = true;
    }
}
```

**A teljes kód:** [`samples/Ch07/Trails`](samples/Ch07/Trails), benne: [`TrailService.cs`](samples/Ch07/Trails/TrailService.cs), [`TrailsPage.xaml.cs`](samples/Ch07/Trails/TrailsPage.xaml.cs), [`AddTrailPage.xaml.cs`, 14–75. sor](samples/Ch07/Trails/AddTrailPage.xaml.cs#L14-L75).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| fut az API, elindítod az appot | *8 túra*, az első: *Kékestető körút*, alatta: *Mátra · 12.5 km · körtúra* |
| a tájegységnél: *Bükk* | *3 túra*, mind bükki |
| *Új túra* fül: `Börzsönyi csúcstúra`, `Börzsöny`, `14.5`, körtúra bekapcsolva, *Felvétel* | üzenet: *Felvéve: Börzsönyi csúcstúra*, a mezők kiürülnek |
| vissza a *Túrák* fülre, *minden tájegység* | *9 túra*, a lista végén az új |
| *Új túra*: név `A`, a tájegység üres, hossz `0`, *Felvétel* | a szerver négy magyar hibaüzenete jelenik meg; a lista nem bővül |
| a hossz mezőt üresen hagyod, *Felvétel* | *A hossz nem szám.* (ez a kérés el sem megy) |
| leállítod az API-t (az app közben fut), majd a *Túrák* fülön tájegységet váltasz | *A szerver nem érhető el. Fut az API a gépeden?*; az app nem áll le |
| újraindítod az API-t, tájegységet váltasz | újra *8 túra*: a szerver a memóriában tárol, az újraindítás törölte, amit felvettél |
| Windowson indítod el az appot (a futtatás gombja mellett: *Windows Machine*) | ugyanúgy működik, a `localhost` címen |

**Képernyőkép:** a túrák listája, egy sikeres felvétel, és a szerver hibaüzenetei.

<p class="figure"><img class="shot" src="img/shot_trails.png" alt="Túrák: lista, felvétel, hibaüzenetek" width="460"></p>

**Továbbfejlesztési lehetőségek:**

- A listában egy túrára koppintva nyíljon részletek oldal, amely a `GET /api/trails/{id}` végpontról kéri le az adatot. Mit válaszol a szerver, ha az azonosító nem létezik, és hogyan veszed ezt észre?
- A tájegységek listája ne legyen beégetve: állítsd össze a letöltött túrákból (`Select`, `Distinct`, `OrderBy`).
- Tedd a `TrailsPage` listáját `RefreshView` elembe.
- A sikeres felvétel után az app váltson át a *Túrák* fülre. Nézz utána: a `ShellContent` elemnek `Route` adható, és a `GoToAsync("//…")` abszolút útvonallal fülre is lehet navigálni.

---

## Gyakorló feladatok

1. **Árfolyam.** Keress egy ingyenes, kulcs nélküli árfolyam-szolgáltatást, nézd meg a válaszát a böngészőben, és írj hozzá osztályokat. Az app egy forintösszeget vált át a kiválasztott pénznemre. Az utolsó letöltött árfolyamot mentsd, és net nélkül azzal számolj.
2. **Időjárás ViewModellel.** Írd át a 7.4 feladat appját az 05. fejezet mintájára: a hőmérséklet, a leírás, az állapotsor és a napok listája a ViewModel tulajdonságai, a frissítés parancs (a `Command` `void` metódust vár, ezért itt egy `async void Refresh()` hívja meg a `LoadAsync()` metódust). A `RefreshView` elemnek `Command` és `IsRefreshing` tulajdonsága is köthető. Az `IsRefreshing` értékét a ViewModel csak `false` értékre állítsa vissza, amikor kész: ha ő állítja `true` értékre, azzal is elindítja a parancsot, és az app kétszer tölt.
3. **Túranapló.** A 7.5 feladat appját bővítsd egy harmadik füllel: *Teljesítve*. A felhasználó a listából megjelölheti, melyik túrát járta már be; ezt az app a telefonon tárolja (nem a szerveren), és összesíti a megtett kilométereket.
4. **Kérdések.** (a) Miért nem szabad a hálózati kérést `await` nélkül, a felület szálát megállítva megvárni? (b) Mi a különbség a `Task` és a `Task<string>` között? (c) Miért `10.0.2.2` a géped címe az emulátorból, és miért nem jó ez valódi telefonon? (d) Mit tesz az app, ha a szerver `400` kóddal válaszol egy `POST` kérésre, és honnan tudja, mi volt a baj? (e) Miért nem elég a `Connectivity` vizsgálata a `try`–`catch` helyett?

> **Vizsgaremekhez**
>
> A mobil kliens a csapat saját backendjét hívja. Néhány tanács:
>
> - A szerver címe **egy helyen** legyen a kódban, ahogy a `TrailService` osztályban. Bemutatón más lesz a cím, mint fejlesztés közben.
> - Minden hálózati hívás `try`–`catch` blokkban legyen, és a felhasználó érthető magyar üzenetet kapjon. A vizsgán biztosan lesz olyan pillanat, amikor a szerver nem fut.
> - A mobil kliens ne ellenőrizzen újra mindent, amit a szerver úgyis ellenőriz, de a szerver hibaüzenetét mutassa meg.
> - A backend és a mobil kliens **ugyanazokat a JSON-mezőneveket** használja: egyeztessétek a csapatban, mielőtt mindenki megírja a maga osztályait.

---

# 08 – Kiadás: az APK

| | |
|---|---|
| **Témakör** | az app neve, azonosítója, verziója, ikonja; Debug és Release; APK és AAB; aláírás és kulcstár (keystore); kiadás parancssorból; telepítés emulátorra és telefonra; frissítés |
| **Előfeltétel** | egy működő app (a példa a 06. fejezet Filmpolc appja); parancssor használata |
| **Becsült idő** | 3–4 tanóra |

Eddig az appjaid csak a Visual Studióból indítva kerültek az emulátorra. Egy kész alkalmazást viszont **egyetlen fájlként** kell tudnod átadni, amelyet bárki telepíthet a telefonjára: ez az APK. Ebben a fejezetben a Filmpolc appból kiadható APK lesz. A vizsgaremek mobil kliensét is így adod majd át.

---

## 8.1 Név, azonosító, verzió, ikon

**Cél:** az app a telefon alkalmazáslistájában saját néven és saját ikonnal jelenik meg, és van egyedi azonosítója meg verziószáma.

> **Új elem: az app adatai a projektfájlban**
>
> Az app „személyi adatai” a projektfájlban (`.csproj`) állnak. A *Solution Explorer* ablakban kattints duplán a projekt nevére, és megnyílik. A sablon ezt a négy sort adja:
>
> ```xml
> <ApplicationTitle>MovieShelf</ApplicationTitle>
> <ApplicationId>com.companyname.movieshelf</ApplicationId>
> <ApplicationDisplayVersion>1.0</ApplicationDisplayVersion>
> <ApplicationVersion>1</ApplicationVersion>
> ```
>
> | Elem | Mire való? |
> |---|---|
> | `ApplicationTitle` | az app neve az ikon alatt; lehet ékezetes, lehet benne szóköz |
> | `ApplicationId` | az app **egyedi azonosítója**; a telefon ez alapján dönti el, hogy két telepítőfájl ugyanaz az app-e |
> | `ApplicationDisplayVersion` | a felhasználónak szóló verziószám, például `1.0` vagy `2.3.1` |
> | `ApplicationVersion` | egész szám, a telefon ebből tudja, melyik változat az újabb; **minden kiadásnál növelni kell** |
>
> Az `ApplicationId` szokásos alakja egy fordított internetcím: `hu.vezeteknev.appnev`. Csak ékezet nélküli kisbetű, számjegy és pont lehet benne. Ha két appnak ugyanaz az azonosítója, a telefonon a második **felülírja** az elsőt.

> **Új elem: ikon és indítóképernyő**
>
> Az ikon két SVG-fájlból áll össze a `Resources\AppIcon` mappában: az `appicon.svg` a háttér, az `appiconfg.svg` az előtér. A fordító ezekből állítja elő az összes méretet, amit az Android és a Windows kér. Az indítóképernyő (splash screen) képe a `Resources\Splash\splash.svg`; ez látszik, amíg az app betölt.
>
> Az Android az ikont körre, lekerekített négyzetre vagy más alakra vágja, készüléktől függően. Ezért az előtér rajza maradjon a kép **középső kétharmadában**.

**Működés:**

1. Nyisd meg a `MovieShelf` projektet, és a projektfájlban írd át az adatokat (a `vezeteknev` helyére a sajátod kerül, ékezet nélkül):

   ```xml
   <ApplicationTitle>Filmpolc</ApplicationTitle>
   <ApplicationId>hu.vezeteknev.filmpolc</ApplicationId>
   ```

2. Cseréld le az előtér rajzát. Az `appiconfg.svg` teljes tartalma legyen ez a négy téglalap: három „film a polcon”.

   ```xml
   <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 456 456">
       <rect x="150" y="150" width="40" height="140" fill="white" />
       <rect x="208" y="130" width="40" height="160" fill="white" />
       <rect x="266" y="170" width="40" height="120" fill="white" />
       <rect x="130" y="300" width="196" height="16" fill="white" />
   </svg>
   ```

3. A háttér színe **két helyen** szerepel, és mindkettőt át kell írni, például erre: `#1F4E79`. Az egyik az `appicon.svg`: ez egyetlen színes téglalap, a `fill="#512BD4"` értékét cseréld le. A másik a projektfájl `MauiIcon` sorának `Color` tulajdonsága. Az indítóképernyő színét a `MauiSplashScreen` sor `Color` tulajdonsága adja: azt is írd át.
4. Futtasd az appot az emulátoron, majd lépj ki belőle, és keresd meg az alkalmazások listájában.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| megnyitod az emulátor alkalmazáslistáját (húzd felfelé a kezdőképernyőt) | az app *Filmpolc* néven szerepel, az új ikonnal |
| megkeresed a régi *MovieShelf* ikont | az is megvan még: az új azonosító miatt a telefon **másik appnak** látja |
| elindítod a *Filmpolc* appot | indulás közben a saját színű indítóképernyő látszik |
| a régi *MovieShelf* ikont hosszan nyomva: *App info → Uninstall* | a régi app eltűnik, az új marad |

Ha az ikon háttere lila maradt, az `appicon.svg` kimaradt: a benne lévő téglalap eltakarja a `Color` értékét. Ha az ikon egyáltalán nem változik meg, a *Build → Clean Solution*, majd az újbóli futtatás segít.

**Képernyőkép:** a *Filmpolc* az emulátor alkalmazáslistájában, az új ikonnal.

<p class="figure"><img class="shot" src="img/shot_launcher.png" alt="A Filmpolc ikonja az alkalmazáslistában" width="180"></p>

**Továbbfejlesztési lehetőségek:**

- Rajzolj saját ikont egy vektorgrafikus programmal, és mentsd SVG-ként az `appiconfg.svg` helyére. A vászon legyen négyzet, a rajz maradjon középen.
- Cseréld le az indítóképernyő képét is (`splash.svg`).

---

## 8.2 Debug és Release, APK és AAB

**Cél:** érted, miben különbözik a fejlesztői és a kiadott változat, és miért kell az appot aláírni. Ebben a feladatban nincs kód.

> **Új elem: Debug és Release**
>
> A Visual Studio eszköztárában a futtatás gombja mellett áll a **konfiguráció**: `Debug` vagy `Release`.
>
> | | Debug | Release |
> |---|---|---|
> | Mire való? | fejlesztésre, hibakeresésre | átadásra, kiadásra |
> | Töréspont, Hot Reload | működik | nem működik |
> | Sebesség | lassabb indulás | előre lefordított kód, gyorsabb indulás |
> | Fordítási idő | rövid | hosszú (percek) |
> | Másolható másik telefonra? | **nem**: a fejlesztői változat fájljainak egy részét a Visual Studio külön tölti a készülékre | **igen** |
>
> Az üres sablonapp Debug telepítőfájlja nagyjából 12 MB, a Release változaté 28 MB: a kiadott appban benne van minden, ami a futáshoz kell.

> **Új elem: APK és AAB**
>
> - Az **APK** (Android Package) az Android telepítőfájlja: egyetlen fájl, amely a telefonra másolva telepíthető. Ezt adod át, ha az appot közvetlenül akarod eljuttatni valakihez.
> - Az **AAB** (Android App Bundle) a Google Play áruházba feltöltendő formátum. Közvetlenül nem telepíthető: az áruház készít belőle APK-t minden készüléktípusra.
>
> A kiadás alapból mindkettőt elkészíti. Nekünk az APK kell.

> **Új elem: aláírás és kulcstár**
>
> Az Android csak **aláírt** (signed) appot telepít. Az aláírás egy titkos kulccsal készül, és azt bizonyítja, hogy az app attól származik, akinél a kulcs van. A telefon egy app frissítését csak akkor fogadja el, ha **ugyanazzal a kulccsal** írták alá, mint a már telepített változatot: így más nem adhat ki „frissítést” a te appodhoz.
>
> A kulcsot a **kulcstár** (keystore) nevű, jelszóval védett fájl őrzi. Fejlesztés közben a Visual Studio egy saját, fejlesztői kulccsal ír alá, ezért eddig nem találkoztál vele. Kiadáshoz saját kulcstár kell.
>
> Két dolgot jegyezz meg egy életre:
>
> - **Ha a kulcstár vagy a jelszava elvész, az appot többé nem tudod frissíteni.** Készíts róla biztonsági másolatot.
> - **A kulcstár és a jelszó titok.** Nem kerülhet nyilvános GitHub-repóba, és a jelszót ne írd a projektfájlba.

**Ellenőrizd** (válaszolj a saját szavaiddal):

| Kérdés | A válasz lényege |
|---|---|
| Miért nem elég a `bin\Debug` mappában talált APK-t elküldeni valakinek? | fejlesztői kulccsal van aláírva, és a futáshoz szükséges fájlok egy része nincs benne |
| Melyik fájlt töltenéd fel a Google Play áruházba, és melyiket küldenéd el egy osztálytársadnak? | az AAB-t az áruházba, az APK-t az osztálytársnak |
| Mi történik, ha egy appot másik kulccsal aláírva próbálsz frissíteni? | a telefon elutasítja a telepítést |

---

## 8.3 A kulcstár elkészítése

**Cél:** van egy saját kulcstárad, amellyel az appjaidat aláírod.

> **Új elem: `keytool`**
>
> A kulcstárat a `keytool` nevű parancssori program készíti. A Java fejlesztőkészlet (JDK) része, amelyet a Visual Studio a MAUI-val együtt telepített, de a parancssor magától nem találja meg: a teljes útvonalával kell elindítani. A helye:
>
> ```text
> C:\Program Files\Android\openjdk\jdk-21.0.8\bin\keytool.exe
> ```
>
> A `jdk-…` mappa neve a verziótól függ: nézd meg a Fájlkezelőben, nálad pontosan mi a neve.

**Működés:**

1. A Visual Studióban nyisd meg a terminált: *View → Terminal*. A terminál a solution mappájában nyílik; lépj be a projekt mappájába (ahol a `.csproj` fájl van): `cd MovieShelf`
2. Add ki ezt a két parancsot. Az első eltárolja a `keytool` útvonalát, a második elkészíti a kulcstárat. A sor végi `` ` `` jel a PowerShellben azt jelenti: a parancs a következő sorban folytatódik.

   ```powershell
   $keytool = "C:\Program Files\Android\openjdk\jdk-21.0.8\bin\keytool.exe"

   & $keytool -genkeypair -v -keystore filmpolc.keystore -alias filmpolc `
       -keyalg RSA -keysize 2048 -validity 10000
   ```

3. A program angolul kérdez. Sorban:

   | Kérdés | Mit írj? |
   |---|---|
   | *Enter keystore password* | egy legalább hat karakteres jelszó (gépelés közben nem látszik) |
   | *Re-enter new password* | ugyanaz még egyszer |
   | *What is your first and last name?* | a neved |
   | *organizational unit*, *organization* | például az osztályod és az iskolád; üresen is hagyható |
   | *City or Locality*, *State or Province* | a város és a megye; üresen is hagyható |
   | *two-letter country code* | `HU` |
   | *Is CN=…, C=HU correct?* | `yes` (a sima Enter itt nemet jelent) |

4. A projekt mappájában megjelent a `filmpolc.keystore` fájl. A jelszót jegyezd fel biztos helyre.

A parancs részei: a `-keystore` a fájl neve, az `-alias` a kulcs neve a tárban (egy tárban több kulcs is lehet), a `-validity` az érvényesség napokban (10 000 nap nagyjából 27 év).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| a terminálban: `dir *.keystore` | megjelenik a `filmpolc.keystore`, a mérete 2–3 KB |
| `& $keytool -list -keystore filmpolc.keystore`, majd a jelszó | egy bejegyzést listáz: `filmpolc`, *PrivateKeyEntry* |
| ugyanez rossz jelszóval | hibaüzenet: a jelszó nem jó |

> **Ha a projekted Git-repóban van:** a kulcstár ne kerüljön fel a GitHubra. Vedd fel a `.gitignore` fájlba ezt a sort: `*.keystore`, és a fájlról tarts másolatot máshol (például egy pendrive-on).

---

## 8.4 Kiadás parancssorból

**Cél:** elkészül az aláírt, telepíthető APK.

> **Új elem: `dotnet publish`**
>
> A `dotnet publish` parancs kiadható változatot készít a projektből. A fontosabb részei:
>
> | Kapcsoló | Jelentés |
> |---|---|
> | `-f net10.0-android` | melyik platformra (framework) |
> | `-c Release` | melyik konfigurációban |
> | `-p:AndroidKeyStore=true` | írja alá az appot |
> | `-p:AndroidSigningKeyStore=…` | a kulcstár fájlja |
> | `-p:AndroidSigningKeyAlias=…` | a kulcs neve a tárban |
> | `-p:AndroidSigningKeyPass=…` és `-p:AndroidSigningStorePass=…` | a jelszó, mindkét helyre ugyanaz |

**Működés:**

1. A projektfájlban állítsd be a verziót. Első kiadásnál maradhat `1.0` és `1`.
2. A terminálban, a projekt mappájában add ki a parancsot (a `JELSZO` helyére a kulcstár jelszava kerül):

   ```powershell
   dotnet publish -f net10.0-android -c Release `
       -p:AndroidKeyStore=true `
       -p:AndroidSigningKeyStore=filmpolc.keystore `
       -p:AndroidSigningKeyAlias=filmpolc `
       -p:AndroidSigningKeyPass=JELSZO `
       -p:AndroidSigningStorePass=JELSZO
   ```

3. Várj. A Release fordítás **több perc** (a Filmpolc egy átlagos gépen 5–6 perc): a fordító kihagyja a csomagból a nem használt kódot, és az app egy részét előre gépi kódra fordítja, hogy gyorsabban induljon.
4. A kész fájlok a `bin\Release\net10.0-android\publish` mappába kerülnek:

   | Fájl | Mi ez? |
   |---|---|
   | `hu.vezeteknev.filmpolc-Signed.apk` | **ez a telepíthető, aláírt APK** |
   | `hu.vezeteknev.filmpolc-Signed.aab` | aláírt csomag a Google Play áruházhoz |
   | `hu.vezeteknev.filmpolc.aab` | ugyanez aláírás nélkül |

   A fájl neve az `ApplicationId`. Átadás előtt nyugodtan nevezd át: `filmpolc-1.0.apk`.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| lefut a parancs | a végén nincs hiba (*error*), a `publish` mappában ott a három fájl |
| megnézed a `-Signed.apk` méretét | néhányszor tíz megabájt |

Ha a parancs hibával áll meg, a hibaüzenet kódja megmondja, mi a baj:

| Hibaüzenet | Ok |
|---|---|
| `error XA4310: … file … could not be found` | a kulcstár fájlneve nem jó, vagy nem a projekt mappájában állsz |
| `error MSB6006: "java.exe" exited with code 2` | rossz a jelszó (a hibaüzenet erről nem szól, de ez az oka) |

> **Vigyázz: sikertelen aláírás után takaríts!** Ha a kiadás az aláírásnál bukott el, a következő futás hiba nélkül véget érhet úgy, hogy a `publish` mappában lévő `-Signed.apk` valójában **nincs aláírva**. Az ilyen fájlt a telefon nem telepíti (`INSTALL_PARSE_FAILED_NO_CERTIFICATES`). Hiba után ezért töröld a projekt `bin` és `obj` mappáját, és add ki újra a parancsot a jó adatokkal. Ugyanezért ne lepődj meg, ha egy elírt jelszó nem okoz hibát: ha a forrás nem változott, a fordító nem csomagol és nem ír alá újra.

A parancsba írt jelszó ott marad a terminál előzményei között. Saját gépen, tanuláshoz ez elfogadható; a szakmában a jelszót környezeti változóból vagy fájlból adják meg (`env:` és `file:` előtag), hogy sehol ne látsszon.

**Továbbfejlesztési lehetőségek:**

- Ha csak APK kell, a `-p:AndroidPackageFormats=apk` kapcsolóval az AAB el sem készül. Ilyenkor a `publish` mappában az aláírt `-Signed.apk` mellett egy aláíratlan `.apk` is van: mindig a `-Signed` nevűt add át.
- Mentsd a parancsot egy `publish-android.ps1` fájlba a projekt mellé, a jelszó nélkül: a szkript kérje be (`Read-Host`).

---

## 8.5 Telepítés és frissítés

**Cél:** az APK-t feltelepíted az emulátorra és egy valódi telefonra, majd kiadsz egy új változatot, amely a régit frissíti.

> **Új elem: `adb`**
>
> Az `adb` (Android Debug Bridge) parancssori program a géped és a telefon (vagy az emulátor) között teremt kapcsolatot: telepít, eltávolít, fájlt másol. A Visual Studióban a *Tools → Android → Android Adb Command Prompt* menü olyan parancssort nyit, amelyben az `adb` azonnal használható.
>
> | Parancs | Mit csinál? |
> |---|---|
> | `adb devices` | a csatlakoztatott készülékek és futó emulátorok listája |
> | `adb install fájl.apk` | telepíti az APK-t |
> | `adb install -r fájl.apk` | telepíti a meglévő változat fölé (frissít) |
> | `adb uninstall hu.vezeteknev.filmpolc` | eltávolítja az appot (az azonosítójával kell megadni) |

**Működés: telepítés az emulátorra**

1. Indítsd el az emulátort (például futtass rajta bármit a Visual Studióból, vagy *Tools → Android → Android Device Manager*).
2. Az emulátoron még ott van az app **fejlesztői** változata, amelyet a Visual Studio telepített. Azt más kulcs írta alá, ezért a kiadott változat nem települ rá. Ha megpróbálod, ez a hiba jön:

   ```text
   Failure [INSTALL_FAILED_UPDATE_INCOMPATIBLE: Existing package hu.vezeteknev.filmpolc
   signatures do not match newer version; ignoring!]
   ```

   Előbb távolítsd el a fejlesztői változatot: `adb uninstall hu.vezeteknev.filmpolc`

3. Telepítsd a kiadott APK-t: az *Adb Command Prompt* ablakban lépj a `publish` mappába, és add ki: `adb install hu.vezeteknev.filmpolc-Signed.apk`. Egyszerűbb út: húzd az APK-fájlt a Fájlkezelőből az emulátor ablakára.
4. Indítsd el az appot az emulátor alkalmazáslistájából.

**Működés: telepítés valódi telefonra**

1. Juttasd el az APK-t a telefonra: USB-kábelen átmásolva, felhőtárhelyről letöltve vagy magadnak e-mailben elküldve.
2. A telefonon koppints a fájlra. Az Android megkérdezi, engedélyezed-e az *ismeretlen forrásból* származó appok telepítését annak a programnak, amelyből a fájlt megnyitottad (például a fájlkezelőnek). Engedélyezd, és telepítsd.
3. A telefon figyelmeztethet, hogy az appot nem ismeri (*Play Protect*). Saját appnál ez rendben van: *Telepítés mindenképp*.

> **Változás 2027-ben: fejlesztői ellenőrzés (developer verification).** A Google bejelentése szerint 2027-ben világszerte bevezetik, hogy a Google által hitelesített Android-telefonokra alapesetben csak **igazolt fejlesztő** appja települ, akkor is, ha nem az áruházból származik. A nem igazolt fejlesztő APK-ja ezután `adb`-vel, vagy a telefonon egyszer elvégzett, haladóknak szánt beállítás után telepíthető. Diákoknak ingyenes, korlátozott számú készülékre szóló fiók jár. A részletek még változhatnak, kiadás előtt nézd meg az aktuális szabályt: [Android developer verification](https://support.google.com/android-developer-console/answer/16561738).

**Működés: frissítés**

1. Az appban vegyél fel egy új filmet a polcra, hogy legyen saját adatod.
2. Változtass valamit az appon, például a *Statisztika* oldal egyik feliratán.
3. A projektfájlban növeld a verziót: `ApplicationDisplayVersion` legyen `1.1`, `ApplicationVersion` legyen `2`.
4. Add ki újra a 8.4 feladat parancsát, **ugyanazzal a kulcstárral**.
5. Telepítsd az új APK-t a régi fölé: `adb install -r …`, vagy húzd az emulátorra.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| `adb devices` futó emulátor mellett | egy sor: `emulator-5554   device` |
| a fejlesztői változat fölé telepíted a kiadottat | `INSTALL_FAILED_UPDATE_INCOMPATIBLE` |
| eltávolítás után telepíted | `Success`, az app megjelenik az alkalmazáslistában |
| elindítod a kiadott appot | érezhetően gyorsabban indul, mint a Visual Studióból futtatva |
| az 1.1-es változatot az 1.0 fölé telepíted | `Success`; az app új változata fut, és **a felvett filmed megmaradt** |
| az appot hosszan nyomva: *App info* | a verzió: 1.1 |
| készítesz egy **másik** kulcstárat, azzal írod alá az 1.2-es változatot, és megpróbálod telepíteni | a telepítés meghiúsul: az aláírás nem egyezik |

**Továbbfejlesztési lehetőségek:**

- Futtasd az appot a saját telefonodon közvetlenül a Visual Studióból. Ehhez a telefonon be kell kapcsolni a fejlesztői beállításokat (*Beállítások → A telefon névjegye*, hétszer koppints a *Build-szám* sorra), azon belül az *USB-hibakeresés* kapcsolót. USB-kábellel csatlakoztatva a telefon megjelenik a futtatás gombja melletti listában.
- A Visual Studio menüjéből is kiadható az app: `Release` konfigurációban a *Solution Explorer* ablakban jobb gomb a projekten, *Publish…*, majd az *Archive Manager* ablakban *Distribute… → Ad Hoc*. A kulcstárat itt egy párbeszédablak készíti el. Előtte a projekt tulajdonságai között (*Android → Options*) a Release csomagformátumot állítsd `apk` értékre.

---

## Gyakorló feladatok

1. **Saját app kiadása.** Válaszd ki a kedvenc appodat az eddigiek közül (például a 4.5 bevásárlólistát vagy a 7.4 időjárást). Adj neki nevet, azonosítót, ikont, és készíts belőle aláírt APK-t a már meglévő kulcstáraddal.
2. **Csere.** Cserélj APK-t egy osztálytársaddal, és telepítsétek egymás appját az emulátorra. Mi történik, ha mindketten ugyanazt az `ApplicationId` értéket hagytátok meg a sablonból?
3. **Kiadási jegyzőkönyv.** Írd le lépésről lépésre, saját szavaiddal, hogyan lesz a projektből telepített app a telefonon. Tíz sornál ne legyen hosszabb. Ezt a vizsgaremek dokumentációjában is felhasználhatod.
4. **Kérdések.** (a) Miért kell minden kiadásnál növelni az `ApplicationVersion` értékét? (b) Mi a különbség az APK és az AAB között? (c) Mi történik, ha elveszted a kulcstárat? (d) Miért nem jó ötlet a kulcstár jelszavát a projektfájlba írni?

> **Vizsgaremekhez**
>
> A mobil klienst telepíthető formában kell bemutatni: ez az aláírt APK. Néhány tanács:
>
> - A csapatnak **egy** kulcstára legyen, és legalább ketten tudják, hol van, és mi a jelszava. Nyilvános repóba ne kerüljön.
> - Az `ApplicationId` a projekt elején dőljön el, és utána ne változzon.
> - A kiadott appban a szerver címe ne a `10.0.2.2` legyen (7.5 feladat), és a titkosítatlan HTTP engedélye csak a Debug változatban éljen.
> - A bemutató előtti napon telepítsétek az APK-t egy **tiszta** emulátorra vagy telefonra, és próbáljátok végig: a Release változat néha ott hibázik, ahol a Debug nem.

---

# 09 – Záróprojekt: egy kódbázis, két platform

| | |
|---|---|
| **Témakör** | egy teljes alkalmazás megtervezése és felépítése; mappák és névterek; az ipari felépítés: MVVM a CommunityToolkit.Mvvm csomaggal, dependency injection; JSON adatfájl a csomagban; `BindableLayout`; alkalmazkodás a képernyő méretéhez és a platformhoz (`SizeChanged`, `OnIdiom`, `OnPlatform`, `CreateWindow`); kiadás Androidra és Windowsra |
| **Előfeltétel** | a 04–08. fejezet, különösen az 05. (adatkötés, ViewModel, parancs) |
| **Becsült idő** | 12–14 tanóra |

Ebben a fejezetben azt rakod össze, amit eddig tanultál. A **Kirándulástervező** appban a felhasználó magyar hegycsúcsok között böngészik, megnézi a kiválasztott hely időjárás-előrejelzését, és dátummal tervbe veszi a túrát. A terveit az app megjegyzi.

Egy dologban ez az app más, mint az eddigiek: **úgy épül fel, ahogy egy munkahelyi projekt**. A 06–08. fejezet appjaiban az oldal code-behind fájlja végzett minden munkát, hogy egyszerre csak egy új dologra kelljen figyelned. Itt minden oldal mögött ViewModel áll (05. fejezet), az ismétlődő kódot egy NuGet-csomag írja meg helyetted, és az osztályokat a rendszer adja össze. Hogy mi változik és miért, azt a 9.1 feladat mondja el.

A fejezet második fele arról szól, amiért a .NET MAUI létezik: **ugyanaz a projekt** Androidon és Windowson is fut. Megnézed, mit kell tenni azért, hogy mindkét helyen jól is nézzen ki, és a végén mindkét platformra kiadod.

---

## 9.1 Terv és váz

**Cél:** megtervezed az app képernyőit, és felépíted az üres vázat: mappák, oldalak, fülek, útvonalak.

**UI-vázlat:** az app három képernyője telefonon.

<p class="figure"><img src="img/ui_trip_phone.svg" alt="Kirándulástervező: úti célok és részletek" width="430"></p>

<p class="figure"><img src="img/ui_trip_plans.svg" alt="Kirándulástervező: terveim" width="201"></p>

> **Új elem: képernyőtérkép**
>
> Mielőtt kódot írsz, írd össze, milyen képernyők lesznek, és honnan hová lehet eljutni:
>
> | Képernyő | Mit mutat? | Hová vezet? |
> |---|---|---|
> | 1. Úti célok (fül) | a csúcsok listája, keresővel | koppintásra a 2. képernyő |
> | 2. Úti cél | egy csúcs adatai, előrejelzés, tervbe vétel | *Tervbe veszem* után vissza az 1.-re |
> | 3. Terveim (fül) | a tervezett túrák időrendben, törléssel | – |
>
> Ebből már látszik az `AppShell` tartalma: két fül és egy regisztrált útvonal.

> **Új elem: mappák és névterek**
>
> Egy ekkora projektben már nem áttekinthető, ha minden fájl egy helyen van. A szokásos felosztás:
>
> | Mappa | Mi kerül bele? | Névtér |
> |---|---|---|
> | `Models` | az adatok osztályai | `TripPlanner.Models` |
> | `Services` | adattárak, hálózati hívások | `TripPlanner.Services` |
> | `ViewModels` | az oldalak logikája: minden oldalhoz egy ViewModel | `TripPlanner.ViewModels` |
> | `Pages` | az oldalak (XAML és code-behind) | `TripPlanner.Pages` |
>
> A Visual Studio a mappában létrehozott osztálynak a mappa nevével bővített névteret ad. Ennek két következménye van:
>
> - C#-ban a másik mappa osztályaihoz `using` kell: `using TripPlanner.Models;`
> - XAML-ben minden névtérhez saját előtag tartozik. A `local:` helyett beszédes neveket adunk:
>
>   ```xml
>   xmlns:models="clr-namespace:TripPlanner.Models"
>   xmlns:viewmodels="clr-namespace:TripPlanner.ViewModels"
>   xmlns:pages="clr-namespace:TripPlanner.Pages"
>   ```

> **Eddig így volt, innentől így lesz: az app felépítése**
>
> | | Eddig (06–08. fejezet) | Innentől (09. fejezet) |
> |---|---|---|
> | **Hol van az oldal logikája?** | a code-behind fájlban, eseménykezelőkben | külön osztályban, a ViewModelben |
> | **Hogyan kerül adat a felületre?** | a kód írja át a vezérlőt: `nameLabel.Text = …;` | adatkötéssel: `Text="{Binding Destination.Name}"` |
> | **Mi történik koppintáskor?** | eseménykezelő fut: `Clicked="OnPlanClicked"` | parancs fut: `Command="{Binding PlanCommand}"` |
> | **Ki írja meg az értesítést és a parancsot?** | te, kézzel (05. fejezet) | a CommunityToolkit.Mvvm csomag (9.2 feladat) |
> | **Hogyan éri el az oldal az adattárat?** | `static` osztály, a nevével: `MovieStore.Movies` | megkapja a konstruktorában (9.2 feladat) |
> | **Kap-e nevet a vezérlő?** | igen, ha a kód hivatkozik rá | ritkán: a kötéshez nem kell név |
>
> **Miért éri meg?** Egy háromoldalas appot code-behind fájlokkal is jól meg lehet írni, a Filmpolc ilyen volt. A szakmában mégis ez a felépítés (MVVM, 5.4 feladat) a megszokott, három okból:
>
> - **Tesztelhető.** A ViewModel közönséges C# osztály, nem tud a képernyőről. Az 5.3 feladat számlálója emulátor nélkül is kipróbálható: létrehozod, meghívod a parancsát, megnézed az eredményt. Egy code-behind fájllal ezt nem lehet megtenni. Ahol a ViewModel a `Shell.Current` vagy a `FileSystem` szolgáltatását is használja (ebben az appban ilyen lesz), ott még egy lépés kell: ezek csak futó appban működnek, ezért a teszthez interfész mögé kerülnek (C.2).
> - **Szétválik a munka.** A megjelenés a XAML-ben van, a működés a ViewModelben. Ha a felületet átrendezed, a logikához nem kell nyúlnod, és fordítva. Csapatban ketten dolgozhatnak ugyanazon az oldalon.
> - **Nagyban is áttekinthető.** Egy tízoldalas appban a code-behind fájlok több száz sorosra nőnek, és keveredik bennük a megjelenés, az adatkezelés és a hálózat. Itt mindennek megvan a helye.
>
> Az ára: több fájl és néhány új fogalom. A vizsgaremek és egy munkahelyi projekt már akkora, hogy megtérül.

**Működés:**

1. Hozz létre új projektet `TripPlanner` néven, és vedd fel a négy mappát (*Add → New Folder*).
2. A `Pages` mappában hozz létre három oldalt: `DestinationsPage`, `DestinationDetailsPage`, `TripsPage`. Mindegyikre egyelőre egy felirat kerül. A sablon `MainPage` oldalát töröld.
3. Az `AppShell.xaml` két füle:

```xml
<?xml version="1.0" encoding="UTF-8" ?>
<Shell xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
       xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
       xmlns:pages="clr-namespace:TripPlanner.Pages"
       x:Class="TripPlanner.AppShell">

    <TabBar>

        <ShellContent Title="Úti célok"
                      ContentTemplate="{DataTemplate pages:DestinationsPage}" />

        <ShellContent Title="Terveim"
                      ContentTemplate="{DataTemplate pages:TripsPage}" />

    </TabBar>

</Shell>
```

4. Az `AppShell.xaml.cs` konstruktorában regisztráld a részletek oldal útvonalát. A fájl elejére kell: `using TripPlanner.Pages;`
5. A projektfájlban add meg az app nevét és azonosítóját (8.1 feladat): `Kirándulástervező`, `hu.vezeteknev.kirandulastervezo`.

**A teljes kód:** [`samples/Ch09/TripPlanner`](samples/Ch09/TripPlanner), benne: [`AppShell.xaml`](samples/Ch09/TripPlanner/AppShell.xaml), [`AppShell.xaml.cs`](samples/Ch09/TripPlanner/AppShell.xaml.cs) (az egész záróprojekt kész állapota).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| elindítod az appot az emulátoron | két fül: *Úti célok* és *Terveim*, mindkettő a saját feliratát mutatja |
| elindítod Windowson | ugyanez, ablakban; a fülek felül vannak |
| megnyitod az egyik oldal `.xaml.cs` fájlját | a névtér `TripPlanner.Pages` |

---

## 9.2 Úti célok

**Cél:** az első fül a hegycsúcsok listáját mutatja magasság szerint csökkenő sorrendben. A keresőmezővel név és tájegység szerint szűrhető.

> **Új elem: JSON adatfájl a csomagban**
>
> A 4.3 feladatban CSV-fájlt olvastál a `Resources\Raw` mappából, és magad daraboltad a sorokat. Ha az adatfájl JSON, a darabolást a `JsonSerializer` elvégzi: a megnyitott fájlból egy lépésben objektumlistát készít.
>
> ```csharp
> using Stream stream = await FileSystem.OpenAppPackageFileAsync("destinations.json");
>
> JsonSerializerOptions options = new(JsonSerializerDefaults.Web);
> List<Destination>? loaded =
>     await JsonSerializer.DeserializeAsync<List<Destination>>(stream, options);
> ```
>
> A `JsonSerializerDefaults.Web` beállítás azt kéri, amit a `GetFromJsonAsync()` magától is tud: a kisbetűvel kezdődő JSON-neveket párosítsa a nagybetűs tulajdonságokkal.

> **Új elem: NuGet-csomag, CommunityToolkit.Mvvm**
>
> Az 5.2–5.4 feladatban minden tulajdonsághoz adattagot, `get` és `set` ágat és `OnPropertyChanged()` hívást írtál, minden parancshoz tulajdonságot és egy sort a konstruktorba. Ez mindig ugyanaz a minta. **Miért váltunk?** Mert amit gépiesen ismételni kell, azt a gép jobban csinálja: nem gépeli el a tulajdonság nevét, és nem felejti ki az értesítést. A szakmában ezt a kódot nem írják kézzel.
>
> A **CommunityToolkit.Mvvm** a Microsoft által gondozott, ingyenes csomag, amely megírja helyetted. Az ilyen, a projekthez letölthető kész kódot **NuGet-csomagnak** (NuGet package) hívják. Így telepíted: *Solution Explorer*, jobb gomb a projekten, *Manage NuGet Packages…*, a *Browse* lapon keresd meg a `CommunityToolkit.Mvvm` nevet, és nyomd meg az *Install* gombot. A letöltéshez internet kell.
>
> | Kézzel (05. fejezet) | A csomaggal |
> |---|---|
> | az osztály megvalósítja az `INotifyPropertyChanged` interfészt, és megírja az `OnPropertyChanged()` metódust | az osztály az `ObservableObject` osztályból származik: abban mindez benne van |
> | adattag, `get`, `set`, benne az értesítés | `[ObservableProperty]` a tulajdonság fölött |
> | `ICommand` tulajdonság és `new Command(…)` a konstruktorban | `[RelayCommand]` a metódus fölött |
>
> Ugyanaz a tulajdonság kétféleképpen:
>
> ```csharp
> // kézzel
> string filterText = "";
>
> public string FilterText
> {
>     get { return filterText; }
>     set
>     {
>         filterText = value;
>         OnPropertyChanged(nameof(FilterText));
>     }
> }
> ```
>
> ```csharp
> // a csomaggal
> [ObservableProperty]
> public partial string FilterText { get; set; } = "";
> ```
>
> - A szögletes zárójelben álló szó **attribútum**: megjegyzés a fordítónak arról, ami alatta áll. (A `[JsonPropertyName]` attribútummal a 7.2 feladatban találkoztál.)
> - A `partial` szó azt jelenti: a tulajdonság törzse **máshol** van megírva. A csomag a fordítás közben létrehoz egy fájlt, amelyben ott a `get`, a `set` és az értesítés. Ezért az osztály elé is kell a `partial` szó. Az ilyen kódot író eszköz neve **forrásgenerátor** (source generator).
> - A `[RelayCommand]` a metódus nevéből képezi a parancs nevét: az `Open()` vagy `OpenAsync()` metódusból `OpenCommand` lesz. A XAML-ben ugyanúgy kötöd, mint eddig.
> - Ha a tulajdonság változásakor tenned is kell valamit, írj egy `partial void On…Changed()` metódust: a `FilterText` változásakor az `OnFilterTextChanged()` fut le.
>
> Amit az 05. fejezetben tanultál, nem veszett kárba: a csomag pontosan azt a kódot írja meg, amelyet ott kézzel írtál. Ha egy gépen nincs internet, és a csomag nem tölthető le, a kézi forma mindig működik.

> **Új elem: dependency injection**
>
> A 6.2 feladatban a közös adattár `static` osztály volt: bármelyik oldal elérte a nevével. **Miért váltunk?** Mert így az oldal kódjába bele van égetve, **melyik** adattárat használja: nem lehet kicserélni egy tesztadatokat adó változatra, és a kódból nem látszik, mire van szüksége egy osztálynak.
>
> A másik út: az osztály **a konstruktorában kéri el**, amire szüksége van, és a rendszer gondoskodik róla, hogy megkapja. Ez a **dependency injection** (DI, függőséginjektálás).
>
> ```csharp
> public DestinationsViewModel(DestinationStore store)
> {
>     this.store = store;
> }
> ```
>
> Ehhez a `MauiProgram.cs` fájlban **regisztrálod** az osztályokat, vagyis megmondod, miből hány példány készüljön:
>
> - `AddSingleton`: az egész appban **egyetlen** példány készül, mindenki ugyanazt kapja. Adattárakhoz és szolgáltatásokhoz ez való; ez felel meg a `static` osztálynak.
> - `AddTransient`: minden kérésre **új** példány készül. Oldalaknál és ViewModeleknél ez a szokásos.
>
> A lánc magától összeáll: a `Shell` létrehozza az oldalt, az oldal konstruktora ViewModelt kér, a ViewModel konstruktora adattárat kér, és a rendszer mindegyiket odaadja. Sehol nem írsz `new` szót. Az ASP.NET Core ugyanezt a rendszert használja: ha a backendben már találkoztál vele, itt ugyanaz.

**Az adatfájl:** a `Resources\Raw` mappába hozz létre egy [`destinations.json`](data/destinations.json) fájlt. Tizenkét csúcs van benne; az első kettő:

```json
[
  { "name": "Kékes", "region": "Mátra", "elevation": 1014,
    "latitude": 47.872, "longitude": 20.009,
    "description": "Magyarország legmagasabb pontja; a csúcson tévétorony és kilátó áll." },
  { "name": "Galya-tető", "region": "Mátra", "elevation": 964,
    "latitude": 47.917, "longitude": 19.921,
    "description": "A Mátra második legmagasabb csúcsa, kilátóval." }
]
```

A teljes fájl a fenti hivatkozáson, illetve a [kiadási oldalról](https://github.com/JuhaszZoltan/DotNetMaui2026/releases/latest) letölthető `DotNetMauiFiles…` zip fájl `data` mappájában van. A saját környéked csúcsaival bővítheted. A koordináták közelítők.

**Felület:** a `DestinationsPage.xaml` kereső és lista. Egy úti cél egy lekerekített keretű kártya (`Border`, 3.1 feladat). A gyökérelemben az `x:DataType` megadja, melyik ViewModel tulajdonságaira hivatkoznak a kötések (5.2 feladat); egyik vezérlőnek sincs neve, mert a kód nem hivatkozik rájuk. A `Grid` első sorai és a kis felirat egyelőre egyszerűbbek lehetnek: a `Padding` legyen `12`, a felirat szövege *Koppints egy úti célra!*. A 9.5 feladatban kapják meg a végső alakjukat.

Az oldal eleje:

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             xmlns:models="clr-namespace:TripPlanner.Models"
             xmlns:viewmodels="clr-namespace:TripPlanner.ViewModels"
             x:Class="TripPlanner.Pages.DestinationsPage"
             x:DataType="viewmodels:DestinationsViewModel"
             Title="Úti célok">

    <Grid Padding="{OnIdiom Phone=12, Desktop=24}"
          RowDefinitions="Auto,Auto,*"
          RowSpacing="8">

        <SearchBar Grid.Row="0"
                   Text="{Binding FilterText}"
                   Placeholder="név vagy tájegység" />

        <Label Grid.Row="1"
               Text="{OnPlatform Android='Koppints egy úti célra!',
                                 WinUI='Kattints egy úti célra!'}"
               FontSize="12"
               TextColor="Gray" />
```

A lista és a kártya sablonja:

```xml
        <CollectionView Grid.Row="2"
                        ItemsSource="{Binding Destinations}"
                        SelectionMode="Single">

            <CollectionView.ItemTemplate>
                <DataTemplate x:DataType="models:Destination">

                    <Border Margin="4"
                            Padding="14,10"
                            StrokeShape="RoundRectangle 10">
                        <VerticalStackLayout Spacing="2">
                            <Label Text="{Binding Name}"
                                   FontSize="17"
                                   FontAttributes="Bold" />
                            <Label Text="{Binding Info}"
                                   TextColor="Gray" />
                        </VerticalStackLayout>
                    </Border>

                </DataTemplate>
            </CollectionView.ItemTemplate>
```

A vége az üres lista szövege:

```xml
            <CollectionView.EmptyView>
                <Label Text="Nincs találat."
                       Padding="16"
                       HorizontalOptions="Center" />
            </CollectionView.EmptyView>

        </CollectionView>

    </Grid>

</ContentPage>
```

**Működés:**

1. Telepítsd a `CommunityToolkit.Mvvm` csomagot (lásd a dobozt).
2. A `Models\Destination.cs` a JSON mezőit követi:

```csharp
namespace TripPlanner.Models;

public class Destination
{
    public string Name { get; set; } = "";
    public string Region { get; set; } = "";
    public int Elevation { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string Description { get; set; } = "";

    public string Info => $"{Region} · {Elevation} m";
}
```

3. A `Services\DestinationStore.cs` egyszer tölti be a fájlt, utána a memóriából szolgál ki. Közönséges osztály, nem `static`:

```csharp
using System.Text.Json;
using TripPlanner.Models;

namespace TripPlanner.Services;

public class DestinationStore
{
    public List<Destination> Destinations { get; private set; } = new();

    public async Task LoadAsync()
    {
        if (Destinations.Count > 0)
        {
            return;
        }

        using Stream stream = await FileSystem.OpenAppPackageFileAsync("destinations.json");

        JsonSerializerOptions options = new(JsonSerializerDefaults.Web);
        List<Destination>? loaded =
            await JsonSerializer.DeserializeAsync<List<Destination>>(stream, options);

        Destinations = loaded ?? new List<Destination>();
    }
}
```

4. A `ViewModels\DestinationsViewModel.cs` az oldal állapota: a megjelenítendő úti célok és a keresőszöveg. Az adattárat a konstruktorában kapja meg. A fájl elejére kell: `using CommunityToolkit.Mvvm.ComponentModel;`, továbbá a `TripPlanner.Models` és a `TripPlanner.Services` névtér.

   ```csharp
   public partial class DestinationsViewModel : ObservableObject
   ```

```csharp
DestinationStore store;

public DestinationsViewModel(DestinationStore store)
{
    this.store = store;
}

[ObservableProperty]
public partial List<Destination> Destinations { get; set; } = new();

[ObservableProperty]
public partial string FilterText { get; set; } = "";
```

5. A betöltést az oldal kéri majd, amikor megjelenik. A szűrés a 4.4 feladatból ismerős, az `OrdinalIgnoreCase` is a magyar kettős betűk miatt áll ott; az eredmény a `Destinations` tulajdonságba kerül, és mivel az értesít, a lista magától frissül. A kereső minden leütése átírja a `FilterText` tulajdonságot, ezért az `OnFilterTextChanged()` metódus újraszűr:

```csharp
public async Task LoadAsync()
{
    await store.LoadAsync();
    ApplyFilter();
}

partial void OnFilterTextChanged(string value)
{
    ApplyFilter();
}

private void ApplyFilter()
{
    string text = (FilterText ?? "").Trim();

    Destinations = store.Destinations
        .Where(d => d.Name.Contains(text, StringComparison.OrdinalIgnoreCase)
                 || d.Region.Contains(text, StringComparison.OrdinalIgnoreCase))
        .OrderByDescending(d => d.Elevation)
        .ToList();
}
```

6. A `DestinationsPage.xaml.cs` fájlban alig marad kód. Az oldal a konstruktorában megkapja a ViewModelt, beállítja kötési forrásnak (`BindingContext`), megjelenéskor pedig betöltést kér:

```csharp
DestinationsViewModel viewModel;

public DestinationsPage(DestinationsViewModel viewModel)
{
    InitializeComponent();

    this.viewModel = viewModel;
    BindingContext = viewModel;
}

protected override async void OnAppearing()
{
    base.OnAppearing();

    await viewModel.LoadAsync();
}
```

7. A `MauiProgram.cs` fájlban, a `return builder.Build();` sor **elé**, regisztráld az osztályokat. A fájl elejére három `using` sor kell: `TripPlanner.Pages`, `TripPlanner.Services`, `TripPlanner.ViewModels`. A teljes lista így néz ki; egyelőre csak azokat a sorokat írd be, amelyeknek az osztálya már megvan, a többit akkor, amikor elkészül:

```csharp
builder.Services.AddSingleton<DestinationStore>();
builder.Services.AddSingleton<TripStore>();
builder.Services.AddSingleton<WeatherService>();

builder.Services.AddTransient<DestinationsViewModel>();
builder.Services.AddTransient<DestinationDetailsViewModel>();
builder.Services.AddTransient<TripsViewModel>();

builder.Services.AddTransient<DestinationsPage>();
builder.Services.AddTransient<DestinationDetailsPage>();
builder.Services.AddTransient<TripsPage>();
```

> **Figyelem:** ha egy ViewModel vagy egy szolgáltatás **nincs regisztrálva**, az app az oldal megnyitásakor leáll. A hibaüzenet megmondja, mi hiányzik: *Unable to resolve service for type 'TripPlanner.ViewModels.DestinationDetailsViewModel' while attempting to activate 'TripPlanner.Pages.DestinationDetailsPage'*. Új ViewModel vagy szolgáltatás felvételekor az első dolgod a regisztráció legyen. (Az oldalt a `Shell` regisztráció nélkül is létre tudja hozni, de a szokás az, hogy az is szerepel a listában: így egy helyen látszik, miből áll az app.)

**A teljes kód:** [`samples/Ch09/TripPlanner`](samples/Ch09/TripPlanner), benne: [`DestinationsPage.xaml`](samples/Ch09/TripPlanner/Pages/DestinationsPage.xaml), [`DestinationsViewModel.cs`](samples/Ch09/TripPlanner/ViewModels/DestinationsViewModel.cs), [`MauiProgram.cs`, 21–34. sor](samples/Ch09/TripPlanner/MauiProgram.cs#L21-L34) (a záróprojekt kész állapota).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| elindítod az appot | tizenkét kártya, az első: *Kékes*, *Mátra · 1014 m*; az utolsó: *Kab-hegy* |
| a keresőbe: `bakony` | két találat: *Kőris-hegy*, *Kab-hegy* |
| a keresőbe: `kő` | minden csúcs, amelynek a nevében vagy a tájegységében szerepel: *Istállós-kő*, *Írott-kő*, *Kőris-hegy*, *Dobogó-kő* |
| a keresőbe: `tenger` | *Nincs találat.* |
| kitörlöd a keresőt | újra mind a tizenkettő látszik |

**Továbbfejlesztési lehetőségek:**

- Legyen rendezési lehetőség: név vagy magasság szerint (`Picker`).
- A lista fölött jelenjen meg, hány találat van.

---

## 9.3 Részletek és előrejelzés

**Cél:** egy úti célra koppintva megnyílik az adatlapja, és az app lekéri hozzá a hétnapos előrejelzést. Ha nincs net, az adatlap attól még használható.

> **Új elem: `BindableLayout`**
>
> A részletek oldal hosszú, ezért `ScrollView` elemben van. Abba `CollectionView` nem tehető (4.1 feladat). Ha csak **néhány** elemet kell sablon szerint kirajzolni, görgetés és kijelölés nélkül, bármelyik elrendező meg tudja tenni: a `BindableLayout.ItemTemplate` adja a sablont, a `BindableLayout.ItemsSource` az elemeket.
>
> ```xml
> <VerticalStackLayout BindableLayout.ItemsSource="{Binding Days}">
> ```
>
> Hét sorhoz ez a jó eszköz; több száz elemhez `CollectionView` kell, mert az csak a látható sorokat hozza létre.

> **Új elem: kijelölés, navigáció és paraméter MVVM-ben**
>
> A 6.3 feladatban a lista `SelectionChanged` eseménykezelője navigált, és a részletek **oldal** vette át a paramétert. Itt mindkét feladat a ViewModelé:
>
> - A lista `SelectedItem` tulajdonságát a ViewModel egy tulajdonságához kötöd, a `SelectionChangedCommand` pedig parancsot indít, amikor a kijelölés változik. Mire a parancs lefut, a kijelölt elem már ott van a ViewModelben.
> - A ViewModel nem ismeri az oldalt, ezért a navigációhoz és a felugró üzenethez a `Shell.Current` objektumot használja: `Shell.Current.GoToAsync()`, `Shell.Current.DisplayAlertAsync()`.
> - A navigációs paramétert a `Shell` nemcsak az oldalnak adja át, hanem az oldal `BindingContext` objektumának is, ha az megvalósítja az `IQueryAttributable` interfészt. Az `ApplyQueryAttributes()` metódus ezért a ViewModelbe kerül.
>
> **Miért így?** Mert a kijelölt úti cél és az, hogy mi történjen vele, az app **működéséhez** tartozik, nem a megjelenéséhez. Ha a listát egyszer kártyás nézetre vagy térképre cseréled, a ViewModelhez nem kell nyúlnod.

**Felület:** a `DestinationDetailsPage.xaml` három részből áll, ebből most kettő készül el. A gyökérelembe kell az `xmlns:models` és az `xmlns:viewmodels` sor, és az `x:DataType="viewmodels:DestinationDetailsViewModel"` attribútum. Felül az adatok; a kötés útvonala több lépésből is állhat (`Destination.Name`: a ViewModel `Destination` tulajdonságának `Name` tulajdonsága):

```xml
<Label Text="{Binding Destination.Name}"
       FontSize="28"
       FontAttributes="Bold" />
<Label Text="{Binding Destination.Info}"
       TextColor="Gray" />
<Label Text="{Binding Destination.Description}" />
```

Középen az előrejelzés: forgó jelzés, egy `VerticalStackLayout` a napok sablonjával, alatta az állapotfelirat. A forgó jelzés álló helyzetben is helyet foglal, ezért az `IsVisible` tulajdonsága is az `IsBusy` értékét követi: csak a letöltés idejére látszik.

```xml
<Label Text="Előrejelzés"
       FontAttributes="Bold"
       Margin="0,12,0,0" />
<ActivityIndicator IsRunning="{Binding IsBusy}"
                   IsVisible="{Binding IsBusy}"
                   HorizontalOptions="Start" />

<VerticalStackLayout BindableLayout.ItemsSource="{Binding Days}"
                     Spacing="4">
    <BindableLayout.ItemTemplate>
        <DataTemplate x:DataType="models:ForecastDay">
            <Grid ColumnDefinitions="140,*,Auto">
                <Label Grid.Column="0" Text="{Binding Day}" />
                <Label Grid.Column="1" Text="{Binding Description}"
                       TextColor="Gray" />
                <Label Grid.Column="2" Text="{Binding Range}" />
            </Grid>
        </DataTemplate>
    </BindableLayout.ItemTemplate>
</VerticalStackLayout>

<Label Text="{Binding WeatherStatus}"
       TextColor="Gray" />
```

A harmadik rész, a tervezés vezérlői, a következő feladatban kerül alájuk. Minden egy `ScrollView` elembe tett `VerticalStackLayout` belsejében áll (`Padding="24"`, `Spacing="10"`).

**Működés:**

1. A `DestinationsPage.xaml` fájlban a lista kapjon két új attribútumot: `SelectedItem="{Binding SelectedDestination}"` és `SelectionChangedCommand="{Binding OpenCommand}"`. A `DestinationsViewModel` osztályba kerül a kijelölt elem tulajdonsága és a parancs metódusa. A parancs elkéri a kijelölt úti célt, megszünteti a kijelölést, és `"Destination"` kulccsal átadva a részletek oldalra navigál. A fájl elejére kell: `using CommunityToolkit.Mvvm.Input;` és `using TripPlanner.Pages;`

```csharp
[ObservableProperty]
public partial Destination? SelectedDestination { get; set; }

[RelayCommand]
private async Task OpenAsync()
{
    Destination? destination = SelectedDestination;

    if (destination == null)
    {
        return;
    }

    SelectedDestination = null;

    Dictionary<string, object> parameters = new()
    {
        { "Destination", destination },
    };

    await Shell.Current.GoToAsync(nameof(DestinationDetailsPage), parameters);
}
```

2. A `Models\Forecast.cs` három osztálya a 7.3 feladatból ismerős: a válasz, a négy párhuzamos tömb, és egy nap a listához.

```csharp
using System.Globalization;
using System.Text.Json.Serialization;

namespace TripPlanner.Models;

public class ForecastResponse
{
    public DailyForecast? Daily { get; set; }
}

public class DailyForecast
{
    public List<DateTime> Time { get; set; } = new();

    [JsonPropertyName("weather_code")]
    public List<int> WeatherCode { get; set; } = new();

    [JsonPropertyName("temperature_2m_max")]
    public List<double> TemperatureMax { get; set; } = new();

    [JsonPropertyName("temperature_2m_min")]
    public List<double> TemperatureMin { get; set; } = new();
}

public class ForecastDay
{
    static CultureInfo hungarian = new("hu-HU");

    public DateTime Date { get; set; }
    public string Description { get; set; } = "";
    public double Min { get; set; }
    public double Max { get; set; }

    public string Day => Date.ToString("MMM d., dddd", hungarian);
    public string Range => $"{(int)Math.Round(Min)} / {(int)Math.Round(Max)} °C";
}
```

3. A `Services\WeatherService.cs` lekéri az előrejelzést, és rögtön napok listájává alakítja. Az időjárás-kód leírását adó `Describe()` metódus a 7.2 feladat `switch` kifejezése. Ez is közönséges osztály, a `HttpClient` az adattagja, tíz másodperces időkorláttal (7.4 feladat). A fájl elejére kell: `using System.Globalization;`, `using System.Net.Http.Json;` és `using TripPlanner.Models;`

```csharp
HttpClient client = new()
{
    Timeout = TimeSpan.FromSeconds(10),
};
```

   A lekérdezés:

```csharp
public async Task<List<ForecastDay>> GetForecastAsync(Destination destination)
{
    string latitude = destination.Latitude.ToString(CultureInfo.InvariantCulture);
    string longitude = destination.Longitude.ToString(CultureInfo.InvariantCulture);

    string url = "https://api.open-meteo.com/v1/forecast"
        + $"?latitude={latitude}&longitude={longitude}"
        + "&daily=weather_code,temperature_2m_max,temperature_2m_min"
        + "&timezone=auto";

    ForecastResponse? response = await client.GetFromJsonAsync<ForecastResponse>(url);
    List<ForecastDay> days = new();

    if (response == null || response.Daily == null)
    {
        return days;
    }

    DailyForecast daily = response.Daily;

    for (int i = 0; i < daily.Time.Count; i++)
    {
        days.Add(new ForecastDay
        {
            Date = daily.Time[i],
            Description = Describe(daily.WeatherCode[i]),
            Min = daily.TemperatureMin[i],
            Max = daily.TemperatureMax[i],
        });
    }

    return days;
}
```

4. A `ViewModels\DestinationDetailsViewModel.cs` két szolgáltatást kér a konstruktorában: az időjárást most, a tervek tárát a következő feladatban használja. A `TripStore` osztályt ezért egyelőre üresen hozd létre a `Services` mappában (`public class TripStore { }`). A ViewModelnek négy értesítő tulajdonsága van: az úti cél, a napok, a „dolgozom” jelző és az állapotszöveg. A fájl elejére kell: `using System.Net;`, `using System.Text.Json;`, `using CommunityToolkit.Mvvm.ComponentModel;`, továbbá a `TripPlanner.Models` és a `TripPlanner.Services` névtér.

   ```csharp
   public partial class DestinationDetailsViewModel : ObservableObject, IQueryAttributable
   ```

```csharp
WeatherService weatherService;
TripStore tripStore;

public DestinationDetailsViewModel(WeatherService weatherService, TripStore tripStore)
{
    this.weatherService = weatherService;
    this.tripStore = tripStore;
}

[ObservableProperty]
public partial Destination Destination { get; set; } = new();

[ObservableProperty]
public partial List<ForecastDay> Days { get; set; } = new();

[ObservableProperty]
public partial bool IsBusy { get; set; }

[ObservableProperty]
public partial string WeatherStatus { get; set; } = "";
```

5. A ViewModel átveszi az úti célt, és elindítja a lekérdezést. Kiírni semmit nem kell: a `Destination` tulajdonság értesít, a feliratok frissülnek.

```csharp
public async void ApplyQueryAttributes(IDictionary<string, object> query)
{
    Destination = (Destination)query["Destination"];

    await LoadForecastAsync();
}
```

6. A lekérdezés hibakezelése a 7.4 feladat szerint készül, csak a vezérlők helyett a tulajdonságokat írja. Hiba esetén az oldal többi része működik tovább:

```csharp
private async Task LoadForecastAsync()
{
    if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
    {
        WeatherStatus = "Nincs internetkapcsolat, az előrejelzés nem érhető el.";
        return;
    }

    IsBusy = true;
    WeatherStatus = "";

    try
    {
        Days = await weatherService.GetForecastAsync(Destination);
    }
    catch (HttpRequestException)
    {
        WeatherStatus = "Az időjárás-szolgáltatás most nem érhető el.";
    }
    catch (WebException)
    {
        WeatherStatus = "Az időjárás-szolgáltatás most nem érhető el.";
    }
    catch (TaskCanceledException)
    {
        WeatherStatus = "Az időjárás-szolgáltatás nem válaszolt időben.";
    }
    catch (JsonException)
    {
        WeatherStatus = "Az időjárás-szolgáltatás válasza nem értelmezhető.";
    }
    finally
    {
        IsBusy = false;
    }
}
```

7. A `DestinationDetailsPage.xaml.cs` konstruktora megkapja a ViewModelt, és beállítja kötési forrásnak. Más nincs a fájlban:

```csharp
using TripPlanner.ViewModels;

namespace TripPlanner.Pages;

public partial class DestinationDetailsPage : ContentPage
{
    public DestinationDetailsPage(DestinationDetailsViewModel viewModel)
    {
        InitializeComponent();

        BindingContext = viewModel;
    }
}
```

8. Regisztráld a `MauiProgram.cs` fájlban a `WeatherService`, a `TripStore` és a `DestinationDetailsViewModel` osztályt és a `DestinationDetailsPage` oldalt.

**A teljes kód:** [`samples/Ch09/TripPlanner`](samples/Ch09/TripPlanner), benne: [`DestinationDetailsPage.xaml`](samples/Ch09/TripPlanner/Pages/DestinationDetailsPage.xaml), [`DestinationDetailsViewModel.cs`](samples/Ch09/TripPlanner/ViewModels/DestinationDetailsViewModel.cs), [`WeatherService.cs`, 15–49. sor](samples/Ch09/TripPlanner/Services/WeatherService.cs#L15-L49) (a záróprojekt kész állapota).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| a *Karancs* kártyájára koppintasz | megnyílik az adatlap: név, *Karancs · 729 m*, a leírás; rövid forgás után hét nap előrejelzése |
| megnézed az előrejelzés első sorát | a mai dátum, magyarul |
| visszalépsz, és megnyitod a *Zengő* adatlapját | más adatok, más előrejelzés |
| repülőgép üzemmódban nyitsz meg egy adatlapot | az adatok megjelennek, az előrejelzés helyén: *Nincs internetkapcsolat, az előrejelzés nem érhető el.* |

**Továbbfejlesztési lehetőségek:**

- Az előrejelzésben emeld ki félkövérrel azt a napot, amelyet a dátumválasztóban kijelöltek.
- Az adatlapon legyen egy *Térkép* gomb, amely megnyitja a telefon térképprogramját a csúcs koordinátáival. Nézz utána: `Map.Default.OpenAsync()`.

---

## 9.4 Terveim

**Cél:** az adatlapon a felhasználó dátumot választ, megjegyzést ír, és tervbe veszi a túrát. A második fül időrendben mutatja a terveket; a kijelölt terv törölhető. A tervek az app újraindítása után is megvannak.

**Működés:**

1. A `Models\Trip.cs` egy terv. A `DateText` csak megjelenítésre való, ezért a `[JsonIgnore]` attribútum kihagyja a mentésből:

```csharp
using System.Globalization;
using System.Text.Json.Serialization;

namespace TripPlanner.Models;

public class Trip
{
    static CultureInfo hungarian = new("hu-HU");

    public string DestinationName { get; set; } = "";
    public string Region { get; set; } = "";
    public DateTime Date { get; set; }
    public string Note { get; set; } = "";

    [JsonIgnore]
    public string DateText => Date.ToString("yyyy. MMMM d., dddd", hungarian);
}
```

2. A `Services\TripStore.cs` a tervek közös tára. Az eleje a 6.2 feladat mintáját követi, de nem `static`. Mivel `AddSingleton` sorral regisztrálod, az egész appban egyetlen példánya lesz, tehát a két oldal ugyanazt a gyűjteményt látja. A fájl elejére kell: `using System.Collections.ObjectModel;`, `using System.Text.Json;` és `using TripPlanner.Models;`

```csharp
public ObservableCollection<Trip> Trips { get; } = new();

string filePath = Path.Combine(FileSystem.AppDataDirectory, "trips.json");
bool loaded = false;
```

   A betöltés a teljes listát egyetlen JSON-fájlból olvassa. A `loaded` jegyzi meg, hogy ez már megtörtént: az üres lista ezt nem árulná el, hiszen lehet, hogy nincs is terv.

```csharp
public void Load()
{
    if (loaded)
    {
        return;
    }

    loaded = true;

    if (!File.Exists(filePath))
    {
        return;
    }

    string json = File.ReadAllText(filePath);
    List<Trip> trips = JsonSerializer.Deserialize<List<Trip>>(json) ?? new List<Trip>();

    foreach (Trip trip in trips.OrderBy(t => t.Date))
    {
        Trips.Add(trip);
    }
}
```

3. Az új terv a dátuma szerinti helyére kerül, hogy a lista mindig időrendben legyen. Minden változás után mentünk. Mindkét metódus a `Load()` hívásával kezd: ha a *Terveim* fület még senki nem nyitotta meg, a lista üres, és a mentés **felülírná** a fájlban lévő korábbi terveket.

```csharp
public void Add(Trip trip)
{
    Load();

    int index = 0;

    while (index < Trips.Count && Trips[index].Date <= trip.Date)
    {
        index++;
    }

    Trips.Insert(index, trip);
    Save();
}

public void Remove(Trip trip)
{
    Load();

    Trips.Remove(trip);
    Save();
}

private void Save()
{
    string json = JsonSerializer.Serialize(Trips);
    File.WriteAllText(filePath, json);
}
```

4. A részletek oldal aljára kerülnek a tervezés vezérlői:

```xml
<Label Text="Mikor mennél?"
       FontAttributes="Bold"
       Margin="0,12,0,0" />
<DatePicker MinimumDate="{Binding MinimumDate}"
            Date="{Binding Date}" />
<Entry Text="{Binding Note}"
       Placeholder="megjegyzés (például kivel mész)" />
<Button Text="Tervbe veszem"
        Command="{Binding PlanCommand}" />
```

   A `DestinationDetailsViewModel` kapja a hozzájuk tartozó tulajdonságokat és a parancsot. A legkorábbi választható nap a mai, az alapérték a holnapi. A `Date` típusa `DateTime?`, mert a `DatePicker` értéke üres is lehet. A parancs elkészíti a tervet, üzen, és visszalép; a `[RelayCommand]` miatt a fájl elejére kell: `using CommunityToolkit.Mvvm.Input;`

```csharp
public DateTime MinimumDate { get; } = DateTime.Today;
public DateTime? Date { get; set; } = DateTime.Today.AddDays(1);
public string Note { get; set; } = "";

[RelayCommand]
private async Task PlanAsync()
{
    Trip trip = new()
    {
        DestinationName = Destination.Name,
        Region = Destination.Region,
        Date = Date ?? DateTime.Today,
        Note = (Note ?? "").Trim(),
    };

    tripStore.Add(trip);

    await Shell.Current.DisplayAlertAsync(
        "Tervbe véve", $"{trip.DestinationName}: {trip.DateText}", "Rendben");
    await Shell.Current.GoToAsync("..");
}
```

> **Melyik tulajdonság kap `[ObservableProperty]` attribútumot?** Az, amelyet a **ViewModel maga** változtat meg, miután a felület már megjelent: ilyenkor értesítés nélkül a felület nem tudná meg a változást. A `Date` és a `Note` értékét csak a felhasználó írja a felületen keresztül, a ViewModel csak kiolvassa: ezekhez elég a közönséges tulajdonság.

5. A `TripsPage.xaml` lista saját sablonnal, alul összegzéssel, a címsorban *Törlés* gombbal. A `ToolbarItem` elemnek is van `Command` tulajdonsága.

   Az oldal eleje a gyökérelem, a *Törlés* gomb és a kétsoros rács:

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             xmlns:models="clr-namespace:TripPlanner.Models"
             xmlns:viewmodels="clr-namespace:TripPlanner.ViewModels"
             x:Class="TripPlanner.Pages.TripsPage"
             x:DataType="viewmodels:TripsViewModel"
             Title="Terveim">

    <ContentPage.ToolbarItems>
        <ToolbarItem Text="Törlés"
                     Command="{Binding DeleteCommand}" />
    </ContentPage.ToolbarItems>

    <Grid Padding="12"
          RowDefinitions="*,Auto"
          RowSpacing="8">
```

   A rács első sorában a lista. Egy terv három egymás alatti felirat:

```xml
        <CollectionView Grid.Row="0"
                        ItemsSource="{Binding Trips}"
                        SelectionMode="Single"
                        SelectedItem="{Binding SelectedTrip}">

            <CollectionView.ItemTemplate>
                <DataTemplate x:DataType="models:Trip">
                    <VerticalStackLayout Padding="8,10" Spacing="2">
                        <Label Text="{Binding DestinationName}"
                               FontSize="17"
                               FontAttributes="Bold" />
                        <Label Text="{Binding DateText}" />
                        <Label Text="{Binding Note}"
                               TextColor="Gray" />
                    </VerticalStackLayout>
                </DataTemplate>
            </CollectionView.ItemTemplate>
```

   Végül az üres lista szövege, és a rács második sorában az összegzés:

```xml
            <CollectionView.EmptyView>
                <Label Text="Még nincs terved. Válassz úti célt az első fülön!"
                       Padding="16"
                       HorizontalOptions="Center" />
            </CollectionView.EmptyView>

        </CollectionView>

        <Label Grid.Row="1"
               Text="{Binding Summary}"
               TextColor="Gray" />

    </Grid>

</ContentPage>
```

6. A `ViewModels\TripsViewModel.cs` a konstruktorában betölti a terveket, a `Trips` tulajdonsága pedig a tár gyűjteményét adja tovább. A `Summary` számított tulajdonság; a `Refresh()` metódus szól a felületnek, hogy olvassa ki újra. A fájl elejére kell: `using System.Collections.ObjectModel;`, a `CommunityToolkit.Mvvm` két névtere (`ComponentModel` és `Input`), továbbá a `TripPlanner.Models` és a `TripPlanner.Services`.

   ```csharp
   public partial class TripsViewModel : ObservableObject
   ```

```csharp
TripStore store;

public TripsViewModel(TripStore store)
{
    this.store = store;
    store.Load();
}

public ObservableCollection<Trip> Trips
{
    get { return store.Trips; }
}

[ObservableProperty]
public partial Trip? SelectedTrip { get; set; }

public string Summary
{
    get
    {
        int upcoming = Trips.Count(t => t.Date >= DateTime.Today);

        return $"{Trips.Count} terv, ebből {upcoming} még előttünk van.";
    }
}

public void Refresh()
{
    OnPropertyChanged(nameof(Summary));
}
```

7. A törlés a kijelölt tervre vonatkozik, megerősítés után:

```csharp
[RelayCommand]
private async Task DeleteAsync()
{
    Trip? trip = SelectedTrip;

    if (trip == null)
    {
        await Shell.Current.DisplayAlertAsync(
            "Törlés", "Előbb jelölj ki egy tervet a listában.", "Rendben");
        return;
    }

    bool confirmed = await Shell.Current.DisplayAlertAsync(
        "Törlés", $"Biztosan törlöd: {trip.DestinationName}?", "Igen", "Nem");

    if (confirmed)
    {
        store.Remove(trip);
        SelectedTrip = null;
        Refresh();
    }
}
```

8. A `TripsPage.xaml.cs` megkapja a ViewModelt, és minden megjelenéskor frissíti az összegzést:

```csharp
using TripPlanner.ViewModels;

namespace TripPlanner.Pages;

public partial class TripsPage : ContentPage
{
    TripsViewModel viewModel;

    public TripsPage(TripsViewModel viewModel)
    {
        InitializeComponent();

        this.viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        viewModel.Refresh();
    }
}
```

9. Regisztráld a `MauiProgram.cs` fájlban a hiányzó sorokat: `TripsViewModel`, `TripsPage`. Most már a 9.2 feladat teljes listája áll a fájlban.

**A teljes kód:** [`samples/Ch09/TripPlanner`](samples/Ch09/TripPlanner), benne: [`TripStore.cs`](samples/Ch09/TripPlanner/Services/TripStore.cs), [`TripsViewModel.cs`](samples/Ch09/TripPlanner/ViewModels/TripsViewModel.cs), [`TripsPage.xaml`](samples/Ch09/TripPlanner/Pages/TripsPage.xaml).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| *Terveim* fül, még nincs terv | *Még nincs terved. Válassz úti célt az első fülön!* |
| a *Kékes* adatlapján két héttel későbbi dátumot választasz, megjegyzés: `osztálykirándulás`, *Tervbe veszem* | üzenet a csúcs nevével és a dátummal magyarul; utána a lista látszik |
| a *Karancs* adatlapján egy korábbi (de jövőbeli) napot választasz, *Tervbe veszem* | a *Terveim* fülön a *Karancs* áll **elöl**, alatta a *Kékes* |
| megnézed az összegzést | *2 terv, ebből 2 még előttünk van.* |
| a dátumválasztóban megpróbálsz tegnapi napot választani | nem engedi |
| bezárod és újraindítod az appot | mindkét terv megvan |
| *Törlés* kijelölés nélkül | *Előbb jelölj ki egy tervet a listában.* |
| kijelölöd a *Karancs* tervét, *Törlés*, *Igen* | a terv eltűnik, az összegzés: *1 terv, ebből 1 még előttünk van.* |

**Képernyőkép:** a kész app az emulátoron: az úti célok listája és egy adatlap az előrejelzéssel.

<p class="figure"><img class="shot" src="img/shot_trip_android.png" alt="Kirándulástervező az emulátoron" width="360"></p>

**Továbbfejlesztési lehetőségek:**

- Ugyanarra a napra ne lehessen két tervet felvenni: az app kérdezzen rá.
- A *Terveim* listában a múltbeli tervek halványabban jelenjenek meg.
- A tervhez mentsd el a tervezés pillanatában érvényes előrejelzést is, és mutasd meg a listában.

---

## 9.5 Egy kódbázis, két platform

**Cél:** az app Windowson is kényelmesen használható: az ablaknak címe és értelmes mérete van, a széles ablakban a kártyák több oszlopba rendeződnek, és a szövegek a platformhoz igazodnak. **Mindez ugyanabban a projektben**, az androidos változat elrontása nélkül.

**UI-vázlat:** ugyanaz az *Úti célok* oldal széles ablakban.

<p class="figure"><img src="img/ui_trip_windows.svg" alt="Kirándulástervező Windowson: három oszlop" width="595"></p>

> **Új elem: mi közös, és mi nem?**
>
> A projektedben eddig **egyetlen sort sem** írtál külön Androidra vagy Windowsra. A C# kód, a XAML, az adatfájl, az ikon mind közös: a fordító ugyanabból a forrásból készít appot minden célplatformra. A `Platforms` mappában van az a kevés, ami platformonként más (1.3 feladat), és a 7.5 feladatban ott kellett egyszer módosítanod.
>
> A közös kód mégsem jelenti azt, hogy az appnak mindenhol **ugyanúgy** kell kinéznie. Egy telefon képernyője keskeny és álló, ujjal kezelik; egy asztali ablak széles, átméretezhető, egérrel és billentyűzettel használják. Háromféleképpen alkalmazkodhatsz:
>
> | Mihez igazodsz? | Eszköz | Mikor jó? |
> |---|---|---|
> | a rendelkezésre álló **helyhez** | a `SizeChanged` esemény és a `Width` tulajdonság | elrendezésnél ez a legjobb: tableten és elforgatott telefonon is működik |
> | az **eszköz fajtájához** (telefon, tablet, asztali gép) | `OnIdiom`, `DeviceInfo.Idiom` | térközök, betűméretek |
> | a **platformhoz** (Android, Windows) | `OnPlatform`, `DeviceInfo.Platform` | ami tényleg a rendszertől függ: szövegek, címek, engedélyek |
>
> **WinFormsban:** az átméretezhető ablak eszközei az `Anchor`, a `Dock` és a `TableLayoutPanel` voltak. A `Grid` csillagos sorai ugyanezt tudják; ami itt új, hogy a tartalom **szerkezete** is változhat a mérettel.

> **Új elem: `OnIdiom` és `OnPlatform`**
>
> Mindkettő jelölőkiterjesztés (markup extension, 3.5 feladat): egy tulajdonságnak más-más értéket ad attól függően, hol fut az app.
>
> ```xml
> <Grid Padding="{OnIdiom Phone=12, Desktop=24}">
>
> <Label Text="{OnPlatform Android='Koppints!', WinUI='Kattints!'}" />
> ```
>
> A Windows neve itt `WinUI`. Megadható `Default` érték is, amely minden fel nem sorolt esetre érvényes.

> **Új elem: az ablak beállítása (`CreateWindow`)**
>
> Az `App.xaml.cs` fájl `CreateWindow()` metódusa hozza létre az app ablakát. Windowson ez valódi ablak címmel és mérettel; Androidon az egész képernyő, ezért ott a méretnek nincs értelme. A `DeviceInfo.Idiom` megmondja, asztali gépen fut-e az app.

**Működés:**

1. Futtasd az appot Windowson (*Windows Machine*), és húzd szélesre az ablakot. Működik, de a kártyák a teljes szélességet kitöltik, és az ablak címe a projekt neve. Ezen javítunk.
2. Az `App.xaml.cs` fájlban a `CreateWindow()` metódust írd át:

```csharp
protected override Window CreateWindow(IActivationState? activationState)
{
    Window window = new(new AppShell());

    window.Title = "Kirándulástervező";

    if (DeviceInfo.Idiom == DeviceIdiom.Desktop)
    {
        window.Width = 1100;
        window.Height = 720;
        window.MinimumWidth = 380;
        window.MinimumHeight = 500;
    }

    return window;
}
```

3. A `DestinationsPage.xaml` fájlban a lista kapjon rácsos elrendezést, egyelőre egy oszloppal. A `CollectionView` elemei alapból egymás alatt állnak; a `GridItemsLayout` rácsba rendezi őket, a `Span` tulajdonsága az oszlopok száma. Nevet is adunk neki (`cardsLayout`), mert ezt kódból fogjuk átírni:

```xml
<CollectionView.ItemsLayout>
    <GridItemsLayout x:Name="cardsLayout"
                     Orientation="Vertical"
                     Span="1" />
</CollectionView.ItemsLayout>
```

   Az oldalnak saját eseménye is van: a `SizeChanged` akkor fut le, amikor az oldal mérete megváltozik (elforgatod a telefont, átméretezed az ablakot), és az első megjelenéskor is. A XAML gyökérelemében iratkozz fel rá: a `ContentPage` nyitócímkéjének utolsó attribútuma legyen `SizeChanged="OnPageSizeChanged"`. Az eseménykezelő a `DestinationsPage.xaml.cs` fájlba kerül, egy `columns` nevű, `1` kezdőértékű `int` adattaggal együtt. Kiszámolja, hány legalább 340 egység széles oszlop fér el, és ha ez megváltozott, átírja az elrendezés `Span` tulajdonságát:

```csharp
int columns = 1;

private void OnPageSizeChanged(object? sender, EventArgs e)
{
    int fitting = Math.Max(1, (int)(Width / 340));

    if (fitting == columns)
    {
        return;
    }

    columns = fitting;
    cardsLayout.Span = columns;
}
```

> **Mi marad a code-behind fájlban?** Az oszlopok száma csak a **megjelenésről** szól: attól függ, milyen széles éppen az oldal, és az app adatain semmit nem változtat. Az ilyen kód helye MVVM-ben is a code-behind fájl, és az eseményre ugyanúgy a XAML-ben iratkozol fel, ahogy a 02. fejezetben tanultad. A szabály: ami az app **működése** (adat, szűrés, mentés, navigáció), az a ViewModelbe való; ami csak a **képernyőre** tartozik (méret, animáció, fókusz), az maradhat az oldalnál.

4. A `DestinationsPage.xaml` elején a térköz és a segítő felirat igazodjon az eszközhöz:

```xml
<Grid Padding="{OnIdiom Phone=12, Desktop=24}"
      RowDefinitions="Auto,Auto,*"
      RowSpacing="8">

    <SearchBar Grid.Row="0"
               Text="{Binding FilterText}"
               Placeholder="név vagy tájegység" />

    <Label Grid.Row="1"
           Text="{OnPlatform Android='Koppints egy úti célra!',
                             WinUI='Kattints egy úti célra!'}"
           FontSize="12"
           TextColor="Gray" />
```

5. A részletek oldal széles ablakban szétfolyna. A tartalmat tartó `VerticalStackLayout` kapjon legnagyobb szélességet: `MaximumWidthRequest="640"`.

**A teljes kód:** [`samples/Ch09/TripPlanner`](samples/Ch09/TripPlanner), benne: [`App.xaml.cs`](samples/Ch09/TripPlanner/App.xaml.cs), [`DestinationsPage.xaml`](samples/Ch09/TripPlanner/Pages/DestinationsPage.xaml), [`DestinationsPage.xaml.cs`, 25–39. sor](samples/Ch09/TripPlanner/Pages/DestinationsPage.xaml.cs#L25-L39).

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| elindítod Windowson | az ablak címe *Kirándulástervező*, a mérete 1100 × 720; a kártyák három oszlopban állnak; a felirat: *Kattints egy úti célra!* |
| keskenyebbre húzod az ablakot | a kártyák előbb két, majd egy oszlopba rendeződnek |
| megpróbálod nagyon keskenyre húzni | 380 egységnél megáll |
| megnyitsz egy adatlapot széles ablakban | a tartalom nem nyúlik 640 egységnél szélesebbre |
| felveszel egy tervet Windowson | a *Terveim* fülön megjelenik, és az app újraindítása után is megvan |
| elindítod az emulátoron | egy oszlop, a felirat: *Koppints egy úti célra!*; minden úgy működik, mint eddig |
| az emulátort fekvő helyzetbe forgatod (az emulátor oldalsávján a forgatás gomb) | a kártyák két oszlopba rendeződnek |
| megnézed a terveket az emulátoron | a Windowson felvett terv **nincs** ott: mindkét eszköznek saját mappája és saját fájlja van |

**Képernyőkép:** ugyanaz a projekt Windowson futtatva. A háttér azért sötét, mert az app a Windows sötét módját követi.

<p class="figure"><img class="shot" src="img/shot_trip_windows.png" alt="Kirándulástervező Windowson" width="640"></p>

**Továbbfejlesztési lehetőségek:**

- Windowson a keresőmező kapjon fókuszt az oldal megjelenésekor, hogy azonnal gépelni lehessen. Ehhez nevet kell adnod neki (`filterSearchBar`), és a code-behind fájlból hívni a `Focus()` metódusát: ez is tisztán megjelenés. Telefonon ez zavaró lenne, mert feljönne a billentyűzet: csak asztali gépen tedd meg.
- Nagyon széles ablakban (1000 egység fölött) az *Úti célok* oldal legyen kétpaneles: balra a lista, jobbra a kiválasztott csúcs adatai, navigáció nélkül. Gondold végig, mit kell ehhez átszervezni.
- A tervek legyenek közösek a két eszközön. Ehhez szerver kell: tárold őket egy saját Web API-ban (7.5 feladat).

---

## 9.6 Kiadás két platformra

**Cél:** ugyanabból a projektből elkészül az aláírt Android APK és a Windowson futtatható változat.

> **Új elem: Windows-kiadás mappába**
>
> A Windows-változatot is a `dotnet publish` készíti, más célplatformmal. Az eredmény nem egyetlen fájl, hanem egy **mappa**: benne az `.exe` és minden, ami a futáshoz kell. A mappát tömörítve (ZIP) lehet átadni; telepíteni nem kell, kicsomagolás után az `.exe` elindítható.
>
> | Kapcsoló | Jelentés |
> |---|---|
> | `-f net10.0-windows10.0.19041.0` | a Windows célplatform |
> | `-p:RuntimeIdentifierOverride=win-x64` | 64 bites Windowsra |
> | `-p:WindowsPackageType=None` | csomagolás nélküli, mappából futó app |
> | `--self-contained` | a .NET futtatókörnyezetet is tegye a mappába |
>
> A `--self-contained` nélkül a mappa kisebb, de a célgépen telepítve kell lennie a **.NET 10 futtatókörnyezetnek** (runtime). Ha nem tudod, mi van a másik gépen, használd a kapcsolót.

**Működés:**

1. **Android:** a 8.3–8.4 feladat szerint. A kulcstárad már megvan, ugyanaz jó ehhez az apphoz is.
2. **Windows:** a terminálban, a projekt mappájában:

   ```powershell
   dotnet publish -f net10.0-windows10.0.19041.0 -c Release `
       -p:RuntimeIdentifierOverride=win-x64 `
       -p:WindowsPackageType=None
   ```

3. Az eredmény a `bin\Release\net10.0-windows10.0.19041.0\win-x64\publish` mappa. Több száz fájl van benne, összesen 150–200 MB; a `--self-contained` kapcsolóval nagyjából 100 MB-tal több.
4. Tömörítsd a `publish` mappát: jobb gomb, *Tömörítés ZIP-fájlba*. Nevezd át: `kirandulastervezo-windows-1.0.zip`.

**Ellenőrizd:**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| az APK-t telepíted egy tiszta emulátorra (8.5 feladat) | az app *Kirándulástervező* néven megjelenik és működik |
| a kiadott appban megnyitsz egy adatlapot | az előrejelzés megjelenik: a hálózat a Release változatban is működik |
| a `publish` mappában duplán kattintasz a `TripPlanner.exe` fájlra | az app elindul, Visual Studio nélkül |
| a ZIP-fájlt kicsomagolod egy másik mappába, és onnan indítod | ugyanúgy elindul; a korábban felvett terveid megvannak, mert az adatok nem az app mappájában, hanem a felhasználói profilodban vannak |
| a ZIP-fájlt átviszed egy másik gépre | elindul, ha ott megvan a .NET 10 futtatókörnyezet, vagy `--self-contained` kapcsolóval adtad ki |

**Továbbfejlesztési lehetőségek:**

- Írj egy `publish-all.ps1` szkriptet, amely egymás után mindkét kiadást elkészíti, és a kész fájlokat egy `release` mappába másolja, verziószámmal a nevükben.
- Készíts az appról rövid felhasználói leírást képernyőképekkel. Az emulátor oldalsávján a fényképezőgép ikon képernyőképet ment.

---

## Gyakorló feladatok

1. **Saját téma.** Készítsd el a Kirándulástervező mintájára a saját appodat más adatokkal: várak, múzeumok, strandok, éttermek. Az adatfájlt te írod meg, legalább tíz elemmel.
2. **Filmpolc ViewModellel.** Írd át a Filmpolc (06. fejezet) *Statisztika* és *Új film* oldalát ennek a fejezetnek a mintájára: ViewModel a CommunityToolkit.Mvvm csomaggal, a `MovieStore` pedig regisztrált, nem `static` osztály. A másik két oldal is ezt használja: a konstruktorában kapja meg. Mi maradt a két code-behind fájlban?
3. **Harmadik platform.** Nézz utána, mi kellene ahhoz, hogy ugyanez az app iPhone-on is fusson. Mit kellene a kódon változtatni, és milyen eszközök kellenének hozzá?
4. **Kérdések.** (a) Mit jelent az, hogy „egy kódbázis”? Mi az, ami a projektben mégis platformonként külön van? (b) Miért jobb az oszlopok számát az oldal szélességéből számolni, mint a platform nevéből? (c) Hol tárolja az app a terveket Androidon és Windowson, és miért nem látja egyik a másikét? (d) Mi a különbség a Windows-kiadás két változata között, és mikor melyiket választanád? (e) Mit ír meg helyetted az `[ObservableProperty]` és a `[RelayCommand]` attribútum? (f) Mi a különbség az `AddSingleton` és az `AddTransient` között, és miért `AddSingleton` a `TripStore`? (g) Miért maradt a `SizeChanged` eseménykezelő a code-behind fájlban?

> **Vizsgaremekhez**
>
> A Kirándulástervező felépítése egy az egyben átvehető vázlat a mobil klienshez: `Models`, `Services`, `ViewModels`, `Pages` mappák; fülek és részletek oldal; adattár-osztály a helyi adatoknak, szolgáltatás-osztály a hálózati hívásoknak, minden oldalhoz ViewModel; az osztályokat a `MauiProgram.cs` regisztrációja köti össze. A védésen erre a felépítésre rá fognak kérdezni: tudd elmondani, mi hol van, és miért. Ami a vizsgaremekben más lesz: az adatok a csapat backendjéről jönnek (7.5 feladat), és lesz bejelentkezés.
>
> Ha a csapat asztali klienst is tervez, érdemes megfontolni, hogy a mobil és az asztali kliens **ugyanaz a MAUI-projekt** legyen: ez a fejezet megmutatta, mennyi munka. A védésen jól bemutatható, hogy egy kódbázisból két platformra készült alkalmazás.

---

# A függelék – WinFormsból MAUI-ba

Ez a függelék egy helyre gyűjti, minek mi a megfelelője. Nem tananyag, hanem térkép: akkor lapozz ide, ha tudod, mit csinálnál WinFormsban, és azt keresed, hogyan megy itt.

## A.1 Projekt és fájlok

<!-- pdf-breakable -->

| WinForms | .NET MAUI | Megjegyzés |
|---|---|---|
| `Form` | `ContentPage` | egy képernyő |
| `Form1.Designer.cs` (a tervező írja) | `MainPage.xaml` (te írod) | a felület leírása |
| `Form1.cs` | `MainPage.xaml.cs` | code-behind: az eseménykezelők |
| `Program.cs` | `MauiProgram.cs`, `App.xaml.cs`, `AppShell.xaml` | az app indulása és váza |
| tervező (Designer), *Toolbox*, *Properties* ablak | nincs; XAML-t gépelsz, a Hot Reload azonnal mutatja | 1.4 feladat |
| `data` mappa a program mellett | `Resources\Raw` (csak olvasható) és `FileSystem.AppDataDirectory` (írható) | 4.3 és 4.5 feladat |
| `.exe` a `bin` mappában | APK (Android), `publish` mappa (Windows) | 08. és 09. fejezet |

## A.2 Vezérlők

<!-- pdf-breakable -->

| WinForms | .NET MAUI | Példa a névre | Hol szerepel? |
|---|---|---|---|
| `Label` | `Label` | `resultLabel` | 2.2 |
| `Button` | `Button` | `saveButton` | 2.2 |
| `TextBox` | `Entry` | `nameEntry` | 2.3 |
| `TextBox` (`Multiline`) | `Editor` | `noteEditor` | 3.4 |
| `ListBox` | `CollectionView` | `productsCollectionView` | 4.1 |
| `ComboBox` (legördülő lista) | `Picker` | `sizePicker` | 2.5 |
| `CheckBox` | `CheckBox` vagy `Switch` | `cheeseCheckBox`, `deliverySwitch` | 2.5 |
| `RadioButton` | `RadioButton` | `smallRadioButton` | – |
| `NumericUpDown` | `Stepper` | `countStepper` | 2.5 |
| `TrackBar` | `Slider` | `percentSlider` | 2.4 |
| `DateTimePicker` | `DatePicker`, `TimePicker` | `birthdayDatePicker` | 3.4 |
| `PictureBox` | `Image` | `logoImage` | 3.1 |
| `ProgressBar` | `ProgressBar`; határozatlan idejű várakozáshoz `ActivityIndicator` | `loadingIndicator` | 7.1 |
| `Panel`, `GroupBox` | elrendezők (`Grid`, `VerticalStackLayout`), kerethez `Border` | – | 3.1 |
| `TableLayoutPanel` | `Grid` | – | 3.2 |
| `FlowLayoutPanel` | `FlexLayout`, `HorizontalStackLayout` | – | 3.1 |
| `TabControl` | `TabBar` az `AppShell.xaml` fájlban | – | 6.1 |
| `MenuStrip`, `ToolStrip` | `ToolbarItem` | – | 6.4 |
| `DataGridView` | nincs beépített táblázat; `CollectionView` saját sablonnal | `productsCollectionView` | 4.2 |
| `Timer` | `Dispatcher.CreateTimer()` | – | – |
| `MessageBox.Show()` | `await DisplayAlertAsync()` | – | 2.3 |
| `OpenFileDialog` | `FilePicker.Default.PickAsync()` | – | – |

## A.3 Tulajdonságok és események

<!-- pdf-breakable -->

| WinForms | .NET MAUI | Megjegyzés |
|---|---|---|
| `Text` | `Text` | ugyanaz |
| `Enabled` | `IsEnabled` | |
| `Visible` | `IsVisible` | |
| `BackColor` | `BackgroundColor` | |
| `ForeColor` | `TextColor` | |
| `Font` | `FontSize`, `FontAttributes`, `FontFamily` | külön tulajdonságok |
| `Location`, `Size` | nincs: a helyet az elrendező adja | `WidthRequest`, `HeightRequest` csak kérés |
| `Anchor`, `Dock` | a `Grid` csillagos sorai és oszlopai; `HorizontalOptions`, `VerticalOptions` | 3.2 |
| `Checked` | `IsChecked` (`CheckBox`, `RadioButton`), `IsToggled` (`Switch`) | |
| `Items.Add()` | az `ItemsSource` kap egy `ObservableCollection<T>` gyűjteményt, ahhoz adsz elemet | 4.1 |
| `SelectedIndex`, `SelectedItem` | `Picker`: ugyanez; `CollectionView`: csak `SelectedItem` | |
| `Click` | `Clicked` | |
| `TextChanged`, `CheckedChanged`, `ValueChanged` | ugyanez; `Switch` esetén `Toggled` | a XAML-ben az elem utolsó attribútuma legyen (2.4) |
| `SelectedIndexChanged` | `Picker`: ugyanez; `CollectionView`: `SelectionChanged` | |
| `Load` | a konstruktor, vagy az `OnAppearing()` metódus (ez minden megjelenéskor lefut) | 4.3, 6.2 |
| `FormClosing` | az `OnDisappearing()` metódus | |

## A.4 Fogalmak

<!-- pdf-breakable -->

| WinForms | .NET MAUI | Megjegyzés |
|---|---|---|
| második ablak: `new FrmX().Show()` | navigáció: `Shell.Current.GoToAsync()` | 6.3 |
| `ShowDialog()` | modális oldal | 6.4 |
| adat átadása konstruktorban | navigációs paraméter, `IQueryAttributable` | 6.3 |
| a vezérlőt a kód írja át | ugyanígy megy; de a **data binding** a szokásos út | 05. fejezet |
| a kód a `Form` osztályban | **MVVM**: a logika a ViewModel osztályban | 5.4, 09. fejezet |
| eseménykezelő a gombhoz (`Click`) | eseménykezelő (`Clicked`) vagy **parancs** (`Command`) | 2.2, 5.3 |
| közös adat `static` osztályban | `static` osztály, vagy regisztrált osztály **dependency injection** útján | 6.2, 9.2 |
| egy felbontás, egér és billentyűzet | sokféle képernyő, ujj; az elrendezésnek alkalmazkodnia kell | 9.5 |
| a program mindent megvár | ami lassú, az `async`: a felület nem állhat meg | 7.1 |

## A.5 Szokások: elnevezés és eseménykezelés

A váltás okait a 02. fejezet „Eddig így volt, innentől így lesz” része mondja el.

| | Windows Forms | .NET MAUI |
|---|---|---|
| a vezérlő neve | `btnSave`, `lblResult`, `txtName` | `saveButton`, `resultLabel`, `nameEntry` |
| az eseménykezelő neve | `btnSave_Click` | `OnSaveClicked` |
| feliratkozás az eseményre | a konstruktorban `+=`, vagy a tervezőben | a XAML-ben, az elem utolsó attribútumaként |
| az ablak, illetve az oldal neve | `FrmDetails` | `DetailsPage` |
| melyik vezérlő kap nevet? | amelyikre a kód hivatkozik | amelyikre a kód hivatkozik; adatkötésnél egyik sem |

# B függelék – Ha valami nem megy

A leggyakoribb hibák, amelyekkel fejlesztés közben találkozhatsz. Előbb mindig **olvasd el a hibaüzenetet**: az *Error List* ablak megmondja a fájlt és a sort is.

## B.1 Telepítés és emulátor

<!-- pdf-breakable -->

| Tünet | Ok | Megoldás |
|---|---|---|
| nincs **.NET MAUI App** sablon | hiányzik a workload | 1.1 feladat: *Visual Studio Installer → Modify* |
| a futtatás gombja mellett nincs emulátor | még nincs virtuális készülék | *Tools → Android → Android Device Manager → New* |
| az új virtuális készülék hibát jelez (*Invalid system image*, *system image is incomplete*) | a kiválasztott Android-verzió rendszerképe nem települt, mert például a telepített emulátor régi hozzá | hozz létre másik készüléket, az **OS** listában **API 36**-tal; ha azzal is hibázik: *Tools → Android → Android SDK Manager*, és telepítsd az API 36 rendszerképét |
| az SDK vagy az emulátor telepítése jogosultsági hibával megáll | a Visual Studio az Android SDK-t a `Program Files` alá teszi, amely csak rendszergazdaként írható | indítsd a Visual Studiót rendszergazdaként, vagy szólj az oktatódnak |
| az emulátor nagyon lassú, vagy el sem indul | nincs hardveres gyorsítás | 1.1 feladat: *Windows Hypervisor Platform* bekapcsolása, újraindítás |
| az emulátor elindul, de az app nem jelenik meg rajta | az emulátor még nem töltött be teljesen | várd meg a kezdőképernyőt, és futtasd újra |
| *device offline*, a Visual Studio nem látja a futó emulátort | megszakadt a kapcsolat | *Adb Command Prompt*: `adb kill-server`, majd `adb devices` |
| az app adatainak törlése után (*App info → Storage → Clear storage*) a Visual Studióból telepített app nem indul el | a törlés a fejlesztői változat fájljait is elvitte | *Build → Rebuild Solution*, majd futtasd újra |
| a telepítés helyhiány miatt hiúsul meg (`INSTALL_FAILED_INSUFFICIENT_STORAGE`) | megtelt a virtuális készülék | *Android Device Manager*: a készüléknél *Factory Reset*, vagy töröld a régi appokat |
| az első fordítás percekig tart | az első alkalommal sok mindent letölt és előkészít | várd meg; a későbbi fordítások gyorsabbak |

## B.2 XAML és fordítás

<!-- pdf-breakable -->

| Tünet | Ok | Megoldás |
|---|---|---|
| *The name 'resultLabel' does not exist in the current context* | elírtad az `x:Name` értékét, vagy a XAML hibás, ezért a nevek nem jöttek létre | nézd meg a XAML-re vonatkozó többi hibát is; a legelsőt javítsd először |
| *Type … not found in xmlns …* | saját osztályt használsz a XAML-ben, de nincs hozzá `xmlns:` előtag, vagy rossz a névtér | 4.2 feladat: `xmlns:local="clr-namespace:…"` |
| *The property 'Text' is set more than once*, lezáratlan elem, hiányzó idézőjel | XML-hiba | 2.1 feladat: minden elemet le kell zárni, minden érték idézőjelben áll |
| az app indulás után azonnal bezárul | kivétel a konstruktorban vagy a XAML betöltésekor | futtasd hibakeresővel (F5): megáll a hibás sornál |
| egy `ValueChanged` vagy `TextChanged` eseménykezelő már induláskor lefut, pedig a felhasználó semmihez nem nyúlt (régebbi MAUI-változatban `NullReferenceException`) | az esemény attribútuma megelőzi azt az attribútumot, amely az értéket beállítja (`Value`, `Text`, `IsChecked`) | az esemény legyen az elem utolsó attribútuma (2.4 feladat) |
| a `Slider` rossz értékről indul (régebbi MAUI-változatban hibát is dobhat) | a `Minimum` vagy a `Value` előbb áll, mint a `Maximum` | sorrend: `Maximum`, `Minimum`, `Value` (5.1 feladat) |
| a Hot Reload nem veszi át a változást | csak a XAML változásait követi | C# változás után állítsd le és futtasd újra |

## B.3 Listák és adatkötés

<!-- pdf-breakable -->

| Tünet | Ok | Megoldás |
|---|---|---|
| a `CollectionView` üres, vagy nem görget | `VerticalStackLayout` vagy `ScrollView` belsejében van | tedd `Grid` csillagos sorába (4.1 feladat) |
| új elem nem jelenik meg a listában | az `ItemsSource` sima `List<T>` | `ObservableCollection<T>` kell (4.1 feladat) |
| a listában az osztály neve látszik (`MenuCard.Dish`) | nincs sablon | `ItemTemplate` (4.2 feladat), vagy `ToString()` |
| a `{Binding …}` nem ír ki semmit | elírt tulajdonságnév; hiányzó `BindingContext`; adattag (field) tulajdonság helyett | `x:DataType` megadásával a fordító figyelmeztet az elírásra: *MAUIG2045* (4.2 feladat) |
| a felirat nem frissül, amikor a tulajdonság változik | a `set` ág nem hívja az `OnPropertyChanged()` metódust | 5.2 feladat |
| a gomb parancsa nem fut le | a `Command` kötés neve nem egyezik a ViewModel tulajdonságával | ellenőrizd a nevet; a végén `Command` áll |

## B.4 Navigáció

<!-- pdf-breakable -->

| Tünet | Ok | Megoldás |
|---|---|---|
| a `GoToAsync()` kivételt dob: az útvonal nem található | az útvonal nincs regisztrálva | `Routing.RegisterRoute()` az `AppShell` konstruktorában (6.3 feladat) |
| a részletek oldal üres marad | a szótár kulcsa más a küldő és a fogadó oldalon | ugyanaz a szöveg kell mindkét helyen, a kis- és nagybetű is számít |
| ugyanarra a sorra másodszor koppintva nem történik semmi | a kijelölés megmaradt | `SelectedItem = null;` a navigáció előtt (6.3 feladat) |
| a statisztika nem frissül fülváltáskor | a számolás a konstruktorban van | tedd az `OnAppearing()` metódusba (6.2 feladat) |

## B.5 Hálózat

<!-- pdf-breakable -->

| Tünet | Ok | Megoldás |
|---|---|---|
| a saját API-d az emulátorból nem érhető el a `localhost` címen | az emulátor `localhost` címe maga az emulátor | `10.0.2.2` (7.5 feladat) |
| *Cleartext HTTP traffic … not permitted* | az Android alapból csak HTTPS-t enged | 7.5 feladat: `UsesCleartextTraffic` a Debug változatban |
| a kérés a böngészőből megy, az appból nem | más a cím; nem fut a szerver; a szerver más porton figyel | írd ki a teljes címet, és próbáld ki ugyanazt a böngészőben |
| a letöltött objektum mezői üresek vagy nullák | a JSON neve és a tulajdonság neve nem egyezik | `[JsonPropertyName]` (7.2 feladat); nézd meg a nyers JSON-t a böngészőben |
| a szerver hibát jelez egy tizedes törtet tartalmazó címre | a szám tizedesvesszővel került a címbe | `CultureInfo.InvariantCulture` (7.2 feladat) |
| az app összeomlik, ha nincs net | a hívás nincs `try`–`catch` blokkban | 7.4 feladat |
| az app akkor omlik össze, ha a szerver **futás közben** áll le | Androidon ilyenkor `WebException` érkezik, és nincs rá `catch` ág | 7.4 feladat |
| a szám mezőbe nem írható vessző | angol nyelvű készüléken a számbillentyűzet tizedesjele a pont | ponttal írd; a kód mindkettőt fogadja el (7.5 feladat) |
| **valódi telefonról** nem érhető el a géped API-ja | a `10.0.2.2` csak az emulátorban létezik | lásd lent |

**Saját API elérése valódi telefonról.** A telefon és a gép legyen ugyanazon a Wi-Fi hálózaton. A szervert úgy indítsd, hogy minden hálózati címen figyeljen: `dotnet run --urls http://0.0.0.0:5080`. A gép címét az `ipconfig` parancs mutatja meg (*IPv4 Address*, például `192.168.1.23`); az appban ez lesz a szerver címe. A Windows tűzfal első indításkor megkérdezi, engedélyezed-e a kapcsolatot: magánhálózaton engedélyezd. Iskolai hálózaton a készülékek gyakran nem látják egymást; ott az emulátor a biztos megoldás.

## B.6 Kiadás

<!-- pdf-breakable -->

| Tünet | Ok | Megoldás |
|---|---|---|
| `INSTALL_FAILED_UPDATE_INCOMPATIBLE` | a telefonon lévő változatot más kulcs írta alá (például a fejlesztői) | `adb uninstall`, majd telepítsd újra (8.5 feladat) |
| a `keytool` parancs ismeretlen | nincs a keresési útvonalon | a teljes útvonalával indítsd (8.3 feladat) |
| `error XA4310: … could not be found` | a kulcstár fájlneve nem jó | a kulcstár a projekt mappájában legyen, a parancsot is ott add ki |
| `error MSB6006: "java.exe" exited with code 2` | rossz a kulcstár jelszava | írd be pontosan; előtte töröld a `bin` és az `obj` mappát (8.4 feladat) |
| `INSTALL_PARSE_FAILED_NO_CERTIFICATES` | az APK nincs aláírva: sikertelen aláírás utáni maradék, vagy nem a `-Signed` nevű fájlt telepíted | `bin` és `obj` törlése, majd kiadás újra (8.4 feladat) |
| az ikon háttere lila maradt | az `appicon.svg` téglalapja eltakarja a `Color` értékét | írd át a `fill` értékét is (8.1 feladat) |
| a Debug változat működik, a Release nem | a kiadott változatból a fordító kihagyja, amit használatlannak lát | próbáld ki a Release változatot emulátoron, még az átadás előtt; a hibaüzenetet a *Device Log* mutatja |
| a Windows-változat másik gépen nem indul | hiányzik a .NET futtatókörnyezet | add ki `--self-contained` kapcsolóval (9.6 feladat) |

## B.7 ViewModel, CommunityToolkit.Mvvm, dependency injection

<!-- pdf-breakable -->

| Mit látsz? | Mi az oka? | Mit tegyél? |
|---|---|---|
| *The type or namespace name 'CommunityToolkit' could not be found* | a csomag nincs telepítve a projektbe | *Manage NuGet Packages…*, `CommunityToolkit.Mvvm` (9.2 feladat) |
| *Missing partial modifier on declaration of type …* (CS0260) | a ViewModel osztálya elől hiányzik a `partial` szó | `public partial class …ViewModel : ObservableObject` |
| *MVVMTK0043*: a tulajdonságból nem készíthető értesítő tulajdonság | az `[ObservableProperty]` alatti tulajdonság elől hiányzik a `partial` szó, vagy nincs `get` és `set` ága | `public partial string Name { get; set; }` |
| a XAML nem találja a parancsot (`OpenCommand`) | a metódus fölül hiányzik a `[RelayCommand]`, vagy más a neve, mint gondolod | a parancs neve a metódus neve, `Async` nélkül, `Command` végződéssel |
| a felület nem frissül, pedig a tulajdonság értéke megváltozott | a tulajdonság nem értesít | kapjon `[ObservableProperty]` attribútumot (9.4 feladat) |
| a kötés semmit nem ír ki | az oldal `BindingContext` tulajdonsága nincs beállítva | a konstruktorban: `BindingContext = viewModel;` |
| az app egy oldal megnyitásakor leáll; hibakeresővel futtatva: *InvalidOperationException: Unable to resolve service for type '…ViewModel' while attempting to activate '…Page'* | az oldal konstruktora ViewModelt vár, de a ViewModel (vagy az, amit a ViewModel kér) nincs regisztrálva | `MauiProgram.cs`: `AddSingleton` vagy `AddTransient` (9.2 feladat) |
| a két oldal nem ugyanazt az adatot látja | a közös tár `AddTransient` sorral van regisztrálva, ezért mindenki új példányt kap | közös tárhoz `AddSingleton` kell |

# C függelék – Kitekintés: így csinálják az iparban

A jegyzet első nyolc fejezete szándékosan kevés eszközzel dolgozott, hogy lásd, mi történik a háttérben. A 09. fejezetben már az ipari felépítést használtad: MVVM a CommunityToolkit.Mvvm csomaggal és dependency injection. Ez a függelék azt mutatja meg röviden, amivel ezeken túl egy munkahelyi projektben találkozol. Egyik sem kell a vizsgához, de a vizsgaremekben bármelyik használható.

## C.1 CommunityToolkit.Mvvm: ami a 9. fejezetből kimaradt

A csomag a parancs **végrehajthatóságát** és a **paraméteres** parancsot is tudja. Az 5.3 feladat teljes `CounterViewModel` osztálya vele ennyi:

```csharp
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CounterMvvm;

public partial class CounterViewModel : ObservableObject
{
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ResetCommand))]
    public partial int Count { get; set; }

    [RelayCommand]
    private void Add(string step)
    {
        Count += int.Parse(step);
    }

    [RelayCommand(CanExecute = nameof(CanReset))]
    private void Reset()
    {
        Count = 0;
    }

    private bool CanReset()
    {
        return Count != 0;
    }
}
```

- Az `Add()` metódusnak paramétere van: a XAML-ben a `CommandParameter` értéke kerül bele, ahogy az 5.3 feladatban.
- A `CanExecute` megadja, melyik metódus dönti el, hogy a parancs végrehajtható-e. Ha a válasz `false`, a gomb magától letilt.
- A `[NotifyCanExecuteChangedFor]` azt kéri: ha ez a tulajdonság változik, a megnevezett parancs kérdezze meg újra, végrehajtható-e. Kézzel ez volt a `ChangeCanExecute()` hívás.

Amit a csomag generál, megnézheted: a *Solution Explorer* ablakban *Dependencies → Analyzers* alatt.

## C.2 Dependency injection interfésszel

A 9.2 feladatban a ViewModel egy konkrét osztályt kért a konstruktorában (`DestinationStore`). A szakmában többnyire **interfészt** kérnek: egy listát arról, mit kell tudnia annak, amit kapni szeretnének, anélkül, hogy megmondanák, melyik osztály legyen az.

```csharp
public interface IMovieStore
{
    List<string> Titles { get; }
}

public class MovieStore : IMovieStore
{
    public List<string> Titles { get; } = new() { "Kontroll", "Macskafogó", "A tanú" };
}
```

```csharp
public class MoviesViewModel
{
    IMovieStore store;

    public MoviesViewModel(IMovieStore store)
    {
        this.store = store;
    }
}
```

A regisztráció mondja meg, hogy aki `IMovieStore` típust kér, az melyik osztály példányát kapja:

```csharp
builder.Services.AddSingleton<IMovieStore, MovieStore>();
builder.Services.AddTransient<MoviesViewModel>();
```

**Miért jó ez?** Mert a ViewModel így semmit nem tud arról, honnan jön az adat. Egyetlen sor átírásával kaphat fájlból, szerverről vagy tesztadatokból dolgozó tárat, és a ViewModel kódja közben nem változik. Az ASP.NET Core ugyanezt a rendszert használja.

## C.3 Amire még szükséged lehet

**Beállítások tárolása.** Néhány egyszerű értékhez (utolsó város, sötét mód, felhasználónév) nem kell fájl: a `Preferences` kulcs–érték tár, amely az app újraindítása után is megmarad.

```csharp
Preferences.Default.Set("lastCity", "Balassagyarmat");

string city = Preferences.Default.Get("lastCity", "Budapest");
```

Jelszót és bejelentkezési tokent ne ide tegyél: arra a `SecureStorage` való, amely titkosítva tárol (`await SecureStorage.Default.SetAsync(…)`).

**Helyi adatbázis.** Ha a telefonon sok, egymással összefüggő adatot kell tárolni, szövegfájl helyett SQLite-adatbázist használnak (`sqlite-net-pcl` NuGet-csomag). Ugyanazokkal az osztályokkal dolgozol, csak a mentés és a keresés lesz gyorsabb és biztonságosabb.

**Kész vezérlők és segédek.** A `CommunityToolkit.Maui` csomag olyan elemeket ad, amelyek az alap MAUI-ból hiányoznak: felugró értesítés (toast), haladó animációk, validáló viselkedések.

**Tesztelés.** A ViewModel közönséges C# osztály, ezért xUnit-teszt írható hozzá képernyő nélkül: létrehozod, meghívod a parancsát, ellenőrzöd a tulajdonságait. Az 5. fejezet ViewModeljeinél ez azonnal megy. A 9. fejezetben a navigáció (`Shell.Current`) és a fájlkezelés (`FileSystem`) csak futó appban működik: ezeket előbb interfész mögé kell tenni (C.2), és a teszt egy helyettesítő osztályt ad át. A tesztelhetőség az egyik fő oka annak, hogy az iparban az MVVM a megszokott felépítés.

**Áruház.** A Google Play áruházba fejlesztői fiókkal, AAB formátumban lehet feltölteni (8.2 feladat). A feltöltött appot a Google ellenőrzi, és csak utána jelenik meg.
