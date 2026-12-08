"""A jegyzet UI-vázlatai. Új ábra: új @fig függvény; a fájl neve img/ui_<függvénynév>.svg."""
from mauisvg import Phone, figure, fig

@fig
def legend():
    p = Phone("Jelmagyarázat")
    p.add("label", "Label: állandó szöveg")
    p.add("dyn", "Label: a program írja át")
    p.add("entry", "Entry: ide gépel a felhasználó")
    p.add("button", "Button")
    p.add("picker", "Picker: választólista")
    p.add("slider", pos=0.4)
    p.add("switch", "Switch")
    p.add("check", "CheckBox")
    p.add("stepper", "Stepper")
    p.add("image", "Image", h=44)
    return figure(p)

@fig
def counter():
    p = Phone("Számláló")
    p.add("space", h=40)
    p.add("dyn", "0", size=40, center=True, gap=20)
    p.add("button", "Koppints ide!")
    p.add("button", "Nullázás", plain=True)
    return figure(p)

@fig
def hello():
    p = Phone("Első app")
    p.add("space", h=14)
    p.add("label", "Szia, MAUI!", size=26, center=True, gap=14)
    p.add("label", "Ez az első saját képernyőm.", center=True)
    return figure(p)

@fig
def greeter():
    p = Phone("Köszöntő")
    p.add("label", "Hogy hívnak?")
    p.add("entry", "a neved")
    p.add("button", "Köszönj!")
    p.add("dyn", "Szia, Boglárka!", size=17)
    p.add("button", "Törlés")
    return figure(p)

@fig
def tip():
    p = Phone("Borravaló")
    p.add("label", "A számla összege (Ft)")
    p.add("entry", "például 8400")
    p.add("dyn", "Borravaló: 10%")
    p.add("slider", pos=0.4)
    p.add("dyn", "Borravaló: 840 Ft")
    p.add("dyn", "Fizetendő: 9240 Ft", size=18)
    return figure(p)

@fig
def pizza():
    p = Phone("Pizzarendelés")
    p.add("picker", "Válassz méretet!")
    p.add("check", "Extra sajt (+400 Ft)", on=True)
    p.add("switch", "Házhoz szállítás (+600 Ft)", on=False)
    p.row([("stepper", ""), ("dyn", "2 db")], weights=[1.1, 1])
    p.add("dyn", "Fizetendő: 7200 Ft", size=17)
    p.add("button", "Megrendelem")
    return figure(p)

@fig
def rps():
    p = Phone("Kő, papír, olló")
    p.add("label", "Az első három győzelemig játszunk.", center=True, size=11.5)
    p.add("button", "Kő")
    p.add("button", "Papír")
    p.add("button", "Olló")
    p.add("dyn", "A gép választása: olló", center=True)
    p.add("dyn", "Nyertél!", size=19, center=True)
    p.add("dyn", "Te 2 : 1 Gép", center=True)
    p.add("button", "Új játék (csak a játék végén látszik)", plain=True, size=10.5)
    return figure(p)

@fig
def layouts():
    a = Phone("VerticalStackLayout", caption="egymás alá")
    for s in ("első", "második", "harmadik"):
        a.add("cell", s)
    b = Phone("HorizontalStackLayout", caption="egymás mellé")
    b.row([("cell", "első"), ("cell", "második"), ("cell", "3."), (None, None)], weights=[1, 1.3, 0.7, 0.4], colgap=8)
    c = Phone("Grid", caption="sorok és oszlopok")
    c.row([("cell", "0. sor, 0. oszlop", {"h": 44}), ("cell", "0, 1", {"h": 44})], weights=[2, 1], colgap=0, gap=0)
    c.row([("cell", "1, 0", {"h": 44}), ("cell", "1, 1", {"h": 44})], weights=[2, 1], colgap=0, gap=0)
    c.row([("cell", "2. sor: Grid.ColumnSpan=2", {"h": 44})], gap=0)
    return figure(a, b, c)

@fig
def card():
    p = Phone("Névjegy")
    p.add("image", "Image", h=84, iw=110)
    p.add("label", "Kovács Boglárka", size=19, weight=600, center=True)
    p.add("label", "szoftverfejlesztő és -tesztelő tanuló", center=True, size=11, gap=20)
    def inner(q):
        q.add("label", "✉   boglarka@example.com", size=11.5)
        q.add("label", "☎   +36 30 555 0142", size=11.5)
        q.add("label", "⌂   Budapest", size=11.5, gap=4)
    p.card(inner)
    return figure(p)

