"""Nivel 4 — El territorio de Ssspencer: trazado (fuente única).
Genera Assets/Editor/SceneFactory.Level04.Layout.cs y revisa distancias de brinco.
Si Pillow está instalado, también dibuja una vista previa (argumento opcional 2).

Uso:  python tools/layout_level4.py Assets/Editor/SceneFactory.Level04.Layout.cs [preview.png]

Pisos: 0 = suelo (y < 16.6) · 1 = la guarida: salientes de roca (y > 16.6)
Brinco simple: alcance ≈ 2.75 u (huecos ≤ 2.4) · Doble brinco: ≈ 4.5 u (huecos 2.8 – 3.6)

Recorrido:
  madriguera de Nico → campo de huellas (🍎 círculo de piedras)
  → LA GRIETA: dos puentes de piedra (Ssspencer se enrosca en ellos) o el paso angosto (doble brinco)
     o la cueva de las mudas (atajo oscuro por debajo de la grieta, 🍎🍎 y ❤)
  → territorio: 🍎 rincón oeste · 🍎 nido de mudas (este)
  → MURALLA DE ROCAS con dos pasos estrechos (Ssspencer también los bloquea) → 🍎 franja de lianas
  → la guarida (salientes): 🍎 saliente oeste · 🍎 la cima, desde donde se ve el gran árbol dorado

Ssspencer recorre SIEMPRE el mismo ciclo: puente oeste → paso oeste → paso este → puente este → …
(sale de la madriguera que está junto a cada uno). Observarlo es la clave del nivel.
"""
import math, sys

WMIN = (-30.0, -24.0); WMAX = (30.0, 46.0)
F1 = 16.6
SINGLE = 2.45; DOUBLE = 3.7

# --------------------------------------------------------------------------- la guarida (piso 1)
DECKS = [
    ("Saliente oeste (liana)", -18.0, 20.0, 3.6, 2.8, 1),
    ("Saliente W2", -23.2, 20.0, 3.0, 2.8, 1),
    ("Saliente de la manzana (oeste)", -23.2, 26.0, 3.2, 3.0, 1),
    ("Saliente este (liana)", 18.0, 20.0, 3.6, 2.8, 1),
    ("Saliente E2", 18.0, 25.6, 3.0, 2.6, 1),
    ("Roca C1", 10.4, 25.6, 3.0, 2.6, 1),
    ("Roca C2", 10.4, 31.4, 3.0, 2.6, 1),
    ("Roca C3", 4.4, 31.4, 2.6, 2.6, 1),
    ("Roca C4", 4.4, 36.0, 2.4, 2.4, 1),
    ("La cima de la guarida", 0.0, 39.0, 4.6, 3.4, 1),
]
BRIDGES = [  # (nombre, x, y, w, h, horizontal, piso)
    ("Puente colgante E2-C1", 14.2, 25.6, 4.6, 1.2, True, 1),
]
LIANAS = [  # (nombre, x, y0, y1, piso de abajo)
    ("Liana oeste", -18.0, 13.6, 18.6, 0),
    ("Liana este", 18.0, 13.6, 18.6, 0),
]

def rect(x0, y0, x1, y1): return ((x0 + x1) / 2, (y0 + y1) / 2, x1 - x0, y1 - y0)

# --------------------------------------------------------------------------- suelo
WALLS = []
def wall(name, x0, y0, x1, y1, vis):
    cx, cy, w, h = rect(x0, y0, x1, y1); WALLS.append((name, cx, cy, w, h, vis))

# Círculo de piedras (manzana 1): se entra brincando el tronco del lado norte
wall("Círculo de piedras (norte, oeste)", -13.0, -11.4, -11.0, -10.6, "rocks")
wall("Círculo de piedras (norte, este)", -9.0, -11.4, -7.0, -10.6, "rocks")
wall("Círculo de piedras (sur)", -13.0, -17.4, -7.0, -16.6, "rocks")
wall("Círculo de piedras (oeste)", -13.4, -17.4, -12.6, -10.6, "rocks")
wall("Círculo de piedras (este)", -7.4, -17.4, -6.6, -10.6, "rocks")
# Muralla de rocas con dos pasos estrechos (1.6 u)
wall("Muralla de rocas (oeste)", -30.0, 8.6, -6.8, 9.4, "spires")
wall("Muralla de rocas (centro)", -5.2, 8.6, 5.2, 9.4, "spires")
wall("Muralla de rocas (este)", 6.8, 8.6, 30.0, 9.4, "spires")

