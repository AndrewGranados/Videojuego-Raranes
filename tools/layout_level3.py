"""Nivel 3 — El pantano: trazado (fuente única).
Genera Assets/Editor/SceneFactory.Level03.Layout.cs y revisa las distancias de brinco.

Uso:  python -X utf8 tools/layout_level3.py Assets/Editor/SceneFactory.Level03.Layout.cs

Un solo piso (suelo). El agua no se puede pisar: se cruza por nenúfares, islotes y troncos.
Brinco simple: alcance ≈ 2.75 u (huecos ≤ 2.4) · Doble brinco: huecos 2.8 – 3.6

  ORILLA NORTE   🍎 en el lodo (oeste) · 🍎 entre plantas (este) · huellas y mudas de Ssspencer
  ≈≈ EL CHARCO GRANDE ≈≈  oeste: nenúfares (uno viejo) · centro: isla de la planta (doble) · este: tronco roto
  LA CIÉNAGA     🍎 al fondo del pasillo de plantas carnívoras · 🍎 en el campo de lodo · tronco hueco → 🌑
  ≈≈ LA LAGUNA DE LOS NENÚFARES ≈≈  oeste: nenúfares firmes · centro: islote del sauce 🍎 (doble) · este: nenúfares viejos
  ORILLA SUR     lodo de práctica · MADRIGUERA DE NICO

  🌑 EL SAUCE HUNDIDO (oscuro, luciérnagas): estanque con nenúfares · 🍎 · ❤
"""
import math, sys

WMIN = (-28.0, -26.0); WMAX = (28.0, 34.0)
SINGLE = 2.45; DOUBLE = 3.7
PAD_R = 0.75

HOME = (0.0, -20.2); SPAWN = (0.0, -21.9)

def rect(x0, y0, x1, y1): return ((x0 + x1) / 2, (y0 + y1) / 2, x1 - x0, y1 - y0)

# ---------------------------------------------------------------- agua (rectángulos enteros: también son el tilemap)
WATER = [  # (nombre, x0, y0, x1, y1)
    ("La laguna de los nenúfares", -28, -13, 28, -5),
    ("El charco grande", -28, 10, 28, 19),
]
# Suelo firme dentro del agua (islotes y troncos): (nombre, x0, y0, x1, y1, tipo) tipo: island | log
FIRM = [
    ("Islote del sauce", -9, -10, -3, -8, "island"),
    ("Isla de la planta", -1, 13, 5, 16, "island"),
    ("Tronco roto (sur)", 17.4, 10.0, 18.6, 13.4, "log"),
    ("Tronco roto (norte)", 17.4, 15.6, 18.6, 19.0, "log"),
]
# Nenúfares: (nombre, x, y, viejo = se hunde)
def chain(x, y0, y1, n, prefix, old):
    g = ((y1 - y0) - n * 2 * PAD_R) / (n + 1)
    out, y = [], y0 + g + PAD_R
    for i in range(n):
        out.append((f"{prefix} {i + 1}", x, round(y, 2), old[i]))
        y += 2 * PAD_R + g
    return out
PADS = (chain(-18.0, -13, -5, 2, "Nenúfar oeste", [False, False]) +
        chain(16.0, -13, -5, 2, "Nenúfar viejo este", [True, True]) +
        chain(-20.0, 10, 19, 3, "Nenúfar del charco", [False, True, False]))
# Cruces (de la orilla sur a la norte), para revisar los huecos
CROSSINGS = [
    ("Laguna, oeste (nenúfares firmes)", -13, -5, ["Nenúfar oeste 1", "Nenúfar oeste 2"]),
    ("Laguna, centro (islote del sauce, doble brinco)", -13, -5, ["Islote del sauce"]),
    ("Laguna, este (nenúfares viejos)", -13, -5, ["Nenúfar viejo este 1", "Nenúfar viejo este 2"]),
    ("Charco, oeste (nenúfares)", 10, 19, ["Nenúfar del charco 1", "Nenúfar del charco 2", "Nenúfar del charco 3"]),
    ("Charco, centro (isla de la planta, doble brinco)", 10, 19, ["Isla de la planta"]),
    ("Charco, este (tronco roto)", 10, 19, ["Tronco roto (sur)", "Tronco roto (norte)"]),
]

# ---------------------------------------------------------------- lodo (rectángulos)
MUD = [
    ("Lodo de práctica", *rect(-4.5, -17.2, 4.5, -15.0)),
    ("El campo de lodo", *rect(5.0, -3.0, 19.0, 8.0)),
    ("Lodo de la orilla norte", *rect(-22.0, 22.0, -10.0, 29.0)),
]