@fig
def login():
    p = Phone("Bejelentkezés")
    p.row([("label", "E-mail"), ("entry", "nev@example.com")], weights=[1, 2.6])
    p.row([("label", "Jelszó"), ("entry", "••••••••")], weights=[1, 2.6])
    p.row([(None, None), ("button", "Belépés")], weights=[1, 2.6])
    p.y = 470 - 7 - 12 - 26
    p.add("dyn", "A jelszó legalább 8 karakter.", center=True, size=11.5)
    q = Phone("A Grid cellái", caption="Auto: amennyi kell;  *: ami marad")
    q.row([("cell", "Auto", {"h": 30}), ("cell", "*", {"h": 30})], weights=[1, 2.6], colgap=0, gap=0)
    q.row([("cell", "Auto", {"h": 30}), ("cell", "", {"h": 30})], weights=[1, 2.6], colgap=0, gap=0)
    q.row([("cell", "Auto", {"h": 34}), ("cell", "", {"h": 34})], weights=[1, 2.6], colgap=0, gap=0)
    q.row([("cell", "* : a maradék magasság", {"h": 302})], gap=0)
    return figure(p, q)

@fig
def calculator():
    p = Phone("Számológép")
    p.add("space", h=40)
    p.add("dyn", "1250", size=32, h=52, gap=10)
    for r in ("789÷", "456×", "123−", "C0=+"):
        p.row([("button", ch, {"h": 54, "size": 17}) for ch in r], gap=8, colgap=8)
    return figure(p)

@fig
def registration():
    p = Phone("Regisztráció")
    for s in ("Név", "E-mail", "Jelszó", "Jelszó még egyszer"):
        p.add("label", s, gap=2, size=11.5); p.add("entry", "", h=26)
    p.add("label", "Születési dátum", gap=2, size=11.5); p.row([("picker", "2007. 05. 14."), (None, None)], weights=[1.3, 1])
    p.add("label", "Bemutatkozás", gap=2, size=11.5); p.add("editor", "Írj magadról néhány mondatot!", h=80)
    q = Phone("Regisztráció", caption="lejjebb görgetve")
    q.add("label", "Születési dátum", gap=2, size=11.5); q.row([("picker", "2007. 05. 14."), (None, None)], weights=[1.3, 1])
    q.add("label", "Bemutatkozás", gap=2, size=11.5); q.add("editor", "Írj magadról néhány mondatot!", h=80)
    q.add("switch", "Elfogadom a feltételeket")
    q.add("button", "Regisztráció")
    return figure(p, q)

@fig
def styled():
    p = Phone("Bejelentkezés")
    p.add("label", "Üdv újra!", size=22, weight=600, center=True, fill="#14506b", gap=12)
    p.add("entry", "e-mail"); p.add("entry", "jelszó")
    p.add("button", "Belépés", h=36); p.add("button", "Regisztráció", h=36)
    return figure(p)

@fig
def shopping():
    p = Phone("Bevásárlólista")
    p.row([("entry", "mit vegyünk?"), ("button", "Hozzáad")], weights=[1.7, 1])
    p.add("list", ["kenyér", "tej", "paradicsom", "túró rudi"], selected=2)
    p.y = 470 - 7 - 12 - 32
    p.row([("dyn", "4 tétel", {"h": 32}), ("button", "Töröl")], weights=[1.7, 1])
    return figure(p)

@fig
def menu():
    p = Phone("Étlap", pad=0)
    p.add("list", [("Gulyásleves", "Leves", "2400 Ft"), ("Gombakrémleves", "Leves", "1900 Ft"), ("Rántott sajt", "Főétel", "3600 Ft"),
                   ("Csirkepaprikás", "Főétel", "4200 Ft"), ("Somlói galuska", "Desszert", "1800 Ft")], boxed=False, rowh=46)
    return figure(p)

@fig
def menu_search():
    p = Phone("Étlap")
    p.add("search", "keresés az étlapon")
    p.row([("picker", "Leves"), ("switch", "húsmentes", {"on": True})], weights=[1, 1.15], colgap=10)
    p.add("list", [("Gombakrémleves", "Leves", "1900 Ft"), ("Hideg meggyleves", "Leves", "1900 Ft")], rowh=46)
    p.y = 470 - 7 - 12 - 24
    p.add("dyn", "Találat: 2 / 15")
    return figure(p)

@fig
def fontpreview():
    p = Phone("Betűméret")
    p.add("entry", "Árvíztűrő tükörfúrógép")
    p.add("slider", pos=0.45)
    p.add("dyn", "Méret: 32")
    p.add("dyn", "Árvíztűrő tükör…", size=24)
    return figure(p)