# La grieta: cruza todo el mapa. Huecos = puentes de piedra (x -16..-14 y 14..16)
RAVINE_Y = -5.0
PITS = [  # (nombre, x, y, w, h, quita vida)
    ("La grieta (oeste)", *rect(-30.0, RAVINE_Y - 2.6, -16.0, RAVINE_Y + 2.6), True),
    ("La grieta (centro-oeste)", *rect(-14.0, RAVINE_Y - 2.6, -4.0, RAVINE_Y + 2.6), True),
    ("La grieta: paso angosto", *rect(-4.0, RAVINE_Y - 1.6, 4.0, RAVINE_Y + 1.6), True),
    ("La grieta (centro-este)", *rect(4.0, RAVINE_Y - 2.6, 14.0, RAVINE_Y + 2.6), True),
    ("La grieta (este)", *rect(16.0, RAVINE_Y - 2.6, 30.0, RAVINE_Y + 2.6), True),
]
STONE_BRIDGES = [  # puentes de piedra sobre la grieta (suelo)
    ("Puente de piedra (oeste)", -15.0, RAVINE_Y, 2.0, 5.6),
    ("Puente de piedra (este)", 15.0, RAVINE_Y, 2.0, 5.6),
]
LOWS = [  # obstáculos bajos para brincar
    ("prop_log", -10.0, -11.0, 2.0, 0.5),     # tapa la entrada del círculo de piedras
    ("prop_log", -21.0, 1.4, 2.0, 0.5),       # rincón oeste
    ("prop_log", 0.0, 11.0, 2.0, 0.5),        # franja de lianas
    ("prop_rock", 20.0, 3.4, 1.2, 0.5),       # nido de mudas
    ("prop_rock", 6.0, -12.0, 1.2, 0.5),
]
APPLES = [  # 6 en el bosque (las otras 2 están en la cueva)
    (-10.0, -14.0),   # círculo de piedras
    (-24.0, 3.0),     # rincón oeste
    (20.0, 5.6),      # nido de mudas
    (0.0, 12.8),      # franja de lianas, entre los dos pasos
    (-23.2, 26.2),    # saliente oeste
    (0.0, 39.4),      # la cima de la guarida
]
# Madrigueras de Ssspencer EN ORDEN DEL CICLO y el lugar que bloquea al salir de cada una
SNAKE_HOLES = [(-16.4, 0.4), (-9.6, 5.2), (9.6, 5.2), (16.4, 0.4)]
BLOCK_SPOTS = [(-15.0, RAVINE_Y), (-6.0, 9.0), (6.0, 9.0), (15.0, RAVINE_Y)]
HIDES = [(-20.0, 0.2), (-26.0, 6.6), (-3.2, 2.0), (3.2, 2.0), (24.6, 7.2), (12.6, 1.4),
         (-12.2, 12.4), (12.2, 12.4), (-4.0, -9.6), (4.2, -14.6)]
CAVE_IN = (-24.0, -12.0)    # entrada de la cueva (al sur de la grieta)
CAVE_OUT = (26.5, 0.6)      # salida (al norte de la grieta)
HOME = (0.0, -18.2); SPAWN = (0.0, -19.9)
PATHS = [
    [(0, -16.4), (0, -9.0), (0, -7.0)],
    [(-1.2, -9.2), (-8, -9.4), (-15, -8.4)],
    [(1.2, -9.2), (8, -9.4), (15, -8.4)],
    [(-15, -8.4), (-20, -10.4), (-24, -11.0)],
    [(-15, -1.8), (-15, 1.6), (-10.5, 4.4), (-6.0, 7.6)],
    [(15, -1.8), (15, 1.6), (10.5, 4.4), (6.0, 7.6)],
    [(-6.0, 10.4), (-12, 12.2), (-18, 13.2)],
    [(6.0, 10.4), (12, 12.2), (18, 13.2)],
    [(0, -2.8), (0, 2.6)],
    [(18, 2.0), (24, 1.2)],
]


def gap(a, b):
    ax0, ay0, ax1, ay1 = a[1] - a[3] / 2, a[2] - a[4] / 2, a[1] + a[3] / 2, a[2] + a[4] / 2
    bx0, by0, bx1, by1 = b[1] - b[3] / 2, b[2] - b[4] / 2, b[1] + b[3] / 2, b[2] + b[4] / 2
    dx = max(0, max(ax0, bx0) - min(ax1, bx1)); dy = max(0, max(ay0, by0) - min(ay1, by1))
    return math.hypot(dx, dy)


def inside(p, r, m=0.0):
    return abs(p[0] - r[1]) <= r[3] / 2 - m and abs(p[1] - r[2]) <= r[4] / 2 - m