# ---------------------------------------------------------------- el pasillo de plantas carnívoras
CORRIDOR = rect(-17.4, 1.5, -4.0, 4.5)             # interior
REED_WALLS = [  # (nombre, x, y, w, h)
    ("Juncos del pasillo (sur)", *rect(-18.0, 0.9, -4.0, 1.5)),
    ("Juncos del pasillo (norte)", *rect(-18.0, 4.5, -4.0, 5.1)),
    ("Juncos del pasillo (fondo)", *rect(-18.0, 1.5, -17.4, 4.5)),
]
PLANTS = [  # (x, y, desfase)  y = pie de la planta; la boca está 0.5 u arriba
    (-6.6, 1.9, 0.0), (-9.3, 3.5, 1.9), (-12.0, 1.9, 0.0), (-14.7, 3.5, 1.9),   # pasillo
    (-6.0, -16.6, 0.0),                                                        # práctica (orilla sur, junto al letrero)
    (2.0, 14.0, 1.0),                                                          # isla de la planta
    (14.0, 25.6, 0.0), (18.4, 27.8, 1.9),                                      # orilla norte, junto a la manzana
]

# ---------------------------------------------------------------- objetos
APPLES = [
    (-6.0, -9.0),     # islote del sauce
    (12.0, 2.5),      # campo de lodo
    (-16.2, 3.0),     # fondo del pasillo de plantas
    (-15.5, 25.5),    # lodo de la orilla norte
    (16.2, 26.8),     # entre plantas (orilla norte)
]
SNAKE_HOLES = [(-8.0, -3.6), (8.0, 5.6), (16.0, -1.2), (0.0, 8.4), (-6.0, 24.0), (8.0, 29.0), (21.5, 21.4)]
HIDES = [(-2.4, 7.0), (3.2, -2.4), (21.5, 4.0), (-10.0, 8.0), (-21.0, -1.0), (-2.0, 27.0), (10.0, 23.4), (-20.0, 31.0), (6.0, -19.0)]
LOWS = [("prop_log", -12.0, -2.6, 2.0, 0.5), ("prop_log", 2.0, 3.0, 2.0, 0.5), ("prop_rock", -24.0, 3.0, 1.2, 0.5),
        ("prop_rock", 4.0, 23.0, 1.2, 0.5), ("prop_log", -6.0, 30.0, 2.0, 0.5)]
HOLLOW_LOG = (-23.5, 7.0)             # entrada al sauce hundido
TRACKS_SPOT = (0.0, 30.5)             # huellas y mudas: el camino sigue hacia el territorio de Ssspencer
PATHS = [
    [(0.0, -18.0), (0.0, -14.4)],
    [(0.0, -14.4), (-18.0, -13.6)], [(0.0, -14.4), (16.0, -13.6)], [(0.0, -14.4), (-6.0, -13.6)],
    [(-18.0, -4.4), (-10.0, -3.0), (-2.0, -1.0), (0.0, 2.0), (-3.6, 3.0)],
    [(16.0, -4.4), (12.0, -2.0)], [(-6.0, -4.4), (-2.0, -1.0)],
    [(-18.0, -4.4), (-22.0, 2.0), (-23.5, 5.6)],
    [(0.0, 2.0), (1.0, 8.0), (2.0, 9.4)], [(-2.0, 6.0), (-20.0, 9.4)], [(1.0, 8.0), (18.0, 9.4)],
    [(-20.0, 19.6), (-16.0, 22.0)], [(2.0, 19.6), (0.0, 26.0), (0.0, 30.0)], [(18.0, 19.6), (16.0, 24.0)],
]

# ---------------------------------------------------------------- el sauce hundido (área oscura, lejos del mapa)
DARK_MIN = (-4.0, -92.0); DARK_MAX = (30.0, -72.0)
DARK_ROOMS = [  # RectInt (x, y, w, h)
    (0, -84, 6, 6),      # entrada (bajo el tronco hueco)
    (6, -80, 8, 3),      # túnel de raíces (sale a la orilla seca, al norte del estanque)
    (14, -86, 12, 11),   # el estanque
    (18, -90, 3, 4),     # rincón del corazón
]
DARK_WATER = [("El estanque oscuro", 14, -83, 26, -79)]
DARK_PADS = [("Nenúfar oscuro", 17.0, -81.0, False), ("Nenúfar oscuro viejo", 22.5, -81.0, True)]
DARK_ARRIVE = (3.0, -81.0)
DARK_EXIT = (1.5, -79.4)
DARK_APPLE = (23.0, -77.4)
DARK_HEART = (19.5, -88.6)