@fig
def fuel():
    p = Phone("Útiköltség")
    p.add("dyn", "Távolság: 220 km"); p.add("slider", pos=0.22)
    p.add("dyn", "Fogyasztás: 6.5 l/100 km"); p.add("slider", pos=0.3)
    p.add("dyn", "Benzinár: 600 Ft/l"); p.add("slider", pos=0.4, gap=22)
    p.add("dyn", "Az út ára: 8580 Ft", size=19)
    return figure(p)

@fig
def counter_mvvm():
    p = Phone("Számláló")
    p.add("space", h=20)
    p.add("dyn", "21", size=40, center=True, gap=20)
    p.add("button", "+1"); p.add("button", "+10"); p.add("button", "Nullázás")
    return figure(p)

@fig
def todo():
    p = Phone("Teendők")
    p.row([("entry", "új teendő"), ("button", "Hozzáad")], weights=[1.7, 1])
    p.add("check", "bevásárolni", on=True, gap=4)
    p.add("check", "matekházi", on=False, gap=4)
    p.add("check", "edzés 18:00", on=False, gap=4)
    p.y = 470 - 7 - 12 - 32
    p.row([("dyn", "3 teendő", {"h": 32}), ("button", "Készek törlése", {"size": 11})], weights=[1.2, 1])
    return figure(p)

MOVIES = [("Kontroll", "2003 · thriller", "8/10"), ("Macskafogó", "1986 · animáció", "9/10"), ("A tanú", "1969 · szatíra", "9/10")]
TABS = ["Filmek", "Statisztika"]

@fig
def movieshelf():
    a = Phone("Filmek", tabs=TABS, active=0, pad=0, caption="Filmek fül")
    a.add("list", MOVIES, boxed=False, rowh=46)
    b = Phone("Statisztika", tabs=TABS, active=1, caption="Statisztika fül")
    b.add("dyn", "3 film a polcon", size=16)
    b.add("dyn", "Átlagos értékelés: 8.7")
    b.add("dyn", "A legjobb: Macskafogó (9/10)", gap=18)
    b.add("label", "Műfajok", weight=600)
    b.add("list", ["animáció: 1 film", "szatíra: 1 film", "thriller: 1 film"])
    return figure(a, b)

@fig
def moviedetails():
    a = Phone("Filmek", tabs=TABS, active=0, pad=0, caption="koppintás egy filmre…")
    a.add("list", MOVIES, boxed=False, rowh=46, selected=1)
    b = Phone("Részletek", back=True, tabs=TABS, active=0, caption="…megnyílik a részletek oldal")
    b.add("dyn", "Macskafogó", size=22, gap=10)
    b.add("dyn", "1986 · animáció")
    b.add("dyn", "Értékelés: 9/10", size=16)
    b.add("dyn", "Nincs megjegyzés.", gap=26)
    b.add("button", "Törlés a polcról")
    return figure(a, b)

@fig
def addmovie():
    a = Phone("Filmek", tabs=TABS, active=0, pad=0, action="Új film", caption="az Új film gomb a címsorban")
    a.add("list", MOVIES, boxed=False, rowh=46)
    b = Phone(None, caption="modális oldal: nincs címsor, nincs fülsor")
    b.add("label", "Új film", size=19, weight=600, gap=10)
    b.add("entry", "cím")
    b.add("entry", "megjelenés éve")
    b.add("picker", "műfaj")
    b.add("dyn", "Értékelés: 5/10")
    b.add("slider", pos=0.45)
    b.add("editor", "megjegyzés")
    b.row([("button", "Mégse"), ("button", "Mentés")])
    return figure(a, b)

@fig
def slowbutton():
    p = Phone("Lassú gomb")
    p.add("button", "Koppintások: 7")
    p.add("button", "Lassú munka: rosszul")
    p.add("button", "Lassú munka: jól")
    p.add("spinner")
    p.add("dyn", "Dolgozom…", center=True)
    return figure(p)

@fig
def weather():
    p = Phone("Időjárás")
    p.add("picker", "Balassagyarmat")
    p.add("button", "Lekérdezés")
    p.add("spinner")
    p.add("dyn", "3 °C", size=40, center=True, gap=10)
    p.add("dyn", "borult", size=17, center=True)
    p.add("dyn", "Szél: 8 km/h", center=True)
    return figure(p)

DAYS = [("dec. 8., kedd", "borult", "1 / 5 °C"), ("dec. 9., szerda", "eső", "0 / 4 °C"), ("dec. 10., csütörtök", "havazás", "-4 / 1 °C"),
        ("dec. 11., péntek", "kevés felhő", "-5 / 0 °C"), ("dec. 12., szombat", "derült", "-6 / 1 °C")]

