# Diseño de niveles — Raranes: El último bocado

Este documento une la **historia y el flujo** del proyecto del equipo (menú → intro →
instrucciones → nivel → nivel completado / game over) con el **mundo abierto en vista
superior** (estilo Zelda) y los sprites mejorados de Nico, Ssspencer y Raranes.

## Idea que conecta los 5 niveles

Cada nivel es **un día**. Nico sale del refugio, consigue comida y regresa antes de
que anochezca. Raranes mejora un poco cada día, pero las manzanas cercanas se acaban,
así que Nico tiene que ir **cada vez más lejos y más profundo** en el bosque, y cada
vez más cerca de la guarida de Ssspencer.

El escenario cambia en tres ejes a la vez, para que el jugador *sienta* el avance:

| Eje | Nivel 1 | Nivel 2 | Nivel 3 | Nivel 4 | Nivel 5 |
| --- | --- | --- | --- | --- | --- |
| **Lugar** | Pequeño bosque alrededor del refugio | Bosque profundo, más allá de las copas | Pantano | Territorio (guarida) de Ssspencer | Claro de la Gran Manzana |
| **Hora del día** | Mañana → tarde dorada | Tarde nublada | Atardecer violeta con niebla | Anochecer | Atardecer rojo → escape de noche |
| **Paleta** | Verdes claros, flores | Verdes oscuros, troncos gruesos | Verde musgo, violeta, agua turbia | Tierra, gris roca, mudas de piel | Dorado / rojo alarma |
| **Manzanas** | 3 | 5 | 6 | 8 | La Gran Manzana + regreso |
| **Ssspencer** | Solo en la zona de su árbol, lento | Más rápido; aparece desde varios puntos | Acecha desde el agua y el lodo | Patrulla, persigue y bloquea caminos | En frenesí: persigue por todo el mapa |
| **Dificultad** | ⭐ | ⭐⭐ | ⭐⭐⭐ | ⭐⭐⭐⭐ | ⭐⭐⭐⭐⭐ |

## Mecánicas que se enseñan y se reutilizan

Cada nivel enseña algo y los siguientes lo combinan. Nada aparece "de la nada".

| Mecánica | Se aprende en | Se reutiliza en |
| --- | --- | --- |
| Moverse en 8 direcciones | 1 (prado) | Todos |
| **Brincar** sobre troncos y piedras | 1 (prado) | Todos |
| Brincar huecos en altura (copas) | 1 (copas) | 2 (plataformas y agujeros), 5 |
| Esconderse en arbustos | 1 (árbol de Ssspencer) | 2, 4, 5 |
| Trepar lianas entre pisos | 2 | 4, 5 |
| Zonas oscuras con luciérnagas | 1 (madriguera secreta) | 3 (pantano con niebla), 4 (cuevas) |
| Atajos que forman circuitos | 1 (madriguera) | 2, 4, 5 |
| Ssspencer aparece desde varios lugares | 2 | 4, 5 |
| Agua, lodo y zonas que ralentizan | 3 | 5 |
| Observar patrones y caminos bloqueados | 4 | 5 |
| **Doble brinco** | 2 (se desbloquea al final del Nivel 1 en la historia) | 3, 4, 5 |

## Nivel 1 — El pequeño bosque (implementado)

**Historia.** Raranes está enferma. Nico sale por primera vez a buscar comida y promete
volver antes de que anochezca. La zona es relativamente segura: Ssspencer solo ronda
su árbol.

**Mapa (vista superior, mundo abierto).** El refugio queda al centro y desde ahí se
puede ir a cualquier lado. Las 3 manzanas están en 3 direcciones distintas y se
recogen en el orden que el jugador quiera.