def pad_by(name):
    for p in PADS + DARK_PADS:
        if p[0] == name: return ("pad", p[1], p[2])
    for f in FIRM:
        if f[0] == name: return ("rect", f[1], f[2], f[3], f[4])
    raise KeyError(name)

def gap_y(prev_top, shape):
    """Hueco vertical entre una orilla/superficie que termina en prev_top y la siguiente forma."""
    bottom = shape[2] - PAD_R if shape[0] == "pad" else shape[2]
    return bottom - prev_top

def top_of(shape): return shape[2] + PAD_R if shape[0] == "pad" else shape[4]

def kind(g):
    return "brinco" if g <= SINGLE else "DOBLE" if 2.8 <= g <= 3.6 else "AMBIGUO" if g < 2.8 else "LEJOS"

def inside_rect(p, r, m=0.0):
    x0, y0, x1, y1 = r
    return x0 - m <= p[0] <= x1 + m and y0 - m <= p[1] <= y1 + m

def in_water(p):
    return any(inside_rect(p, w[1:5]) for w in WATER)

def on_firm(p):
    return any(inside_rect(p, f[1:5], -0.2) for f in FIRM)

def check():
    ok = True
    print("Cruces del agua (huecos):")
    for (label, y0, y1, steps) in CROSSINGS:
        top = y0
        parts = []
        for s in steps:
            sh = pad_by(s)
            g = gap_y(top, sh); k = kind(g); parts.append(f"{g:.2f} {k}")
            if k in ("AMBIGUO", "LEJOS"): ok = False
            top = top_of(sh)
        g = y1 - top; k = kind(g); parts.append(f"{g:.2f} {k}")
        if k in ("AMBIGUO", "LEJOS"): ok = False
        print(f"  {label:50s} " + " → ".join(parts))
    for p in PADS:
        if not in_water((p[1], p[2])): print("  nenúfar fuera del agua:", p[0]); ok = False
    print("Objetos que no deben estar en el agua (salvo islotes):")
    for label, pts in (("manzana", APPLES), ("madriguera", SNAKE_HOLES), ("escondite", HIDES),
                       ("planta", [(x, y) for x, y, _ in PLANTS]), ("tronco hueco", [HOLLOW_LOG]), ("casa", [HOME, SPAWN])):
        for p in pts:
            if in_water(p) and not on_firm(p): print(f"  {label} {p} EN EL AGUA"); ok = False
    for x, y, _ in PLANTS:
        if inside_rect((x, y), (CORRIDOR[0] - CORRIDOR[2] / 2, CORRIDOR[1] - CORRIDOR[3] / 2,
                                 CORRIDOR[0] + CORRIDOR[2] / 2, CORRIDOR[1] + CORRIDOR[3] / 2), 0.1):
            continue
        # las plantas fuera del pasillo no deben quedar a menos de 1.6 u del agua (el empujón no debe tirar a Nico)
        for w in WATER:
            if not inside_rect((x, y), w[1:5]) and inside_rect((x, y), w[1:5], 1.6) and not on_firm((x, y)):
                print(f"  planta ({x}, {y}) muy cerca del agua"); ok = False
    print(f"  manzanas: {len(APPLES)} afuera + 1 en el sauce hundido = {len(APPLES) + 1}")
    if len(APPLES) + 1 != 6: ok = False
    # área oscura
    def in_rooms(p): return any(x <= p[0] <= x + w and y <= p[1] <= y + h for (x, y, w, h) in DARK_ROOMS)
    for label, p in (("llegada", DARK_ARRIVE), ("salida", DARK_EXIT), ("manzana", DARK_APPLE), ("corazón", DARK_HEART)):
        if not in_rooms(p): print("  sauce hundido: fuera de los cuartos:", label, p); ok = False
    top = DARK_WATER[0][2]
    for nm, x, y, old in DARK_PADS:
        g1 = (y - PAD_R) - top; g2 = DARK_WATER[0][4] - (y + PAD_R)
        print(f"  {nm}: {g1:.2f} {kind(g1)} → {g2:.2f} {kind(g2)}")
        if kind(g1) not in ("brinco", "DOBLE") or kind(g2) not in ("brinco", "DOBLE"): ok = False
    return ok