def check():
    ok = True
    surf = [(d[0], d[1], d[2], d[3], d[4], d[5]) for d in DECKS] + [(b[0], b[1], b[2], b[3], b[4], b[6]) for b in BRIDGES]
    for (nm, x, y0, y1, f) in LIANAS:
        surf.append((nm, x, (y0 + y1) / 2, 1.6, y1 - y0, f))
    print("Huecos entre salientes (o liana):")
    edges = {s[0]: set() for s in surf}
    for i in range(len(surf)):
        for j in range(i + 1, len(surf)):
            a, b = surf[i], surf[j]
            g = gap(a, b)
            if g > DOUBLE + 0.5: continue
            kind = "camina" if g <= 0.05 else "brinco" if g <= SINGLE else "DOBLE" if g <= DOUBLE else "LEJOS"
            if kind != "LEJOS":
                edges[a[0]].add(b[0]); edges[b[0]].add(a[0])
            if 0.05 < g:
                amb = "  <-- AMBIGUO (entre brinco y doble)" if SINGLE < g < 2.8 else ""
                print(f"  {a[0]:32s} → {b[0]:32s} {g:4.2f}  {kind}{amb}")
                if amb: ok = False
    seen = set(); stack = ["Liana oeste", "Liana este"]
    while stack:
        s = stack.pop()
        if s in seen: continue
        seen.add(s); stack += list(edges[s])
    miss = [s[0] for s in surf if s[0] not in seen]
    if miss: ok = False; print("NO alcanzable:", miss)
    for (ax, ay) in APPLES:
        if ay < F1: continue
        on = [s[0] for s in surf if inside((ax, ay), s, 0.3)]
        print(f"  manzana ({ax},{ay}) sobre: {on}")
        if not on: ok = False
    # En el suelo: manzanas, escondites y madrigueras fuera de agujeros y paredes
    for (label, pts) in (("manzana", [a for a in APPLES if a[1] < F1]), ("escondite", HIDES), ("madriguera", SNAKE_HOLES)):
        for p in pts:
            for r in PITS + [(w[0], w[1], w[2], w[3], w[4]) for w in WALLS]:
                if inside(p, r, -0.6):
                    print(f"  {label} {p} pisa {r[0]}"); ok = False
    # Los puentes de piedra cubren el hueco de la grieta
    for b in STONE_BRIDGES:
        for p in PITS:
            if gap(b, p) > 0.01: continue
            ov = min(b[1] + b[3] / 2, p[1] + p[3] / 2) - max(b[1] - b[3] / 2, p[1] - p[3] / 2)
            if ov > 0.01: print(f"  {b[0]} se encima con {p[0]}"); ok = False
    # Cada lugar que bloquea queda cerca de su madriguera (dentro del territorio)
    for h, s in zip(SNAKE_HOLES, BLOCK_SPOTS):
        d = math.dist(h, s)
        print(f"  madriguera {h} → bloquea {s}: {d:.1f} u")
        if d > 6.5: ok = False
    return ok


def cs():
    f = lambda v: f"{v:.2f}f"
    L = []
    L.append("// <auto-generated> Generado por tools/layout_level4.py: no editar a mano. </auto-generated>")
    L.append("using UnityEngine;\n\nnamespace Raranes.EditorTools\n{\n    public static partial class SceneFactory\n    {")
    L.append(f"        const float L4Floor1Y = {f(F1)}, L4RavineY = {f(RAVINE_Y)};")
    for nm, v in (("L4WorldMin", WMIN), ("L4WorldMax", WMAX), ("L4Home", HOME), ("L4Spawn", SPAWN), ("L4CaveIn", CAVE_IN), ("L4CaveOut", CAVE_OUT)):
        L.append(f"        static readonly Vector2 {nm} = new Vector2({f(v[0])}, {f(v[1])});")
    def struct_list(name, rows, fmt):
        L.append(f"        static readonly L2Rect[] {name} =\n        {{")
        for r in rows: L.append("            " + fmt(r) + ",")
        L.append("        };")
    struct_list("L4Decks", DECKS, lambda d: f'new L2Rect("{d[0]}", {f(d[1])}, {f(d[2])}, {f(d[3])}, {f(d[4])}, {d[5]})')
    struct_list("L4Bridges", BRIDGES, lambda d: f'new L2Rect("{d[0]}", {f(d[1])}, {f(d[2])}, {f(d[3])}, {f(d[4])}, {d[6]}, {"true" if d[5] else "false"})')
    struct_list("L4StoneBridges", STONE_BRIDGES, lambda d: f'new L2Rect("{d[0]}", {f(d[1])}, {f(d[2])}, {f(d[3])}, {f(d[4])}, 0)')
    struct_list("L4Walls", WALLS, lambda d: f'new L2Rect("{d[0]}", {f(d[1])}, {f(d[2])}, {f(d[3])}, {f(d[4])}, 0, false, "{d[5]}")')
    struct_list("L4Pits", PITS, lambda d: f'new L2Rect("{d[0]}", {f(d[1])}, {f(d[2])}, {f(d[3])}, {f(d[4])}, 0, {"true" if d[5] else "false"})')
    struct_list("L4Lows", LOWS, lambda d: f'new L2Rect("{d[0]}", {f(d[1])}, {f(d[2])}, {f(d[3])}, {f(d[4])}, 0)')
    struct_list("L4Lianas", LIANAS, lambda d: f'new L2Rect("{d[0]}", {f(d[1])}, {f((d[2] + d[3]) / 2)}, 1.30f, {f(d[3] - d[2])}, {d[4]})')
    def v2list(name, pts):
        L.append(f"        static readonly Vector2[] {name} =\n        {{")
        L.append("            " + ", ".join(f"new Vector2({f(x)}, {f(y)})" for x, y in pts))
        L.append("        };")
    v2list("L4Apples", APPLES)
    v2list("L4SnakeHoles", SNAKE_HOLES)
    v2list("L4BlockSpots", BLOCK_SPOTS)
    v2list("L4Hides", HIDES)
    L.append("        static readonly Vector2[][] L4Paths =\n        {")
    for p in PATHS:
        L.append("            new[] { " + ", ".join(f"new Vector2({f(x)}, {f(y)})" for x, y in p) + " },")
    L.append("        };\n    }\n}")
    return "\n".join(L) + "\n"