```
                 ┌──────────── COPAS DE LOS ÁRBOLES ────────────┐
                 │  tablones y puentes entre las copas (brincar  │
                 │  huecos)          🍎 manzana 2                │
                 └──rampa NO─────────────────────────rampa NE────┘
                      │                                   │
   PRADO (oeste) ─────┼──────── REFUGIO (centro) ─────────┼──── ÁRBOL DE SSSPENCER (este)
   🍎 manzana 1       │          inicio y entrega         │      🍎 manzana 3 + arbustos
   (zona tranquila)                     │                         ▲
                                        │ arbusto secreto         │ salida
                                        ▼                         │
                      MADRIGUERA SECRETA (subterránea, oscura) ───┘
                      luciérnagas + ❤ corazón extra (atajo)
```

- **Circuitos:** las copas conectan el prado con el árbol por arriba y la madriguera es
  un atajo del refugio al árbol por abajo. Nunca hay que regresar por el mismo camino.
- **Madriguera:** opcional y secreta, detrás de un arbusto al sur del refugio. Está
  oscura, iluminada solo por luciérnagas. Adentro hay un corazón extra (4.º corazón).
- **Vidas:** Nico tiene 3. Pierde una si Ssspencer lo atrapa (reaparece en el refugio)
  o si cae de las copas (vuelve al último tablón seguro). Las manzanas recogidas se
  conservan; al perder las 3 vidas hay Game Over y al reintentar todo se reinicia
  (3 vidas y las manzanas en su lugar). El corazón de la madriguera da una 4.ª vida.
- **HUD:** una flecha apunta a la manzana más cercana; con 3/3 apunta al refugio.
- **Ambiente:** la luz pasa de mañana a tarde dorada conforme Nico junta manzanas
  ("volveré antes de que anochezca").
- **Música:** tema del bosque y una capa de tensión que sube cuando Ssspencer está
  cerca; ambiente propio en la madriguera.

**Final del nivel → gancho al Nivel 2.** Nico entrega las manzanas. Raranes mejora un
poco pero sigue débil, y cuenta que cerca del refugio ya no quedan manzanas: hay que
ir al **bosque profundo, más allá de las copas**, donde Ssspencer se mueve más rápido.
Nico descubre que, después de practicar en las copas, ya puede dar un **doble brinco**.

## Nivel 2 — El bosque profundo (implementado)

**Historia.** Día 2, tarde nublada. Raranes comió, pero sigue débil. Nico sale de la
madriguera (el refugio) hacia el bosque profundo, donde los árboles son gigantes y las
mejores manzanas están **en sus ramas**. Ya sabe dar **doble brinco**.

**Mapa (vista superior, tres pisos).** Todo se ve desde arriba; "escalar" es trepar por
lianas de un piso al siguiente.

```
  RAMAS ALTAS   huecos grandes (doble brinco) · 🍎 la copa más alta (mirador) · ❤ escondido
        ║ liana del tronco central
  RAMAS BAJAS   ramas y puentes de lianas (brinco simple) · 🍎 oeste · 🍎 este
        ║ liana oeste                                   ║ liana este
  SUELO         pasillo de agujeros 🍎 (oeste) · laberinto de raíces 🍎 (este)
                madrigueras de Ssspencer alrededor del claro central
        ═══════ zanja de práctica (doble brinco, no quita vidas) ═══════
  MADRIGUERA DE NICO (inicio y meta)
```

- **Objetivo:** 5 manzanas (2 en el suelo, 2 en las ramas bajas, 1 en las ramas altas) y
  volver a la madriguera.
- **Tutorial:** la zanja junto a la madriguera solo se cruza con doble brinco; si Nico cae,
  no pierde vida.
- **Agujeros:** si Nico pisa uno sin brincar, cae, pierde una vida y vuelve al último lugar
  seguro desde donde se acercó. Sus manzanas se quedan con él.
- **Zonas estrechas:** el laberinto de raíces tiene pasillos angostos, una raíz atravesada
  que hay que brincar y un agujero.
- **Ramas:** las bajas usan brincos simples (huecos ≤ 2.4 u); las altas piden doble brinco
  (huecos de 2.8 a 3.5 u). Caer de una rama cuesta una vida.
