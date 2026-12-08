# Változásnapló

A formátum a [Keep a Changelog](https://keepachangelog.com/) ajánlását követi, a verziószámok a [Semantic Versioning](https://semver.org/lang/hu/) szerint változnak.

## [Unreleased]

## [0.1] – 2026-12-08

Az első változat.

### Hozzáadva

- Jegyzet (`maui-notes.md`): kilenc fejezet a környezet beállításától a két platformra kiadott záróprojektig. Minden feladat felépítése: cél, UI-vázlat, új elem, felület (XAML), működés, ellenőrzőtáblázat, továbbfejlesztési lehetőségek; a fejezetek végén gyakorló feladatok és „Vizsgaremekhez” összefoglaló.
- Elnevezés és eseménykezelés a Microsoft szokása szerint (`countLabel`, `OnResetClicked`, feliratkozás a XAML-ben); a váltásokat „Eddig így volt, innentől így lesz” részek magyarázzák.
- 05. fejezet: adatkötés, kézzel írt ViewModel, parancs. 09. fejezet: a záróprojekt ipari felépítésben (CommunityToolkit.Mvvm, dependency injection), Androidra és Windowsra kiadva.
- Függelékek: A – megfeleltetés WinFormsból MAUI-ba; B – hibaelhárítás; C – kitekintés.
- Adatfájlok a `data` mappában, leírásuk a `data/README.md` fájlban.
- PDF-építés: `tools/build.sh` (pandoc és Chromium); a UI-vázlatok rajzolója: `tools/mauisvg.py`.

[Unreleased]: https://github.com/JuhaszZoltan/DotNetMaui2026/compare/v0.1...HEAD
[0.1]: https://github.com/JuhaszZoltan/DotNetMaui2026/releases/tag/v0.1
