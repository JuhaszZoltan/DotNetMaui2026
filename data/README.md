# Adatfájlok

A jegyzet feladataihoz tartozó adatfájlok. A megfelelő fájlt a saját projekted `Resources\Raw` mappájába másold: ami ott van, azt a fordító becsomagolja az appba (4.3 feladat).

Minden adatfájl UTF-8 kódolású. Az ételek és az árak **kitaláltak**; a hegycsúcsok valódiak, a magasságuk és a koordinátáik közelítők.

| Fájl | Feladat | Tartalom | Mezők |
|---|---|---|---|
| `dishes.csv` | 4.3, 4.4 | 15 étel négy kategóriában; az első sor fejléc, az elválasztó vessző | név, kategória, ár (Ft), vegetáriánus-e (`true`/`false`) |
| `destinations.json` | 9.2 | 12 magyarországi hegycsúcs | `name`, `region`, `elevation` (m), `latitude`, `longitude`, `description` |