- **Ssspencer:** más rápido (patrulla 1.5, persecución 3.1). Cada 8 a 13 s se mete en una
  madriguera y **sale por otra distinta**, nunca pegado a Nico. Antes de salir, la madriguera
  tiembla y suelta polvo. No sube a las ramas.
- **Flecha:** si la manzana está en otro piso, la flecha señala la liana ("Liana: subir").
- **Ambiente:** música propia del bosque profundo con su capa de tensión; la luz pasa de
  tarde nublada a atardecer violeta conforme se juntan manzanas.
- **Cierre → Nivel 3:** desde la copa más alta Nico ve un pantano entre la niebla, con
  manzanos en la orilla. Raranes ya puede sentarse sola, pero sigue débil.

El trazado (posiciones, tamaños, huecos) vive en `tools/layout_level2.py`, que revisa las
distancias de brinco y genera `Assets/Editor/SceneFactory.Level02.Layout.cs`.

## Nivel 3 — El pantano (implementado)

*Día 3, atardecer violeta con niebla. "Las manzanas cercanas al refugio comienzan a escasear.
Raranes necesita alimento con mayor urgencia, por lo que Nico debe aventurarse más lejos."*
Escena `Level03_ElPantano`. Trazado: `tools/layout_level3.py` → `SceneFactory.Level03.Layout.cs`
(revisa cada cruce: brinco ≤ 2.45, doble brinco 2.8–3.6); construcción: `SceneFactory.Level03.cs`;
arte nuevo: `SwampArt.cs` (suelo de musgo, lodo, agua turbia, nenúfares, nenúfar viejo, planta
carnívora cerrada/abierta, juncos, tronco hueco); música `SwampMusic.wav` + capa de tensión
`SwampTension.wav` (generadas por `SoundFactory`). Paleta: verde musgo, violeta y agua turbia.

```
  ░░ matorrales: más allá, el territorio de Ssspencer ░░
  ORILLA NORTE   🍎 lodo de la orilla · 🍎 entre dos plantas · huellas y mudas de Ssspencer
  ≈≈ EL CHARCO GRANDE ≈≈ nenúfares (oeste, el del medio viejo) · isla de la planta (doble brinco) · tronco roto (este)
  tronco hueco → EL SAUCE HUNDIDO   🍎 pasillo de plantas · 🍎 campo de lodo · madrigueras de Ssspencer
  ≈≈ LA LAGUNA DE LOS NENÚFARES ≈≈ nenúfares (oeste) · 🍎 islote del sauce (doble brinco) · nenúfares viejos (este)
  lodo de práctica · planta de práctica
  MADRIGUERA DE NICO (inicio y meta)

  EL SAUCE HUNDIDO (oscuro, luciérnagas): estanque con nenúfares · 🍎 · ❤ escondido
```

- **Objetivo:** 6 manzanas (5 en el pantano y 1 en el sauce hundido) y volver a la madriguera.
- **Agua (`WaterZone`):** Nico no sabe nadar. Se cruza por nenúfares, islas y troncos
  (`CanopyDeck` dentro del agua) o brincando. Si cae: pierde una vida y vuelve a la orilla o al
  último nenúfar que pisó, con sus manzanas.
- **Nenúfares viejos (`SinkingPad`):** con manchas amarillas; si Nico se queda parado encima
  ~0.9 s, tiemblan, se oscurecen y se hunden; vuelven a flotar 2.6 s después.
- **Lodo (`MudZone`):** Nico camina a la mitad de velocidad; brincando se despega un poco.
- **Plantas carnívoras (`BitingPlant`):** ciclo fijo y visible: cerradas (se pasa) → tiemblan y
  se ponen rosas (aviso) → muerden. Si muerden con Nico cerca: pierde una vida y sale despedido.
  En el pasillo de juncos muerden por turnos.
