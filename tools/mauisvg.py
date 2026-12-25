"""UI-vázlat (wireframe) SVG generátor a MAUI-jegyzethez: telefonkeretes képernyők.
Használat: python3 tools/mauisvg.py img   (a tools/figures.py minden ábráját legenerálja az img/ mappába)
Egy ábra egy vagy több telefon egymás mellett. A tartalom felülről lefelé „folyik”,
ahogy a VerticalStackLayout: nem kell koordinátákat számolni."""
from xml.sax.saxutils import escape as esc
import os, sys

INK = "#1b2330"; MUTED = "#5d6878"; LINE = "#8c97a6"; SOFT = "#f3f5f8"; RO = "#e9ecf1"
ACC = "#14506b"; ACC_SOFT = "#e6f0f4"; WHITE = "#ffffff"
FONT = "Inter, 'Segoe UI', Arial, sans-serif"
FS = 12.5
FONTDIR = "/usr/share/fonts/opentype/inter/"
_fonts = {}

def tw(text, size=FS, weight=400, italic=False):
    name = "Inter-Italic.otf" if italic else {400: "Inter-Regular.otf", 500: "Inter-Medium.otf", 600: "Inter-SemiBold.otf"}.get(weight, "Inter-Regular.otf")
    try:
        from PIL import ImageFont
        key = (name, size)
        if key not in _fonts:
            _fonts[key] = ImageFont.truetype(FONTDIR + name, size=round(size * 4))
        return _fonts[key].getlength(text) / 4
    except Exception:
        return len(text) * size * 0.55

PW, PH = 236, 470          # a telefon külső mérete: minden ábrán azonos
BEZ = 7                    # a keret vastagsága
SB = 18                    # állapotsor
NB = 34                    # címsor (navigation bar)
TABH = 40                  # alsó fülsor
PAD = 12                   # a tartalom margója

