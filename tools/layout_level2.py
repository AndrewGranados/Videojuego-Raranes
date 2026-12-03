"""Nivel 2 — El bosque profundo: trazado (fuente única).
Genera Assets/Editor/SceneFactory.Level02.Layout.cs, revisa distancias de brinco y dibuja una vista previa.

Pisos: 0 = suelo (y < 8.6) · 1 = ramas bajas (8.6 – 26.6) · 2 = ramas altas (y > 26.6)
Brinco simple: alcance ≈ 2.75 u (huecos ≤ 2.4) · Doble brinco: ≈ 4.5 u (huecos 2.8 – 3.6)
"""
import math, os, sys
from PIL import Image, ImageDraw, ImageFont

WMIN = (-30.0, -22.0); WMAX = (30.0, 46.0)
F1 = 8.6; F2 = 26.6
SINGLE = 2.45; DOUBLE = 3.7

# ---------------------------------------------------------------- ramas (tablones de corteza)
# nombre, cx, cy, w, h, piso
DECKS = [
    # piso 1 — oeste
    ("Rama A (liana oeste)", -12.0, 12.0, 3.6, 2.8, 1),
    ("Rama B", -17.4, 12.0, 3.0, 2.8, 1),
    ("Rama C", -17.4, 18.0, 3.4, 3.2, 1),
    ("Rama D (manzana)", -23.0, 18.0, 3.0, 3.0, 1),
    ("Rama M", -6.6, 18.0, 2.4, 2.4, 1),
    # piso 1 — centro
    ("Tronco central", 0.0, 18.0, 6.4, 4.0, 1),
    # piso 1 — este
    ("Rama F (liana este)", 12.0, 12.0, 3.6, 2.8, 1),
    ("Rama G", 12.0, 16.9, 3.0, 2.6, 1),
    ("Rama H", 18.0, 16.9, 3.0, 2.6, 1),
    ("Rama I", 18.0, 22.0, 3.0, 3.0, 1),
    ("Rama J (manzana)", 23.1, 22.0, 2.6, 2.6, 1),
    # piso 2 — ramas altas (huecos de doble brinco)
    ("Rama alta K (llegada)", 0.0, 28.4, 4.0, 3.0, 2),
    ("Rama alta L", 0.0, 34.0, 3.0, 2.6, 2),
    ("Rama alta R (corazón)", -5.5, 36.5, 2.2, 2.2, 2),
    ("Rama alta N", 6.2, 38.0, 3.0, 2.6, 2),
    ("La copa más alta", 0.0, 42.4, 4.0, 3.0, 2),
]
# nombre, cx, cy, w, h, horizontal, piso
BRIDGES = [
    ("Puente de lianas B-C", -17.4, 14.9, 1.2, 3.2, False, 1),
    ("Puente de lianas C-M", -11.6, 18.0, 8.4, 1.2, True, 1),
    ("Puente de lianas G-H", 15.0, 16.9, 3.4, 1.2, True, 1),
    ("Puente de lianas centro-G", 6.85, 17.1, 7.3, 1.2, True, 1),
]
# lianas: nombre, x, yBottom, yTop, piso de abajo
LIANAS = [
    ("Liana oeste", -12.0, 5.6, 10.6, 0),
    ("Liana este", 12.0, 5.6, 10.6, 0),
    ("Liana del tronco central", 0.0, 19.8, 27.4, 1),
]

# ---------------------------------------------------------------- suelo
# paredes con collider: nombre, cx, cy, w, h, visual ("trees" | "root_h" | "root_v" | "none")
def rect(x0, y0, x1, y1): return ((x0 + x1) / 2, (y0 + y1) / 2, x1 - x0, y1 - y0)

WALLS = []
def wall(name, x0, y0, x1, y1, vis):
    cx, cy, w, h = rect(x0, y0, x1, y1); WALLS.append((name, cx, cy, w, h, vis))