- **Tres cruces por banda de agua:** fácil (nenúfares firmes), con premio (isla/islote, doble
  brinco) y arriesgado (nenúfares viejos o el tronco roto).
- **Ssspencer acecha desde el agua y el lodo:** sale de 7 madrigueras en las orillas, nada sin
  problema y en el lodo Nico no puede huir rápido. Persecución 3.3.
- **Reutiliza:** doble brinco, arbustos para esconderse, troncos y piedras para brincar, zona
  oscura con luciérnagas (el sauce hundido, por el tronco hueco), flecha guía, corazón extra.
- **Luz:** la niebla se espesa con cada manzana (de violeta a violeta oscuro).
- **Cierre:** en la orilla norte Nico encuentra huellas y mudas de piel de Ssspencer que van
  hacia su territorio; el camino a las mejores manzanas pasa junto a su guarida. Diálogo final
  con Raranes en LevelComplete y gancho al Día 4.

## Nivel 4 — El territorio de Ssspencer (implementado)

*Día 4, anochecer. "Las huellas de Ssspencer aparecen por todo el camino."* Escena
`Level04_ElTerritorio`. Trazado: `tools/layout_level4.py` → `SceneFactory.Level04.Layout.cs`;
construcción: `SceneFactory.Level04.cs`; arte nuevo: `TerritoryArt.cs` (tierra, roca, la grieta,
huellas, mudas de piel, árboles secos, pilares, cueva y el gran árbol dorado); música
`TerritoryMusic.wav` + capa de tensión `TerritoryTension.wav` (generadas por `SoundFactory`).

```
  LA GUARIDA (salientes de roca)   🍎 saliente oeste · 🍎 LA CIMA (mirador: el gran árbol dorado)
       ║ liana oeste                              ║ liana este
  franja de lianas                 🍎 (entre los dos pasos)
  ══ MURALLA DE ROCAS ══ paso oeste ═════ paso este ══     ← Ssspencer los bloquea
  territorio   🍎 rincón oeste · 🍎 nido de mudas · salida de la cueva
  ≈≈ LA GRIETA ≈≈ puente oeste ≈≈ paso angosto (doble brinco) ≈≈ puente este ≈≈   ← los bloquea
  campo de huellas   🍎 círculo de piedras (se entra brincando un tronco) · entrada de la cueva
  MADRIGUERA DE NICO (inicio y meta)

  CUEVA DE LAS MUDAS (oscura, luciérnagas): pasa por DEBAJO de la grieta · 🍎 🍎 · ❤ escondido · 2 pozos
```

- **Objetivo:** 8 manzanas (6 en el territorio y 2 en la cueva) y volver a la madriguera.
- **Nuevo — el patrón de Ssspencer:** recorre sus 4 madrigueras **siempre en el mismo orden**
  (puente oeste → paso oeste → paso este → puente este → …). Al salir de cada una se enrosca
  ~7 s sobre ese puente o paso y lo **bloquea**. Mientras bloquea solo ve a Nico de cerca
  (3.2 u) y **sisea** como aviso si se acerca, así que se puede observar desde lejos y cruzar
  por donde no está. Antes de salir, la madriguera siguiente tiembla y echa polvo.
  Si ve a Nico, lo persigue (más rápido que en el Nivel 2: 3.4); si lo pierde, vuelve a su paso.
- **Tres maneras de cruzar la grieta:** esperar a que Ssspencer deje un puente, el paso angosto
  del centro (doble brinco, si cae pierde una vida) o el atajo oscuro de la cueva.
- **Reutiliza:** brincar troncos y piedras, doble brinco, lianas entre pisos, esconderse en
  arbustos, zonas oscuras con luciérnagas (cueva), atajos que forman circuitos, madrigueras.