@fig
def forecast():
    a = Phone("Időjárás", action="Frissítés", caption="7.3: előrejelzés listában")
    a.add("picker", "Balassagyarmat")
    a.row([("dyn", "3 °C", {"size": 26, "h": 40}), ("dyn", "borult, szél: 8 km/h", {"h": 40, "size": 11.5})], weights=[1, 1.9])
    a.add("list", DAYS, rowh=44)
    b = Phone("Időjárás", action="Frissítés", caption="7.4: nincs net, mentett adat")
    b.add("picker", "Balassagyarmat")
    b.row([("dyn", "3 °C", {"size": 26, "h": 40}), ("dyn", "borult, szél: 8 km/h", {"h": 40, "size": 11.5})], weights=[1, 1.9])
    b.add("dyn", "Nincs internetkapcsolat. A legutóbb…", size=10.5)
    b.add("list", DAYS[:4], rowh=44)
    return figure(a, b)

TRAILTABS = ["Túrák", "Új túra"]

@fig
def trails():
    a = Phone("Túrák", tabs=TRAILTABS, active=0, caption="lista a szerverről (GET)")
    a.add("picker", "Mátra")
    a.add("dyn", "3 túra", size=10.5)
    a.add("list", [("Kékestető körút", "Mátra · 12.5 km · körtúra"), ("Galya-tető gerincút", "Mátra · 18.2 km"),
                   ("Mátraházai erdei tanösvény", "Mátra · 3.4 km · körtúra")], rowh=44)
    b = Phone("Új túra", tabs=TRAILTABS, active=1, caption="új elem küldése (POST)")
    b.add("entry", "a túra neve")
    b.add("entry", "tájegység")
    b.add("entry", "hossz (km)")
    b.add("switch", "körtúra", on=False)
    b.add("button", "Felvétel")
    return figure(a, b)

TRIPTABS = ["Úti célok", "Terveim"]
DEST = [("Kékes", "Mátra · 1014 m"), ("Galya-tető", "Mátra · 964 m"), ("Istállós-kő", "Bükk · 959 m"),
        ("Csóványos", "Börzsöny · 938 m"), ("Nagy-Milic", "Zempléni-hegység · 894 m"), ("Írott-kő", "Kőszegi-hegység · 882 m")]

@fig
def trip_phone():
    a = Phone("Úti célok", tabs=TRIPTABS, active=0, caption="1. úti célok (fül)")
    a.add("search", "név vagy tájegység")
    a.add("list", DEST[:5], rowh=44)
    b = Phone("Úti cél", back=True, tabs=TRIPTABS, active=0, caption="2. részletek és előrejelzés")
    b.add("dyn", "Karancs", size=20, gap=6)
    b.add("dyn", "Karancs · 729 m", size=11.5, gap=6)
    b.add("dyn", "Salgótarján fölött magasodik…", size=11.5, gap=10)
    b.add("label", "Előrejelzés", weight=600, gap=4)
    b.add("list", ["dec. 8., kedd   havazás   -3 / 3 °C", "dec. 9., szerda   eső   0 / 4 °C", "…"], gap=10)
    b.add("label", "Mikor mennél?", weight=600, gap=4)
    b.add("picker", "2026. 12. 12.")
    b.add("entry", "megjegyzés")
    b.add("button", "Tervbe veszem")
    return figure(a, b)

@fig
def trip_plans():
    a = Phone("Terveim", tabs=TRIPTABS, active=1, action="Törlés", caption="3. terveim (fül)")
    a.add("list", [("Karancs", "2026. december 12., szombat"), ("Kékes", "2026. december 20., vasárnap"),
                   ("Zengő", "2027. január 5., kedd")], rowh=46, selected=1)
    a.y = 470 - 7 - 40 - 12 - 24
    a.add("dyn", "3 terv, ebből 3 még előttünk van.", size=10.5)
    return figure(a)

@fig
def trip_windows():
    p = Phone("Kirándulástervező", wide=700)
    p.row([("label", "Úti célok", {"weight": 600}), ("label", "Terveim"), (None, None), (None, None), (None, None)])
    p.add("rule")
    p.add("search", "név vagy tájegység")
    for i in (0, 3):
        p.row([("list", [DEST[i]], {}), ("list", [DEST[i + 1]], {}), ("list", [DEST[i + 2]], {})], colgap=10)
    p.row([("list", [("Pilis-tető", "Pilis · 756 m")], {}), ("list", [("Karancs", "Karancs · 729 m")], {}),
           ("list", [("Kőris-hegy", "Bakony · 709 m")], {})], colgap=10)
    return figure(p)
