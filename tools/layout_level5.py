"""Nivel 5 — La gran manzana: trazado (fuente única).
Genera Assets/Editor/SceneFactory.Level05.Layout.cs y revisa distancias de brinco.

Uso:  python tools/layout_level5.py Assets/Editor/SceneFactory.Level05.Layout.cs

Pisos: 0 = suelo (y < 12.6) · 1 = ramas del árbol dorado (12.6 – 32.6) · 2 = la copa dorada (y > 32.6)
Brinco simple: alcance ≈ 2.75 u (huecos ≤ 2.4) · Doble brinco: ≈ 4.5 u (huecos 2.8 – 3.6)

FASE 1 — subir (combina todo lo aprendido):
  madriguera de Nico → sendero de piedras (brincar) → campo de agujeros (Ssspencer sale de
  sus madrigueras) → lianas → ramas del árbol dorado (puentes, doble brinco, ❤) → liana del
  tronco → la copa dorada (doble brinco) → 🍏 LA GRAN MANZANA
FASE 2 — la huida: la rama se rompe, Nico cae al pie del árbol (lado este) y Ssspencer,
  en frenesí, lo persigue por EL CAMINO DE LAS ZARZAS: un pasillo estrecho en zigzag con
  agujeros y raíces, hasta la madriguera. La zarza que cierra el camino se abre en la fase 2.
"""
import math, sys

WMIN = (-26.0, -24.0); WMAX = (26.0, 55.0)
F1 = 12.6; F2 = 32.6
# Brincos cómodos y en línea recta (las esquinas en diagonal casi no se pueden atinar):
# brinco simple ≤ 2.0 u, doble brinco 2.2 – 2.7 u, y las dos superficies se traslapan ≥ 1.0 u
# en el otro eje. (Alcance real: brinco 2.75 u, doble brinco 3.6 u.)
SINGLE = 2.0; DOUBLE = 2.7; MIN_OVERLAP = 1.0

DECKS = [  # (nombre, x, y, w, h, piso)
    ("Rama oeste (liana)", -18.0, 16.0, 3.6, 2.8, 1),
    ("Rama W2", -18.0, 21.0, 3.0, 2.6, 1),            # ↑ doble brinco 2.6
    ("Rama central (liana)", 0.0, 16.0, 3.6, 2.8, 1),
    ("Rama C2", -1.9, 20.0, 2.6, 2.6, 1),             # ↑ brinco 1.3
    ("Tronco dorado", -8.0, 23.0, 6.0, 6.0, 1),       # ← brinco 1.8 desde C2
    ("Rama este", 6.4, 16.0, 3.0, 2.6, 1),
    ("Rama del corazón", 6.4, 21.1, 2.4, 2.4, 1),     # ↑ doble brinco 2.6
    ("Copa K (llegada)", -8.0, 34.9, 4.0, 3.0, 2),
    ("Copa L", -3.1, 34.9, 2.6, 2.6, 2),              # → brinco 1.6
    ("Copa M", -3.1, 40.1, 2.6, 2.6, 2),              # ↑ doble brinco 2.6
    ("Copa N", 2.1, 40.1, 2.6, 2.6, 2),               # → doble brinco 2.6
    ("Copa O", 2.1, 45.3, 2.6, 2.6, 2),               # ↑ doble brinco 2.6
    ("La rama de la Gran Manzana", 3.4, 50.2, 4.4, 3.6, 2),  # ↑ brinco 1.8
]
BRIDGES = [  # (nombre, x, y, w, h, horizontal, piso)
    ("Puente dorado W2-tronco", -13.75, 22.4, 5.5, 1.2, True, 1),
    ("Puente dorado centro-este", 3.35, 16.0, 3.1, 1.2, True, 1),
]
LIANAS = [  # (nombre, x, y0, y1, piso de abajo)
    ("Liana oeste", -18.0, 9.6, 14.6, 0),
    ("Liana central", 0.0, 9.6, 14.6, 0),
    ("Liana del tronco dorado", -8.0, 25.8, 33.4, 1),
]

def rect(x0, y0, x1, y1): return ((x0 + x1) / 2, (y0 + y1) / 2, x1 - x0, y1 - y0)