def cs():
    f = lambda v: f"{v:.2f}f"
    L = ["// <auto-generated> Generado por tools/layout_level3.py: no editar a mano. </auto-generated>",
         "using UnityEngine;\n\nnamespace Raranes.EditorTools\n{\n    public static partial class SceneFactory\n    {"]
    L.append(f"        const float L3PadRadius = {f(PAD_R)};")
    for nm, v in (("L3WorldMin", WMIN), ("L3WorldMax", WMAX), ("L3Home", HOME), ("L3Spawn", SPAWN),
                  ("L3HollowLog", HOLLOW_LOG), ("L3TracksSpot", TRACKS_SPOT), ("L3DarkMin", DARK_MIN), ("L3DarkMax", DARK_MAX),
                  ("L3DarkArrive", DARK_ARRIVE), ("L3DarkExit", DARK_EXIT), ("L3DarkApple", DARK_APPLE), ("L3DarkHeart", DARK_HEART)):
        L.append(f"        static readonly Vector2 {nm} = new Vector2({f(v[0])}, {f(v[1])});")
    def rects(name, rows):
        L.append(f"        static readonly RectInt[] {name} =\n        {{")
        for r in rows: L.append(f"            new RectInt({r[0]}, {r[1]}, {r[2]}, {r[3]}),")
        L.append("        };")
    def struct_list(name, rows, fmt):
        L.append(f"        static readonly L2Rect[] {name} =\n        {{")
        for r in rows: L.append("            " + fmt(r) + ",")
        L.append("        };")
    wfmt = lambda w: f'new L2Rect("{w[0]}", {f((w[1] + w[3]) / 2)}, {f((w[2] + w[4]) / 2)}, {f(w[3] - w[1])}, {f(w[4] - w[2])}, 0)'
    struct_list("L3Water", WATER, wfmt)
    struct_list("L3DarkWater", DARK_WATER, wfmt)
    struct_list("L3Firm", FIRM, lambda w: f'new L2Rect("{w[0]}", {f((w[1] + w[3]) / 2)}, {f((w[2] + w[4]) / 2)}, {f(w[3] - w[1])}, {f(w[4] - w[2])}, 0, false, "{w[5]}")')
    padfmt = lambda p: f'new L2Rect("{p[0]}", {f(p[1])}, {f(p[2])}, {f(2 * PAD_R)}, {f(2 * PAD_R)}, 0, {"true" if p[3] else "false"})'
    struct_list("L3Pads", PADS, padfmt)
    struct_list("L3DarkPads", DARK_PADS, padfmt)
    struct_list("L3Mud", MUD, lambda m: f'new L2Rect("{m[0]}", {f(m[1])}, {f(m[2])}, {f(m[3])}, {f(m[4])}, 0)')
    struct_list("L3ReedWalls", REED_WALLS, lambda m: f'new L2Rect("{m[0]}", {f(m[1])}, {f(m[2])}, {f(m[3])}, {f(m[4])}, 0)')
    struct_list("L3Lows", LOWS, lambda d: f'new L2Rect("{d[0]}", {f(d[1])}, {f(d[2])}, {f(d[3])}, {f(d[4])}, 0)')
    L.append(f'        static readonly L2Rect L3Corridor = new L2Rect("Pasillo de las plantas", {f(CORRIDOR[0])}, {f(CORRIDOR[1])}, {f(CORRIDOR[2])}, {f(CORRIDOR[3])}, 0);')
    L.append("        static readonly Vector3[] L3Plants =\n        {")
    L.append("            " + ", ".join(f"new Vector3({f(x)}, {f(y)}, {f(ph)})" for x, y, ph in PLANTS))
    L.append("        };")
    def v2list(name, pts):
        L.append(f"        static readonly Vector2[] {name} =\n        {{")
        L.append("            " + ", ".join(f"new Vector2({f(x)}, {f(y)})" for x, y in pts))
        L.append("        };")
    v2list("L3Apples", APPLES)
    v2list("L3SnakeHoles", SNAKE_HOLES)
    v2list("L3Hides", HIDES)
    rects("L3DarkRooms", DARK_ROOMS)
    L.append("        static readonly Vector2[][] L3Paths =\n        {")
    for p in PATHS: L.append("            new[] { " + ", ".join(f"new Vector2({f(x)}, {f(y)})" for x, y in p) + " },")
    L.append("        };\n    }\n}")
    return "\n".join(L) + "\n"


if __name__ == '__main__':
    ok = check()
    if len(sys.argv) > 1:
        open(sys.argv[1], 'w', encoding='utf-8').write(cs()); print("escrito", sys.argv[1])
    print("OK" if ok else "HAY PROBLEMAS")