- **Flecha guía:** si las manzanas que faltan están en la cueva, señala su entrada ("Cueva").
- **Luz:** con cada manzana anochece más (de naranja a azul noche).
- **Cierre:** desde lo alto de la guarida se ve el gran árbol dorado: la Gran Manzana.
  Diálogo final con Raranes en LevelComplete y gancho al Día 5.
- **Orden:** Nivel 2 → 3 → 4 → 5 (`GameManager.ResolvedNextLevelScene` salta cualquier nivel
  que no esté en Build Settings).

## Nivel 5 — La gran manzana (implementado)

*Día 5, del atardecer rojo a la noche. El último nivel.* Escena `Level05_LaGranManzana`.
Trazado: `tools/layout_level5.py` → `SceneFactory.Level05.Layout.cs`; construcción:
`SceneFactory.Level05.cs`; la huida: `GreatAppleEscape.cs` + modo frenesí de `EnemyAI`;
arte nuevo en `TerritoryArt.GenerateFinal()` (zarzal, mata de zarza y la Gran Manzana dorada);
música `FinalMusic.wav` + capa de tensión `FinalTension.wav` (generadas por `SoundFactory`).

```
  COPAS DORADAS (piso 2)       🍏 LA RAMA DE LA GRAN MANZANA (lo más alto)
       ║ liana del tronco dorado     copas K · L · M · N (doble brinco entre ellas)
  RAMAS DEL ÁRBOL DORADO (piso 1)    tronco dorado · ❤ rama del corazón · 2 puentes dorados
       ║ liana oeste          ║ liana central
  suelo: 6 madrigueras de Ssspencer · troncos y piedras para brincar · 8 arbustos   │ ZARZAL │
  ··· fila B de agujeros (pasos angostos) ···                                       │ camino │ ← fase 2
  ··· fila A de agujeros (pasos angostos) ···                                       │  de las│
  MADRIGUERA DE NICO (inicio y meta)  ◄──────── zarza que se abre ──────────────────┘ zarzas │
```

- **Objetivo:** una sola manzana, **la Gran Manzana** (grande, dorada y brillante), y volver
  a la madriguera.
- **Fase 1 — subir:** combina todo lo aprendido: dos filas de agujeros con pasos angostos,
  troncos y piedras para brincar, Ssspencer saliendo de 6 madrigueras al azar (persecución 3.6),
  arbustos para esconderse, dos lianas al piso 1, puentes dorados, una tercera liana larga
  (la del tronco dorado) al piso 2 y copas separadas que piden **doble brinco**.
- **Fase 2 — la huida:** al tomar la Gran Manzana la rama dorada se rompe (diálogo, temblor de
  cámara, fundido). Nico cae al pie del árbol, al inicio del **camino de las zarzas**, y la zarza
  que lo cerraba se abre. Ssspencer sale de una madriguera a su espalda **en frenesí**:
  más rápido que nunca (4.6; Nico corre a 5), no se cansa ni vuelve a su territorio, pasa sobre
  raíces y agujeros y, cuando no ve a Nico, sigue el camino. El camino es un pasillo de 3 u de
  ancho con 4 agujeros y 4 raíces atravesadas: cada brinco mal calculado lo acerca.
  No hay dónde esconderse. La música de tensión suena a todo volumen.
- **Si Ssspencer atrapa a Nico en la huida:** pierde una vida y reaparece al inicio de la huida
  (no del nivel), con la Gran Manzana; Ssspencer vuelve a salir de su madriguera.
- **Luz:** atardecer rojo; al tomar la Gran Manzana ya es de noche.
- **Final (LevelComplete, título "¡Raranes se salvó!"):** "¡Raranes! ¡Lo logré!" /
  "Sabía que volverías..." Nico le entrega la Gran Manzana, Raranes recupera sus fuerzas y
  ambos descansan en el refugio. *"Gracias a Nico, Raranes logró sobrevivir y recuperar
  sus fuerzas. Sin embargo, el bosque todavía guarda muchos secretos..."* El botón dice
  **Fin** y vuelve al menú.