# ---------------------------------------------------------------- suelo, fase 1 (x < 6)
PITS = [  # (nombre, x, y, w, h, quita vida)
    ("Agujero A1", *rect(-25.0, -4.9, -16.6, -3.1), True),
    ("Agujero A2", *rect(-14.4, -4.9, -6.6, -3.1), True),
    ("Agujero A3", *rect(-4.4, -4.9, 6.0, -3.1), True),
    ("Agujero B1", *rect(-25.0, 0.0, -19.6, 2.0), True),
    ("Agujero B2", *rect(-17.4, 0.0, -8.6, 2.0), True),
    ("Agujero B3", *rect(-6.4, 0.0, 6.0, 2.0), True),
]
LOWS = [  # (sprite, x, y, w, h)
    ("prop_log", -2.0, -11.0, 2.0, 0.5),
    ("prop_log", 2.2, -8.4, 2.0, 0.5),
    ("prop_rock", -8.0, -9.4, 1.2, 0.5),
    ("prop_rock", -14.0, -12.0, 1.2, 0.5),
    ("prop_log", -20.0, -8.0, 2.0, 0.5),
    ("prop_log", -12.0, 6.0, 2.0, 0.5),
]
SNAKE_HOLES = [(-12.0, -1.0), (-2.0, -1.2), (-22.0, 5.8), (-6.0, 6.4), (0.0, -7.0), (-17.0, -8.0)]
HIDES = [(-5.0, -13.0), (-18.0, -11.0), (-10.0, -6.6), (-22.0, -1.0), (-14.0, 4.2), (-3.0, 4.0), (3.0, 7.0), (-24.0, 9.0)]
HOME = (0.0, -18.4); SPAWN = (0.0, -20.1)
HEART = (6.4, 21.3)
GREAT_APPLE = (3.4, 50.6)
PATHS = [
    [(0, -16.2), (0, -12.4), (-6, -10.4), (-12, -8.6), (-15.5, -6.0)],
    [(0, -12.4), (3, -9.6), (5, -6.0)],
    [(-15.5, -2.6), (-18.5, -1.2), (-18.5, 3.4), (-18, 8.4)],
    [(-5.5, -2.6), (-7.5, -1.2), (-7.5, 3.4), (-3, 6), (0, 8.4)],
]

# ---------------------------------------------------------------- la huida: el camino de las zarzas
# Zona de zarzas: x 6..26, y -24..12 (todo es zarza menos el camino). Celdas enteras (1 u).
HEDGE = (6, -24, 26, 12)
CORRIDOR = [  # RectInt (x, y, w, h)
    (16, 6, 7, 6),      # el pie del árbol: donde cae Nico
    (18, -3, 3, 12),    # S1 baja
    (9, -3, 12, 3),     # S2 al oeste
    (9, -11, 3, 8),     # S3 baja
    (9, -11, 15, 3),    # S4 al este
    (21, -17, 3, 9),    # S5 baja
    (6, -17, 18, 3),    # S6 al oeste, hasta la madriguera
]
ESCAPE_START = (19.5, 7.0)
SNAKE_FRENZY_HOLE = (19.5, 10.6)
FRENZY_PATH = [(19.5, 10.0), (19.5, -1.5), (10.5, -1.5), (10.5, -9.5), (22.5, -9.5), (22.5, -15.5), (6.5, -15.5), (1.5, -17.6)]
ESCAPE_PITS = [
    ("Agujero del camino 1", 19.5, 3.0, 3.0, 1.6, True),
    ("Agujero del camino 2", 10.5, -6.0, 3.0, 1.8, True),
    ("Agujero del camino 3", 19.0, -9.5, 1.8, 3.0, True),
    ("Agujero del camino 4", 22.5, -13.0, 3.0, 1.6, True),
]
ESCAPE_LOWS = [  # raíces atravesadas en los tramos horizontales (vertical: w < h)
    ("prop_root", 15.0, -1.5, 0.7, 3.0),
    ("prop_root", 14.5, -9.5, 0.7, 3.0),
    ("prop_root", 17.0, -15.5, 0.7, 3.0),
    ("prop_root", 11.0, -15.5, 0.7, 3.0),
]
GATE = (6.4, -15.5, 0.8, 3.0)   # zarza que cierra el camino hasta la fase 2