def preview(path):
    try:
        from PIL import Image, ImageDraw
    except ImportError:
        print("(sin Pillow: no se dibuja la vista previa)"); return
    S = 22
    W = int((WMAX[0] - WMIN[0]) * S); H = int((WMAX[1] - WMIN[1]) * S)
    im = Image.new('RGB', (W, H), (92, 78, 66)); d = ImageDraw.Draw(im)
    P = lambda x, y: ((x - WMIN[0]) * S, (WMAX[1] - y) * S)
    def R(cx, cy, w, h, **kw):
        a = P(cx - w / 2, cy + h / 2); b = P(cx + w / 2, cy - h / 2); d.rectangle([a, b], **kw)
    R(0, (F1 + WMAX[1]) / 2, 60, WMAX[1] - F1, fill=(40, 44, 60))
    for p in PATHS: d.line([P(*q) for q in p], fill=(140, 118, 90), width=int(1.4 * S))
    for w in WALLS: R(*w[1:5], fill=(120, 120, 130))
    for p in PITS: R(*p[1:5], fill=(10, 6, 6), outline=(200, 60, 60), width=2)
    for b in STONE_BRIDGES: R(*b[1:5], fill=(160, 160, 160))
    for l in LOWS: R(*l[1:5], fill=(160, 120, 80))
    for b in BRIDGES: R(*b[1:5], fill=(150, 110, 70))
    for dk in DECKS: R(*dk[1:5], fill=(130, 130, 140), outline=(40, 30, 20), width=2)
    for (nm, x, y0, y1, fl) in LIANAS: R(x, (y0 + y1) / 2, 1.3, y1 - y0, fill=(60, 150, 60))
    for (x, y) in SNAKE_HOLES: d.ellipse([P(x - .8, y + .5), P(x + .8, y - .5)], fill=(90, 60, 40), outline=(230, 200, 60), width=2)
    for (x, y) in BLOCK_SPOTS: d.ellipse([P(x - .6, y + .6), P(x + .6, y - .6)], outline=(255, 160, 40), width=3)
    for (x, y) in HIDES: d.ellipse([P(x - .7, y + .5), P(x + .7, y - .5)], fill=(60, 130, 60))
    for (x, y) in APPLES: d.ellipse([P(x - .45, y + .45), P(x + .45, y - .45)], fill=(220, 40, 40), outline=(255, 255, 255), width=2)
    for (x, y) in (CAVE_IN, CAVE_OUT): d.ellipse([P(x - .9, y + .7), P(x + .9, y - .7)], fill=(20, 20, 30), outline=(200, 200, 255), width=2)
    R(HOME[0], HOME[1] + 1, 4, 2.6, fill=(170, 130, 90))
    im.save(path); print("vista previa", path, im.size)


if __name__ == '__main__':
    ok = check()
    if len(sys.argv) > 1:
        open(sys.argv[1], 'w', encoding='utf-8').write(cs()); print("escrito", sys.argv[1])
    if len(sys.argv) > 2: preview(sys.argv[2])
    print("OK" if ok else "HAY PROBLEMAS")