# Borde del claro de la madriguera: la zanja es la única salida
wall("Bosque cerrado (oeste de la zanja)", -30, -12.6, -2.4, -11.8, "trees")
wall("Bosque cerrado (este de la zanja)", 2.4, -12.6, 30, -11.8, "trees")
# Pasillo de los agujeros (oeste, de sur a norte)
wall("Raíces del pasillo (oeste)", -21.4, -9.0, -20.6, 6.0, "root_v")
wall("Raíces del pasillo (este)", -17.4, -9.0, -16.6, 6.0, "root_v")
# Laberinto de raíces (este)
wall("Raíz del laberinto (abajo)", 13.0, -8.2, 27.0, -7.4, "root_h")
wall("Raíz del laberinto (D-C)", 13.0, -5.2, 24.6, -4.4, "root_h")
wall("Raíz del laberinto (C-B)", 15.0, -2.2, 26.2, -1.4, "root_h")
wall("Raíz del laberinto (B-A)", 13.0, 0.8, 24.6, 1.6, "root_h")
wall("Raíz del laberinto (arriba)", 13.0, 3.8, 27.0, 4.6, "root_h")
wall("Raíz del laberinto (este)", 26.2, -8.2, 27.0, 4.6, "root_v")
wall("Raíz del laberinto (oeste)", 12.2, -5.2, 13.0, 1.6, "root_v")

# agujeros: nombre, cx, cy, w, h, cuesta vida
PITS = [
    ("Zanja de práctica", 0.0, -11.2, 4.8, 3.0, False),
    ("Agujero del pasillo 1", -19.0, -6.0, 3.2, 1.8, True),
    ("Agujero del pasillo 2", -19.0, -2.4, 3.2, 2.3, True),
    ("Agujero del pasillo 3", -19.0, 2.9, 3.2, 1.8, True),
    ("Agujero del laberinto", 17.5, -0.3, 1.8, 2.2, True),
]
# obstáculos bajos (se brincan): sprite, x, y, w, h
LOWS = [
    ("prop_root", 20.0, -3.3, 0.7, 2.2),   # raíz atravesada en el pasillo C (vertical)
    ("prop_log", -6.5, -6.2, 2.0, 0.5),
    ("prop_log", 7.5, -6.6, 2.0, 0.5),
]
APPLES = [(-19.0, 0.35), (21.0, -0.3), (-23.0, 18.3), (23.1, 22.2), (0.0, 42.8)]
HEART = (-5.5, 36.7)
SNAKE_HOLES = [(5.5, 6.0), (7.0, -1.5), (-8.0, -0.5), (-5.5, 6.2), (9.5, -10.2)]  # 0 = inicio
HIDES = [(-3.5, -3.0), (3.2, 1.0), (-10.8, 3.0), (10.6, 2.8), (2.6, -8.0), (-1.8, 4.6), (15.0, -10.0), (-14.5, -7.2), (-24.0, 3.5)]
HOME = (0.0, -17.0); SPAWN = (0.0, -18.7)
PATHS = [
    [(0, -14.6), (0, -12.9)],
    [(0, -9.4), (0, -5.0)],
    [(-1.5, -5.4), (-8, -7.2), (-14, -8.8), (-19, -10.2)],
    [(1.5, -5.4), (7, -5.8), (12.4, -6.3)],
    [(-1.0, -3.6), (-6, 1.0), (-11.2, 4.8)],
    [(1.0, -3.6), (6, 1.0), (11.2, 4.8)],
    [(-19, 6.6), (-15.5, 6.8), (-12.6, 5.6)],
    [(12.4, 2.7), (12.0, 4.8)],
]


# ================================================================ revisión
def gap(a, b):
    ax0, ay0, ax1, ay1 = a[1] - a[3] / 2, a[2] - a[4] / 2, a[1] + a[3] / 2, a[2] + a[4] / 2
    bx0, by0, bx1, by1 = b[1] - b[3] / 2, b[2] - b[4] / 2, b[1] + b[3] / 2, b[2] + b[4] / 2
    dx = max(0, max(ax0, bx0) - min(ax1, bx1)); dy = max(0, max(ay0, by0) - min(ay1, by1))
    return math.hypot(dx, dy)