def gap(a, b):
    """Hueco en línea recta entre dos superficies; None si solo se tocan en diagonal o se traslapan poco."""
    ax0, ay0, ax1, ay1 = a[1] - a[3] / 2, a[2] - a[4] / 2, a[1] + a[3] / 2, a[2] + a[4] / 2
    bx0, by0, bx1, by1 = b[1] - b[3] / 2, b[2] - b[4] / 2, b[1] + b[3] / 2, b[2] + b[4] / 2
    dx = max(0, max(ax0, bx0) - min(ax1, bx1)); dy = max(0, max(ay0, by0) - min(ay1, by1))
    ox = min(ax1, bx1) - max(ax0, bx0); oy = min(ay1, by1) - max(ay0, by0)
    if dx > 0 and dy > 0: return None                       # solo en diagonal
    if dx > 0: return dx if oy >= MIN_OVERLAP else None     # brinco horizontal
    if dy > 0: return dy if ox >= MIN_OVERLAP else None     # brinco vertical
    return 0.0

def inside(p, r, m=0.0):
    return abs(p[0] - r[1]) <= r[3] / 2 - m and abs(p[1] - r[2]) <= r[4] / 2 - m

def in_corridor(p):
    return any(x <= p[0] <= x + w and y <= p[1] <= y + h for (x, y, w, h) in CORRIDOR)

def check():
    ok = True
    surf = [(d[0], d[1], d[2], d[3], d[4], d[5]) for d in DECKS] + [(b[0], b[1], b[2], b[3], b[4], b[6]) for b in BRIDGES]
    for (nm, x, y0, y1, f) in LIANAS:
        surf.append((nm, x, (y0 + y1) / 2, 1.6, y1 - y0, f))
    edges = {s[0]: set() for s in surf}
    print("Huecos entre superficies (o liana):")
    for i in range(len(surf)):
        for j in range(i + 1, len(surf)):
            a, b = surf[i], surf[j]
            g = gap(a, b)
            if g is None or g > DOUBLE + 1.0: continue
            kind = "camina" if g <= 0.05 else "brinco" if g <= SINGLE else "DOBLE" if g <= DOUBLE else "LEJOS"
            if kind != "LEJOS": edges[a[0]].add(b[0]); edges[b[0]].add(a[0])
            if g > 0.05:
                amb = "  <-- AMBIGUO" if SINGLE < g < 2.2 else ""
                print(f"  {a[0]:30s} → {b[0]:30s} {g:4.2f}  {kind}{amb}")
                if amb: ok = False
    seen = set(); stack = ["Liana oeste", "Liana central"]
    while stack:
        s = stack.pop()
        if s in seen: continue
        seen.add(s); stack += list(edges[s])
    miss = [s[0] for s in surf if s[0] not in seen]
    if miss: ok = False; print("NO alcanzable:", miss)
    for (label, p) in (("Gran Manzana", GREAT_APPLE), ("corazón", HEART)):
        on = [s[0] for s in surf if inside(p, s, 0.3)]
        print(f"  {label} {p} sobre: {on}")
        if not on: ok = False
    # el camino de las zarzas: puntos clave dentro del camino; trampas dentro del camino
    for label, p in [("inicio de la huida", ESCAPE_START), ("madriguera del frenesí", SNAKE_FRENZY_HOLE)] + [(f"punto {i}", q) for i, q in enumerate(FRENZY_PATH[:-1])]:
        if not in_corridor(p): print("  FUERA del camino:", label, p); ok = False
    for r in ESCAPE_PITS + ESCAPE_LOWS:
        if not in_corridor((r[1], r[2])): print("  trampa fuera del camino:", r[0]); ok = False
    if inside(ESCAPE_START, ("", *ESCAPE_PITS[0][1:5]), -0.8): print("  el inicio pisa un agujero"); ok = False
    # fase 1: nada en la zona de zarzas ni en agujeros
    for label, pts in (("madriguera", SNAKE_HOLES), ("escondite", HIDES)):
        for p in pts:
            if p[0] > HEDGE[0] - 0.8 and p[1] < HEDGE[3]: print(f"  {label} {p} en las zarzas"); ok = False
            for r in PITS:
                if inside(p, r, -0.6): print(f"  {label} {p} pisa {r[0]}"); ok = False
    L = sum(math.dist(FRENZY_PATH[i], FRENZY_PATH[i + 1]) for i in range(len(FRENZY_PATH) - 1))
    print(f"  largo del camino de las zarzas: {L:.1f} u (~{L / 5:.1f} s corriendo)")
    return ok


