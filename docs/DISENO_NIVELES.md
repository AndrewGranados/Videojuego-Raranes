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

## Nivel 2 — El bosque profundo (siguiente)

- **Entrada:** se llega cruzando las copas hacia el norte (continuidad visual con el
  Nivel 1: el jugador ya conoce los tablones).
- **Objetivo:** 5 manzanas.
- **Nuevo:** agujeros en el suelo, pasillos estrechos entre raíces gigantes y
  plataformas que obligan a usar el doble brinco.
- **Ssspencer:** más rápido y **sale de distintas madrigueras** del mapa, así que el
  jugador no puede memorizar dónde está.
- **Cierre:** las manzanas cercanas escasean, así que Raranes manda a Nico al sur, al pantano.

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
