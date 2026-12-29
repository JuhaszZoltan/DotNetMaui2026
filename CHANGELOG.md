# Változásnapló

A formátum a [Keep a Changelog](https://keepachangelog.com/) ajánlását követi, a verziószámok a [Semantic Versioning](https://semver.org/lang/hu/) szerint változnak.

## [Unreleased]

## [0.9.1] – 2026-12-29

### Hozzáadva

- `samples` mappa: a vezetett feladatok 22 kész appja megnyitható, megjegyzésekkel ellátott projektként (1–7. és 9. fejezet), és a 7.5 feladat szervere (`TrailsApi`). A kiadás mellett külön zip fájlban is letölthető.
- 1.4, 2.2–2.6, 3.1–3.5, 4.1–4.5, 5.1–5.4, 6.1–6.4, 7.1–7.5, 9.1–9.5: „A teljes kód” sor a feladat végén, hivatkozással a kész projektre és a fontos részek sorszámaira.
- A jegyzet eleje megmondja, hol van a teljes kód, és mikor érdemes megnyitni.

### Módosítva

- 2.5, 2.6, 3.1, 3.3, 3.4, 5.4, 6.2, 6.4, 7.4, 7.5, 9.2, 9.4: a 40 sornál hosszabb kódblokk két-három darabban, a darabok előtt magyarázattal. A kód nem változott.
- 2.6, 7.3, 9.3, 9.4: a mezők, az oldal eleje, illetve a kliens időkorlátja kódként is ott van, nem csak mondatban leírva.
- 5.3, 7.4, 7.5, 9.3, 9.4: a lépések megmondják, melyik `using` sorok kellenek a fájl elejére; a 7.3 azt is, hogy a 7.2 `OnLoadClicked()` metódusa törlendő.
- 4.3, 9.2: az adatfájl neve hivatkozás a `data` mappa fájljára.
- 7.5: a szerver kész projektje a `samples` mappából indítható, nem kell külön elkérni.
- PDF: a repó fájljaira mutató hivatkozások a kiadás címkéjére visznek.

## [0.9] – 2026-12-25

### Hozzáadva

- A kiadás mellett zip fájl is letölthető a feladatok adatfájljaival; a jegyzet eleje, a 4.3 és a 9.2 megmondja, hol van.

### Módosítva

- Verziószámozás: az 1.0 előtt a középső szám a megírt fejezetek száma, ezért a 0.1 után a 0.9 következik. A fejezetek száma nem változott.
- 1.2, B.1: az emulátorhoz API 36 választandó; az API 37 rendszerképe hibával megállhat.
- 3.5: a cím színe a témával együtt változik, így sötét témában is olvasható.
- 4.2: az elgépelt adatkötés figyelmeztetést ad (MAUIG2045), nem fordítási hibát; tipp, amellyel hibává tehető.
- 6.2: a statisztika kódjában a gyűjtemény típusa ki van írva (`ObservableCollection<Movie>`) a `var` helyett.
- 6.4: a modális oldalt az Android *vissza* gombja is bezárja; leírás arról, hogyan tiltható le.
- 1–7. és 9. fejezet, gyakorló feladatok: pontosabb szöveg és figyelmeztetések ott, ahol egy adattípus, fájlformátum vagy navigációs lépés könnyen félrevisz; az 1. fejezet gyakorló appja `AboutMe` lett, mert a `BusinessCard` a 3.1 feladaté. A 3.4 leírja, hogyan számolj a `DatePicker` dátumával.
- 8.5: tájékoztatás a Google 2027-re bejelentett fejlesztői ellenőrzéséről.
- 9.1, C.3: pontosabb leírás arról, melyik ViewModel tesztelhető önmagában.

### Javítva

- PDF: az összehasonlító táblázatok (például „Eddig így volt, innentől így lesz”, Debug és Release) fejléce hiányzott, mert a stíluslap elrejtette azt a fejsort, amelynek van üres cellája.
- PDF: az „Eddig így volt, innentől így lesz” rész a 02. fejezetben új oldalon kezdődik, így a táblázata nem törik ketté.
- PDF: a számozott lépés nem marad az oldal alján a hozzá tartozó kód nélkül.
- 4.4, 9. fejezet: a keresés magyar beállítású készüléken a kettős betűket minden platformon megtalálja (`OrdinalIgnoreCase`); „Jó tudni” doboz arról, hogyan kezeli a .NET a magyar kettős betűket.
- 4.1, 4.5: törlés után megszűnik a kijelölés, így a következő *Töröl* újra figyelmeztet.
- 4.4: az étlapkeresőben megmaradt az ételre koppintva felugró üzenet.
- 7.5: a túraalkalmazás az értelmezhetetlen szerverválaszt (`JsonException`) is kezeli.
- Hibás hivatkozások (MVVM: 5.4, `[JsonPropertyName]`: 7.2 feladat), névelők, pontosítások a 2., 3., 5., 7. és 8. fejezetben.

## [0.1] – 2026-12-08

Az első változat.

### Hozzáadva

- Jegyzet (`maui-notes.md`): kilenc fejezet a környezet beállításától a két platformra kiadott záróprojektig. Minden feladat felépítése: cél, UI-vázlat, új elem, felület (XAML), működés, ellenőrzőtáblázat, továbbfejlesztési lehetőségek; a fejezetek végén gyakorló feladatok és „Vizsgaremekhez” összefoglaló.
- Elnevezés és eseménykezelés a Microsoft szokása szerint (`countLabel`, `OnResetClicked`, feliratkozás a XAML-ben); a váltásokat „Eddig így volt, innentől így lesz” részek magyarázzák.
- 05. fejezet: adatkötés, kézzel írt ViewModel, parancs. 09. fejezet: a záróprojekt ipari felépítésben (CommunityToolkit.Mvvm, dependency injection), Androidra és Windowsra kiadva.
- Függelékek: A – megfeleltetés WinFormsból MAUI-ba; B – hibaelhárítás; C – kitekintés.
- Adatfájlok a `data` mappában, leírásuk a `data/README.md` fájlban.
- PDF-építés: `tools/build.sh` (pandoc és Chromium); a UI-vázlatok rajzolója: `tools/mauisvg.py`.

[Unreleased]: https://github.com/JuhaszZoltan/DotNetMaui2026/compare/v0.9.1...HEAD
[0.9.1]: https://github.com/JuhaszZoltan/DotNetMaui2026/compare/v0.9...v0.9.1
[0.9]: https://github.com/JuhaszZoltan/DotNetMaui2026/compare/v0.1...v0.9
[0.1]: https://github.com/JuhaszZoltan/DotNetMaui2026/releases/tag/v0.1