def check():
    surf = [(d[0], d[1], d[2], d[3], d[4], d[5]) for d in DECKS] + [(b[0], b[1], b[2], b[3], b[4], b[6]) for b in BRIDGES]
    for (nm, x, y0, y1, f) in LIANAS:
        surf.append((nm, x, (y0 + y1) / 2, 1.6, y1 - y0, f))
    ok = True
    print("Huecos entre superficies del mismo piso (o liana):")
    edges = {s[0]: set() for s in surf}
    for i in range(len(surf)):
        for j in range(i + 1, len(surf)):
            a, b = surf[i], surf[j]
            g = gap(a, b)
            if g > DOUBLE + 0.5: continue
            kind = "camina" if g <= 0.05 else "brinco" if g <= SINGLE else "DOBLE" if g <= DOUBLE else "LEJOS"
            if kind != "LEJOS":
                edges[a[0]].add(b[0]); edges[b[0]].add(a[0])
            if g > 0.05:
                print(f"  {a[0]:28s} → {b[0]:28s} {g:4.2f}  {kind}")
    # alcanzable desde la liana oeste
    seen = set(); stack = ["Liana oeste", "Liana este"]
    while stack:
        s = stack.pop()
        if s in seen: continue
        seen.add(s); stack += list(edges[s])
    miss = [s[0] for s in surf if s[0] not in seen]
    if miss: ok = False; print("NO alcanzable:", miss)
    for (ax, ay) in APPLES[2:] + [HEART]:
        on = [s[0] for s in surf if abs(ax - s[1]) <= s[3] / 2 - 0.3 and abs(ay - s[2]) <= s[4] / 2 - 0.3]
        print(f"  manzana/corazón ({ax},{ay}) sobre: {on}")
        if not on: ok = False
    return ok


# ================================================================ C#
def cs():
    f = lambda v: f"{v:.2f}f"
    L = []
    L.append("// <auto-generated> Generado por layout_level2.py: no editar a mano. </auto-generated>")
    L.append("using UnityEngine;\n\nnamespace Raranes.EditorTools\n{\n    public static partial class SceneFactory\n    {")
    L.append(f"        const float L2Floor1Y = {f(F1)}, L2Floor2Y = {f(F2)};")
    L.append(f"        static readonly Vector2 L2WorldMin = new Vector2({f(WMIN[0])}, {f(WMIN[1])});")
    L.append(f"        static readonly Vector2 L2WorldMax = new Vector2({f(WMAX[0])}, {f(WMAX[1])});")
    L.append(f"        static readonly Vector2 L2Home = new Vector2({f(HOME[0])}, {f(HOME[1])});")
    L.append(f"        static readonly Vector2 L2Spawn = new Vector2({f(SPAWN[0])}, {f(SPAWN[1])});")
    def struct_list(name, typ, rows, fmt):
        L.append(f"        static readonly {typ}[] {name} =\n        {{")
        for r in rows: L.append("            " + fmt(r) + ",")
        L.append("        };")
    struct_list("L2Decks", "L2Rect", DECKS, lambda d: f'new L2Rect("{d[0]}", {f(d[1])}, {f(d[2])}, {f(d[3])}, {f(d[4])}, {d[5]})')
    struct_list("L2Bridges", "L2Rect", BRIDGES, lambda d: f'new L2Rect("{d[0]}", {f(d[1])}, {f(d[2])}, {f(d[3])}, {f(d[4])}, {d[6]}, {"true" if d[5] else "false"})')
    struct_list("L2Walls", "L2Rect", WALLS, lambda d: f'new L2Rect("{d[0]}", {f(d[1])}, {f(d[2])}, {f(d[3])}, {f(d[4])}, 0, false, "{d[5]}")')
    struct_list("L2Pits", "L2Rect", PITS, lambda d: f'new L2Rect("{d[0]}", {f(d[1])}, {f(d[2])}, {f(d[3])}, {f(d[4])}, 0, {"true" if d[5] else "false"})')
    struct_list("L2Lows", "L2Rect", LOWS, lambda d: f'new L2Rect("{d[0]}", {f(d[1])}, {f(d[2])}, {f(d[3])}, {f(d[4])}, 0)')
    struct_list("L2Lianas", "L2Rect", LIANAS, lambda d: f'new L2Rect("{d[0]}", {f(d[1])}, {f((d[2] + d[3]) / 2)}, 1.30f, {f(d[3] - d[2])}, {d[4]})')
    def v2list(name, pts):
        L.append(f"        static readonly Vector2[] {name} =\n        {{")
        L.append("            " + ", ".join(f"new Vector2({f(x)}, {f(y)})" for x, y in pts))
        L.append("        };")
    v2list("L2Apples", APPLES)
    L.append(f"        static readonly Vector2 L2Heart = new Vector2({f(HEART[0])}, {f(HEART[1])});")
    v2list("L2SnakeHoles", SNAKE_HOLES)
    v2list("L2Hides", HIDES)
    L.append("        static readonly Vector2[][] L2Paths =\n        {")
    for p in PATHS:
        L.append("            new[] { " + ", ".join(f"new Vector2({f(x)}, {f(y)})" for x, y in p) + " },")
    L.append("        };")
    L.append("""
        struct L2Rect
        {
            public string name; public Vector2 c, size; public int floor; public bool flag; public string vis;
            public L2Rect(string n, float x, float y, float w, float h, int f, bool flag = false, string vis = "")
            { name = n; c = new Vector2(x, y); size = new Vector2(w, h); floor = f; this.flag = flag; this.vis = vis; }
            public Vector2 Min => c - size * 0.5f;
            public Vector2 Max => c + size * 0.5f;
        }
    }
}""")
    return "\n".join(L) + "\n"