class Phone:
    def __init__(self, title=None, back=False, tabs=None, active=0, caption=None, pad=PAD, wide=None, action=None):
        self.title, self.back, self.tabs, self.active, self.caption = title, back, tabs, active, caption
        self.action = action         # ToolbarItem felirata a címsor jobb szélén
        self.w = wide or PW          # wide: asztali ablak szélessége (Windows-vázlat)
        self.desktop = wide is not None
        self.o = []
        self.pad = pad
        self.x0 = BEZ + pad
        self.cw = self.w - 2 * BEZ - 2 * pad
        self.y = BEZ + SB + (NB if title else 0) + pad
        if self.desktop:
            self.y = 28 + (NB if title else 0) + pad
    def a(self, s): self.o.append(s)
    def t(self, x, y, s, size=FS, fill=INK, anchor="start", italic=False, weight=400):
        st = ' font-style="italic"' if italic else ''
        self.a(f'<text x="{x:.1f}" y="{y:.1f}" font-size="{size}" fill="{fill}" text-anchor="{anchor}" font-weight="{weight}"{st}>{esc(s)}</text>')
    # --- rajzoló függvények: (x, y, w, szöveg, ...) -> magasság ---
    def _label(self, x, y, w, s, size=FS, weight=400, center=False, fill=INK, **k):
        ax, an = (x + w / 2, "middle") if center else (x, "start")
        self.t(ax, y + size, s, size=size, weight=weight, anchor=an, fill=fill)
        return size * 1.35
    def _dyn(self, x, y, w, s, size=FS, h=None, center=False, **k):
        h = h or size * 1.9
        self.a(f'<rect x="{x}" y="{y}" width="{w}" height="{h:.1f}" rx="3" fill="{ACC_SOFT}" stroke="{ACC}" stroke-width="1" stroke-dasharray="4 3"/>')
        ax, an = (x + w / 2, "middle") if center else (x + 7, "start")
        self.t(ax, y + h / 2 + size * 0.36, s, size=size, fill=ACC, italic=True, anchor=an)
        return h
    def _entry(self, x, y, w, s, h=28, **k):
        self.a(f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="3" fill="{WHITE}" stroke="{LINE}" stroke-width="1"/>')
        self.t(x + 7, y + h / 2 + 4, s, fill=MUTED, italic=True, size=11.5)
        return h
    def _editor(self, x, y, w, s, h=64, **k):
        self.a(f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="3" fill="{WHITE}" stroke="{LINE}" stroke-width="1"/>')
        self.t(x + 7, y + 18, s, fill=MUTED, italic=True, size=11.5)
        return h
    def _button(self, x, y, w, s, h=32, plain=False, disabled=False, size=FS, **k):
        fill, ink = (SOFT, INK) if plain else (ACC, WHITE)
        if disabled: fill, ink = (RO, MUTED)
        st = f' stroke="{LINE}" stroke-width="1"' if (plain or disabled) else ''
        self.a(f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="6" fill="{fill}"{st}/>')
        self.t(x + w / 2, y + h / 2 + size * 0.36, s, anchor="middle", fill=ink, weight=500, size=size)
        return h
    def _slider(self, x, y, w, s=None, pos=0.5, **k):
        cy = y + 11
        self.a(f'<path d="M{x+6} {cy} H{x+w-6}" stroke="{LINE}" stroke-width="3" stroke-linecap="round"/>')
        kx = x + 6 + (w - 12) * pos
        self.a(f'<path d="M{x+6} {cy} H{kx:.1f}" stroke="{ACC}" stroke-width="3" stroke-linecap="round"/>')
        self.a(f'<circle cx="{kx:.1f}" cy="{cy}" r="7" fill="{ACC}"/>')
        return 22
    def _switch(self, x, y, w, s, on=True, **k):
        self.t(x, y + 16, s)
        sx = x + w - 36
        self.a(f'<rect x="{sx}" y="{y+3}" width="36" height="18" rx="9" fill="{ACC if on else LINE}"/>')
        self.a(f'<circle cx="{sx + (27 if on else 9)}" cy="{y+12}" r="7" fill="{WHITE}"/>')
        return 24
    def _check(self, x, y, w, s, on=True, **k):
        self.a(f'<rect x="{x}" y="{y+4}" width="15" height="15" rx="2" fill="{ACC if on else WHITE}" stroke="{ACC if on else INK}" stroke-width="1.2"/>')
        if on: self.a(f'<path d="M{x+3.5} {y+12} l3 3 l5 -6.5" fill="none" stroke="{WHITE}" stroke-width="2"/>')
        self.t(x + 23, y + 16, s)
        return 24
    def _radio(self, x, y, w, s, on=False, **k):
        self.a(f'<circle cx="{x+8}" cy="{y+12}" r="7" fill="{WHITE}" stroke="{ACC if on else INK}" stroke-width="1.3"/>')
        if on: self.a(f'<circle cx="{x+8}" cy="{y+12}" r="3.6" fill="{ACC}"/>')
        self.t(x + 23, y + 16, s)
        return 24
    def _stepper(self, x, y, w, s, **k):
        if s: self.t(x, y + 19, s)
        sx = x + w - 76 if s else x
        for i, sign in enumerate("−+"):
            self.a(f'<rect x="{sx + i*40}" y="{y}" width="36" height="28" rx="5" fill="{SOFT}" stroke="{LINE}" stroke-width="1"/>')
            self.t(sx + i * 40 + 18, y + 19, sign, anchor="middle", size=15, weight=500)
        return 28
    def _picker(self, x, y, w, s, h=28, **k):
        self._entry(x, y, w, s, h)
        self.a(f'<path d="M{x+w-19} {y+h/2-3} l5 6 l5 -6" fill="none" stroke="{MUTED}" stroke-width="1.5"/>')
        return h
    def _search(self, x, y, w, s, h=30, **k):
        self.a(f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="15" fill="{SOFT}" stroke="{LINE}" stroke-width="1"/>')
        self.a(f'<circle cx="{x+15}" cy="{y+14}" r="4.5" fill="none" stroke="{MUTED}" stroke-width="1.4"/><path d="M{x+18.5} {y+17.5} l4 4" stroke="{MUTED}" stroke-width="1.4"/>')
        self.t(x + 29, y + h / 2 + 4, s, fill=MUTED, italic=True, size=11.5)
        return h
    def _image(self, x, y, w, s, h=70, iw=None, **k):
        iw = iw or w; ix = x + (w - iw) / 2
        self.a(f'<rect x="{ix}" y="{y}" width="{iw}" height="{h}" rx="3" fill="{SOFT}" stroke="{LINE}" stroke-width="1"/>')
        self.a(f'<path d="M{ix} {y} L{ix+iw} {y+h} M{ix+iw} {y} L{ix} {y+h}" stroke="{LINE}" stroke-width="0.7"/>')
        if s:
            lw = tw(s, 11) + 10
            self.a(f'<rect x="{ix+iw/2-lw/2:.1f}" y="{y+h/2-9}" width="{lw:.1f}" height="18" fill="{SOFT}"/>')
            self.t(ix + iw / 2, y + h / 2 + 4, s, size=11, fill=MUTED, anchor="middle", italic=True)
        return h
    def _list(self, x, y, w, items, rowh=None, selected=None, boxed=True, **k):
        two = any(isinstance(i, (tuple, list)) for i in items)
        rowh = rowh or (40 if two else 26)
        h = rowh * len(items)
        if boxed: self.a(f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="3" fill="{WHITE}" stroke="{LINE}" stroke-width="1" stroke-dasharray="2 3"/>')
        for i, it in enumerate(items):
            ry = y + i * rowh
            if selected == i:
                self.a(f'<rect x="{x+1}" y="{ry+1}" width="{w-2}" height="{rowh-2}" fill="{ACC_SOFT}"/>')
            if i: self.a(f'<path d="M{x+6} {ry} H{x+w-6}" stroke="{RO}" stroke-width="1"/>')
            if isinstance(it, (tuple, list)):
                self.t(x + 9, ry + 16, it[0], weight=500)
                self.t(x + 9, ry + 32, it[1], size=10.5, fill=MUTED)
                if len(it) > 2: self.t(x + w - 9, ry + 24, it[2], anchor="end", fill=ACC, weight=500)
            else:
                self.t(x + 9, ry + rowh / 2 + 4.5, it, fill=(MUTED if it == "…" else INK))
        return h
    def _spinner(self, x, y, w, s=None, **k):
        cx = x + w / 2
        self.a(f'<circle cx="{cx}" cy="{y+13}" r="10" fill="none" stroke="{RO}" stroke-width="3"/>')
        self.a(f'<path d="M{cx} {y+3} a10 10 0 0 1 10 10" fill="none" stroke="{ACC}" stroke-width="3" stroke-linecap="round"/>')
        return 26
    def _space(self, x, y, w, s=None, h=8, **k): return h
    def _rule(self, x, y, w, s=None, **k):
        self.a(f'<path d="M{x} {y+4} H{x+w}" stroke="{LINE}" stroke-width="0.8"/>'); return 8
    def _cell(self, x, y, w, s, h=34, **k):      # Grid-cella szaggatott kerettel (elrendezés-ábrákhoz)
        self.a(f'<rect x="{x}" y="{y}" width="{w}" height="{h}" fill="none" stroke="{ACC}" stroke-width="0.9" stroke-dasharray="3 3"/>')
        self.t(x + w / 2, y + h / 2 + 4, s, anchor="middle", size=11, fill=ACC, italic=True)
        return h
    # --- elhelyezés ---
    def add(self, kind, s=None, gap=8, indent=0, **k):
        h = getattr(self, "_" + kind)(self.x0 + indent, self.y, self.cw - indent, s, **k)
        self.y += h + gap
        return self
    def row(self, items, weights=None, gap=8, colgap=6, **common):
        """items: (kind, szöveg[, opciók]) hármasok egy sorban; weights: oszloparányok."""
        n = len(items); weights = weights or [1] * n
        total = sum(weights); avail = self.cw - colgap * (n - 1)
        x = self.x0; hmax = 0
        for it, wg in zip(items, weights):
            kind, s = it[0], it[1]; opts = dict(common); opts.update(it[2] if len(it) > 2 else {})
            w = avail * wg / total
            if kind:
                hmax = max(hmax, getattr(self, "_" + kind)(round(x, 1), self.y, round(w, 1), s, **opts))
            x += w + colgap
        self.y += hmax + gap
        return self
    def card(self, build, gap=8):
        """Keretezett doboz (Border): a build(self) függvény rajzolja a tartalmát."""
        y0 = self.y; ox, ow = self.x0, self.cw
        self.x0 += 9; self.cw -= 18; self.y += 9
        mark = len(self.o); build(self)
        self.y += 1
        self.o.insert(mark, f'<rect x="{ox}" y="{y0}" width="{ow}" height="{self.y - y0}" rx="6" fill="{WHITE}" stroke="{LINE}" stroke-width="1"/>')
        self.x0, self.cw = ox, ow; self.y += gap
        return self
    def bottom_button(self, s):
        y = PH - BEZ - (TABH if self.tabs else 0) - self.pad - 32
        self._button(self.x0, y, self.cw, s); return self
    def render(self):
        w = self.w
        if self.desktop:
            o = [f'<rect x="0.75" y="0.75" width="{w-1.5}" height="{PH-1.5}" rx="7" fill="{WHITE}" stroke="{INK}" stroke-width="1.5"/>',
                 f'<path d="M0.75 7.75 a7 7 0 0 1 7 -7 H{w-7.75} a7 7 0 0 1 7 7 V28 H0.75 z" fill="{SOFT}"/>',
                 f'<path d="M0.75 28 H{w-0.75}" stroke="{INK}" stroke-width="1"/>',
                 f'<path d="M{w-26} 10 l8 8 M{w-18} 10 l-8 8" stroke="{MUTED}" stroke-width="1.4"/>',
                 f'<rect x="{w-52}" y="10" width="8" height="8" fill="none" stroke="{MUTED}" stroke-width="1.3"/>',
                 f'<path d="M{w-78} 18 h8" stroke="{MUTED}" stroke-width="1.4"/>']
            if self.title:
                o.append(f'<text x="14" y="19" font-size="12.5" font-weight="600" fill="{INK}">{esc(self.title)}</text>')
            return o + self.o
        sx, sy, sw, sh = BEZ, BEZ, w - 2 * BEZ, PH - 2 * BEZ
        o = [f'<rect x="0.75" y="0.75" width="{w-1.5}" height="{PH-1.5}" rx="24" fill="{INK}"/>',
             f'<clipPath id="scr{self.number}"><rect x="{sx}" y="{sy}" width="{sw}" height="{sh}" rx="18"/></clipPath>',
             f'<g clip-path="url(#scr{self.number})">',
             f'<rect x="{sx}" y="{sy}" width="{sw}" height="{sh}" fill="{WHITE}"/>',
             f'<rect x="{sx}" y="{sy}" width="{sw}" height="{SB}" fill="{ACC if self.title else SOFT}"/>',
             f'<text x="{sx+14}" y="{sy+13}" font-size="9" font-weight="600" fill="{WHITE if self.title else MUTED}">9:41</text>',
             f'<rect x="{sx+sw-28}" y="{sy+6}" width="15" height="7" rx="1.5" fill="none" stroke="{WHITE if self.title else MUTED}" stroke-width="1"/>']
        if self.title:
            ny = sy + SB
            o.append(f'<rect x="{sx}" y="{ny}" width="{sw}" height="{NB}" fill="{ACC}"/>')
            tx = sx + 14
            if self.back:
                o.append(f'<path d="M{sx+20} {ny+11} l-6 6 l6 6 M{sx+14} {ny+17} h13" fill="none" stroke="{WHITE}" stroke-width="1.6"/>')
                tx = sx + 38
            o.append(f'<text x="{tx}" y="{ny+22}" font-size="13.5" font-weight="600" fill="{WHITE}">{esc(self.title)}</text>')
            if self.action:
                o.append(f'<text x="{sx+sw-12}" y="{ny+22}" font-size="11.5" font-weight="500" fill="{WHITE}" text-anchor="end">{esc(self.action)}</text>')
        o += self.o
        if self.tabs:
            ty = sy + sh - TABH
            o.append(f'<rect x="{sx}" y="{ty}" width="{sw}" height="{TABH}" fill="{SOFT}"/><path d="M{sx} {ty} H{sx+sw}" stroke="{LINE}" stroke-width="0.8"/>')
            n = len(self.tabs)
            for i, name in enumerate(self.tabs):
                cx = sx + sw * (i + 0.5) / n; col = ACC if i == self.active else MUTED
                o.append(f'<circle cx="{cx:.1f}" cy="{ty+13}" r="5" fill="{col if i == self.active else "none"}" stroke="{col}" stroke-width="1.3"/>')
                o.append(f'<text x="{cx:.1f}" y="{ty+32}" font-size="9.5" fill="{col}" text-anchor="middle" font-weight="{600 if i == self.active else 400}">{esc(name)}</text>')
        o.append('</g>')
        return o

def figure(*phones, gap=34):
    """Egy vagy több telefon egymás mellett; a telefon alatt opcionális képaláírás."""
    cap = any(p.caption for p in phones)
    W = sum(p.w for p in phones) + gap * (len(phones) - 1); H = PH + (24 if cap else 0)
    out = [f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {W} {H}" width="{W}" height="{H}" font-family="{FONT}">']
    x = 0
    for number, p in enumerate(phones, 1):
        p.number = number
        out.append(f'<g transform="translate({x} 0)">'); out += p.render()
        if p.caption:
            out.append(f'<text x="{p.w/2}" y="{PH+17}" font-size="11.5" fill="{ACC}" text-anchor="middle" font-style="italic">{esc(p.caption)}</text>')
        out.append('</g>'); x += p.w + gap
    out.append('</svg>')
    return "\n".join(out) + "\n"

FIG = {}
def fig(f): FIG[f.__name__] = f; return f

if __name__ == "__main__":
    sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
    import figures  # noqa: F401  (a @fig függvények itt regisztrálnak)
    outdir = sys.argv[1] if len(sys.argv) > 1 else "img"
    os.makedirs(outdir, exist_ok=True)
    from mauisvg import FIG as F2
    allfigs = {**FIG, **F2}
    for name, f in allfigs.items():
        open(os.path.join(outdir, f"ui_{name}.svg"), "w", encoding="utf-8").write(f())
    print(len(allfigs), "ábra")
