# .NET MAUI: WinFormsból mobilra

Jegyzet és feladatgyűjtemény mobilalkalmazás-fejlesztéshez, C# nyelven. Azoknak szól, akik a Windows Forms alapjait már ismerik, de mobilalkalmazást és XML-t még nem láttak. Az első fejezet a környezet beállításával és az első appal indul, a kilencedik egy teljes alkalmazással zár, amely ugyanabból a kódból Androidon és Windowson is fut.

**Verzió:** [0.9.1](https://github.com/JuhaszZoltan/DotNetMaui2026/releases/tag/v0.9.1) (lásd [CHANGELOG.md](CHANGELOG.md)) · **Licenc:** [CC BY-NC-SA 4.0](LICENSE)

Legfrissebb verzió: https://github.com/JuhaszZoltan/DotNetMaui2026/releases/latest

A kiadás oldaláról három fájl tölthető le (a név végén a verziószám áll):

- `DotNetMauiNotes2026ByJZv….pdf`: a jegyzet;
- `DotNetMauiFiles2026ByJZv….zip`: a feladatok adatfájljai, vagyis a `data` mappa;
- `DotNetMauiSamples2026ByJZv….zip`: a vezetett feladatok kész, futtatható projektjei, vagyis a [`samples`](samples) mappa.

## Jegyzet

[maui-notes.md](maui-notes.md)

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

A célokat és az alapelveket a jegyzet elején „A jegyzetről: célok és elvek” rész foglalja össze. Ahol a jegyzet szokást vagy eszközt vált (elnevezés, eseménykezelés, adatkötés, a záróprojekt felépítése), ott „Eddig így volt, innentől így lesz” rész mutatja meg a régit és az újat egymás mellett, az okokkal együtt.

## Mappaszerkezet

```text
DotNetMaui2026/
├── maui-notes.md             a jegyzet (ebből készül a PDF)
├── img/
│   ├── school-logo.png       az iskola logója a fedőlaphoz
│   ├── ui_*.svg              a UI-vázlatok (generált képek)
│   └── shot_*.png            képernyőképek a kész appokról
├── data/                     adatfájlok a feladatokhoz (UTF-8, kitalált adatok)
│   └── README.md             melyik fájl melyik feladathoz kell
├── samples/                  a vezetett feladatok kész projektjei, megjegyzésekkel (Android és Windows)
│   ├── Ch01/ … Ch09/         fejezetenként; a 7.5 feladat szervere: Ch07/TrailsApi
│   └── README.md             melyik projekt melyik feladathoz tartozik
├── tools/
│   ├── build.sh              a PDF újraépítése egy lépésben
│   ├── release.sh            a kiadás három letölthető fájlja a release mappába (PDF és két zip)
│   ├── mauisvg.py            a UI-vázlatok rajzolója
│   ├── figures.py            a UI-vázlatok leírása
│   └── pdf/
│       ├── build_collection.sh       Markdown → HTML (pandoc) → PDF (Chromium)
│       ├── collection_preprocess.py  PDF-előkészítés: fedőlap, oldaltörések, összetartozó blokkok
│       ├── build_pdf.js              HTML → PDF Playwrighttal, lábléccel
│       ├── test_sheet.css            alapstílus
│       ├── task_collection.css       fedőlap, dobozok, tördelés
│       └── notes.css                 a jegyzet saját kiegészítései
├── CHANGELOG.md
├── LICENSE                   CC BY-NC-SA 4.0, teljes szöveg
└── README.md
```

A `<!-- pdf-… -->` megjegyzések csak a PDF-építést vezérlik, a Markdown nézetben nem látszanak.

## A feladatok kipróbálása

Kell hozzá: Visual Studio 2026 a *.NET Multi-platform App UI development* workloaddal, .NET 10 és egy Android emulátor. A telepítést és az emulátor létrehozását a 01. fejezet írja le lépésenként. A záróprojekt Windows-változatához Windows 10 vagy újabb kell.

A 01–08. fejezet feladataihoz külön csomagot nem kell telepíteni. A 09. fejezet a [CommunityToolkit.Mvvm](https://www.nuget.org/packages/CommunityToolkit.Mvvm) NuGet-csomagot használja.

A 7.5 feladat egy helyben futó Web API-t hív; a kész szerver a [`samples/Ch07/TrailsApi`](samples/Ch07/TrailsApi) mappában van.

A vezetett feladatok kész appjai a [`samples`](samples) mappában vannak, a leírásuk a [`samples/README.md`](samples/README.md) fájlban. A jegyzet a teljes programokra fájlnévvel és sorszámmal hivatkozik.

## A PDF elkészítése

Kell hozzá: Python 3, [pandoc](https://pandoc.org/), Node.js és [Playwright](https://playwright.dev/) (Chromiummal), valamint az [Inter](https://rsms.me/inter/) betűtípus.

```sh
sh tools/build.sh
```

Az eredmény a `maui-notes.pdf`, amelyet a `.gitignore` kihagy a repóból. A kész PDF a kiadások (releases) oldaláról tölthető le. A kiadás három fájlját a `sh tools/release.sh 0.9.1` készíti el a `release` mappába; a két zip a legutóbbi commit `data` és `samples` mappájából készül. A PDF-ben a repó fájljaira mutató hivatkozások a kiadás címkéjére (`v0.9.1`) visznek.

A UI-vázlatok a `tools/figures.py` leírásaiból készülnek: `python3 tools/mauisvg.py img` (Pillow kell hozzá).

## Verziószámozás

A verziószám a [Semantic Versioning](https://semver.org/lang/hu/) szerkezetét követi (MAJOR.MINOR.PATCH), egy jegyzetre alkalmazva:

- **MAJOR:** az 1.0 akkor jelenik meg, amikor mind a kilenc fejezet és a három függelék lektorált. Utána akkor nő, ha a jegyzet felépítése alapjaiban változik (például a fejezetek sorrendje vagy beosztása).
- **MINOR:** az 1.0 előtt a megírt fejezetek száma: a 0.9-ben mind a kilenc fejezet megvan. Az 1.0 után új fejezet, függelék vagy feladat, illetve olyan átrendezés növeli, amely megváltoztatja a feladatok számozását.
- **PATCH:** javítás, pontosítás, tördelés, illetve a meglévő feladatok módszerének igazítása, új feladat és átszámozás nélkül (például 0.9.1).

Az első kiadás még más számozással, 0.1 néven jelent meg; abban is mind a kilenc fejezet benne van.

A változások részletei a [CHANGELOG.md](CHANGELOG.md) fájlban vannak.

## Közreműködők

Összeállította: [Juhász Zoltán](https://www.linkedin.com/in/juhaszzoltan/).

Készült az [NMSZC Szent-Györgyi Albert Technikum](https://szentgyorgyi-nmszc.hu/) számára.

## Licenc

[Creative Commons Nevezd meg! – Ne add el! – Így add tovább! 4.0 Nemzetközi](https://creativecommons.org/licenses/by-nc-sa/4.0/deed.hu) (CC BY-NC-SA 4.0). Szabadon felhasználható és átdolgozható nem kereskedelmi célra, a szerző megnevezésével, és az átdolgozás is csak ugyanezzel a licenccel adható tovább. A teljes szöveg a [LICENSE](LICENSE) fájlban van.