def cs():
    f = lambda v: f"{v:.2f}f"
    L = ["// <auto-generated> Generado por tools/layout_level5.py: no editar a mano. </auto-generated>",
         "using UnityEngine;\n\nnamespace Raranes.EditorTools\n{\n    public static partial class SceneFactory\n    {"]
    L.append(f"        const float L5Floor1Y = {f(F1)}, L5Floor2Y = {f(F2)};")
    for nm, v in (("L5WorldMin", WMIN), ("L5WorldMax", WMAX), ("L5Home", HOME), ("L5Spawn", SPAWN), ("L5Heart", HEART),
                  ("L5GreatApple", GREAT_APPLE), ("L5EscapeStart", ESCAPE_START), ("L5FrenzyHole", SNAKE_FRENZY_HOLE)):
        L.append(f"        static readonly Vector2 {nm} = new Vector2({f(v[0])}, {f(v[1])});")
    L.append(f"        static readonly RectInt L5HedgeRegion = new RectInt({HEDGE[0]}, {HEDGE[1]}, {HEDGE[2] - HEDGE[0]}, {HEDGE[3] - HEDGE[1]});")
    L.append("        static readonly RectInt[] L5Corridor =\n        {")
    for (x, y, w, h) in CORRIDOR: L.append(f"            new RectInt({x}, {y}, {w}, {h}),")
    L.append("        };")
    L.append(f'        static readonly L2Rect L5Gate = new L2Rect("Zarza que cierra el camino", {f(GATE[0])}, {f(GATE[1])}, {f(GATE[2])}, {f(GATE[3])}, 0);')
    def struct_list(name, rows, fmt):
        L.append(f"        static readonly L2Rect[] {name} =\n        {{")
        for r in rows: L.append("            " + fmt(r) + ",")
        L.append("        };")
    struct_list("L5Decks", DECKS, lambda d: f'new L2Rect("{d[0]}", {f(d[1])}, {f(d[2])}, {f(d[3])}, {f(d[4])}, {d[5]})')
    struct_list("L5Bridges", BRIDGES, lambda d: f'new L2Rect("{d[0]}", {f(d[1])}, {f(d[2])}, {f(d[3])}, {f(d[4])}, {d[6]}, {"true" if d[5] else "false"})')
    pitfmt = lambda d: f'new L2Rect("{d[0]}", {f(d[1])}, {f(d[2])}, {f(d[3])}, {f(d[4])}, 0, {"true" if d[5] else "false"})'
    struct_list("L5Pits", PITS, pitfmt)
    struct_list("L5EscapePits", ESCAPE_PITS, pitfmt)
    lowfmt = lambda d: f'new L2Rect("{d[0]}", {f(d[1])}, {f(d[2])}, {f(d[3])}, {f(d[4])}, 0)'
    struct_list("L5Lows", LOWS, lowfmt)
    struct_list("L5EscapeLows", ESCAPE_LOWS, lowfmt)
    struct_list("L5Lianas", LIANAS, lambda d: f'new L2Rect("{d[0]}", {f(d[1])}, {f((d[2] + d[3]) / 2)}, 1.30f, {f(d[3] - d[2])}, {d[4]})')
    def v2list(name, pts):
        L.append(f"        static readonly Vector2[] {name} =\n        {{")
        L.append("            " + ", ".join(f"new Vector2({f(x)}, {f(y)})" for x, y in pts))
        L.append("        };")
    v2list("L5SnakeHoles", SNAKE_HOLES)
    v2list("L5Hides", HIDES)
    v2list("L5FrenzyPath", FRENZY_PATH)
    L.append("        static readonly Vector2[][] L5Paths =\n        {")
    for p in PATHS: L.append("            new[] { " + ", ".join(f"new Vector2({f(x)}, {f(y)})" for x, y in p) + " },")
    L.append("        };\n    }\n}")
    return "\n".join(L) + "\n"


if __name__ == '__main__':
    ok = check()
    if len(sys.argv) > 1:
        open(sys.argv[1], 'w', encoding='utf-8').write(cs()); print("escrito", sys.argv[1])
    print("OK" if ok else "HAY PROBLEMAS")
