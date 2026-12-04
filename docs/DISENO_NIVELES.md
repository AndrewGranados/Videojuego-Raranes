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

## Nivel 3 — El pantano

- **Objetivo:** 6 manzanas.
- **Nuevo:** agua (no se puede nadar), nenúfares que se hunden, lodo que ralentiza y
  plantas que lastiman.
- **Ambiente:** niebla y luciérnagas (reutiliza la oscuridad de la madriguera).
- **Cierre:** Nico encuentra huellas y mudas de piel de víbora; el camino a las mejores
  manzanas pasa por la guarida.

## Nivel 4 — El territorio de Ssspencer

- **Objetivo:** 8 manzanas.
- **Nuevo:** Ssspencer patrulla zonas, persigue y **bloquea puentes** temporalmente.
  El jugador debe observar sus patrones antes de avanzar. Cuevas oscuras.
- **Cierre:** desde lo alto de la guarida se ve el gran árbol dorado: la Gran Manzana.

## Nivel 5 — La gran manzana

- **Fase 1:** subir combinando todo lo aprendido para llegar a la Gran Manzana.
- **Fase 2:** al tomarla, Ssspencer entra en frenesí y persigue a Nico **de regreso al
  refugio** por un camino con poco espacio para escapar.
- **Final:** "¡Raranes! ¡Lo logré!" / "Sabía que volverías..." Raranes se recupera y
  ambos descansan en el refugio. *"Gracias a Nico, Raranes logró sobrevivir y recuperar
  sus fuerzas. Sin embargo, el bosque todavía guarda muchos secretos..."*