# ================================================================ vista previa
def preview(path):
    S = 22
    W = int((WMAX[0] - WMIN[0]) * S); H = int((WMAX[1] - WMIN[1]) * S)
    im = Image.new('RGB', (W, H), (44, 78, 50)); d = ImageDraw.Draw(im)
    P = lambda x, y: ((x - WMIN[0]) * S, (WMAX[1] - y) * S)
    def R(cx, cy, w, h, **kw):
        a = P(cx - w / 2, cy + h / 2); b = P(cx + w / 2, cy - h / 2); d.rectangle([a, b], **kw)
    R(0, (F1 + F2) / 2, 60, F2 - F1, fill=(24, 54, 36))
    R(0, (F2 + WMAX[1]) / 2, 60, WMAX[1] - F2, fill=(14, 34, 28))
    for p in PATHS:
        d.line([P(*q) for q in p], fill=(120, 96, 64), width=int(1.4 * S))
    for w in WALLS: R(*w[1:5], fill=(110, 74, 48) if w[5].startswith("root") else (20, 40, 26))
    for p in PITS: R(*p[1:5], fill=(10, 6, 6), outline=(200, 60, 60) if p[5] else (200, 200, 60), width=2)
    for l in LOWS: R(*l[1:5], fill=(160, 120, 80))
    for b in BRIDGES: R(*b[1:5], fill=(150, 110, 70))
    for dk in DECKS: R(*dk[1:5], fill=(118, 80, 50) if dk[5] == 1 else (150, 104, 66), outline=(40, 30, 20), width=2)
    for (nm, x, y0, y1, fl) in LIANAS: R(x, (y0 + y1) / 2, 1.3, y1 - y0, fill=(60, 150, 60))
    for (x, y) in SNAKE_HOLES: d.ellipse([P(x - .8, y + .5), P(x + .8, y - .5)], fill=(90, 60, 40), outline=(230, 200, 60), width=2)
    for (x, y) in HIDES: d.ellipse([P(x - .7, y + .5), P(x + .7, y - .5)], fill=(60, 130, 60))
    for (x, y) in APPLES: d.ellipse([P(x - .45, y + .45), P(x + .45, y - .45)], fill=(220, 40, 40), outline=(255, 255, 255), width=2)
    d.ellipse([P(HEART[0] - .45, HEART[1] + .45), P(HEART[0] + .45, HEART[1] - .45)], fill=(255, 120, 160))
    R(HOME[0], HOME[1] + 1, 4, 2.6, fill=(170, 130, 90))
    d.ellipse([P(SPAWN[0] - .4, SPAWN[1] + .4), P(SPAWN[0] + .4, SPAWN[1] - .4)], fill=(255, 255, 255))
    for y in (F1, F2): d.line([P(WMIN[0], y), P(WMAX[0], y)], fill=(200, 200, 200), width=1)
    for gx in range(-30, 31, 5): d.text(P(gx, WMIN[1] + 0.8), str(gx), fill=(230, 230, 230))
    for gy in range(-20, 46, 5): d.text(P(WMIN[0] + 0.3, gy), str(gy), fill=(230, 230, 230))
    im.save(path); print("preview", path, im.size)


if __name__ == '__main__':
    ok = check()
    out = sys.argv[1] if len(sys.argv) > 1 else None
    if out:
        open(out, 'w', encoding='utf-8').write(cs()); print("escrito", out)
    preview('/tmp/level2_preview.png')
    print("OK" if ok else "HAY PROBLEMAS")
