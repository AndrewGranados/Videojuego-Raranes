# Raranes: El último bocado — Documentación del proyecto

> Documento general para preparar la documentación formal del proyecto (reporte, presentación,
> manual). Reúne qué es el juego, su historia, cómo se juega, cómo está construido, qué
> herramientas usa y cómo se verificó. Los detalles finos de cada nivel están en
> [`DISENO_NIVELES.md`](DISENO_NIVELES.md) y el historial de cambios en
> [`ESTADO_PROYECTO.md`](ESTADO_PROYECTO.md).

---

## 1. Datos generales

| Concepto | Valor |
| --- | --- |
| **Nombre** | Raranes: El último bocado |
| **Tipo de proyecto** | Proyecto académico — Universidad Tecnológica de Tula-Tepeji (UTTT), "Propuesta de Videojuego 2D" |
| **Equipo** | Alberto Yael Zongua Hernández · Aleks Andrew García Granados · Diego López Espinoza |
| **Género** | Aventura 2D en vista superior (estilo Zelda clásico): exploración, brincos, recolección y evasión |
| **Plataforma** | PC (Windows) |
| **Motor** | Unity `6000.3.23f1` (Unity 6), plantilla 2D |
| **Lenguaje** | C# |
| **Público** | Todo público; partidas cortas (un nivel ≈ 5–10 min) |
| **Idioma** | Español |
| **Estado** | 5 niveles jugables con menú, intro, instrucciones, selector de niveles, pantallas de nivel completado y game over |
| **Repositorio** | `AndrewGranados/Videojuego-Raranes` (GitHub) |

---

## 2. ¿Qué es el juego?

*Raranes: El último bocado* es una aventura 2D en la que el jugador controla a **Nico**, un
pequeño conejo, que debe salir de su refugio a conseguir manzanas para su amiga **Raranes**,
que está enferma y no puede buscar comida. En el camino lo acecha **Ssspencer**, una víbora
que quiere atraparlo.

Cada nivel es **un día**. Raranes mejora un poco cada vez que Nico regresa con comida, pero
las manzanas cercanas se acaban, así que Nico tiene que ir **cada vez más lejos**: del pequeño
bosque al bosque profundo, al pantano, al territorio de Ssspencer y, al final, al árbol de la
**Gran Manzana**, la única que puede devolverle todas las fuerzas a Raranes.

### Objetivo del jugador

En cada nivel: **recolectar las manzanas** que pide el día y **volver al refugio** sin perder
las 3 vidas. Las manzanas se conservan aunque Ssspencer atrape a Nico; si se acaban las vidas,
el día se reinicia.

### Personajes

| Personaje | Rol | Descripción |
| --- | --- | --- |
| **Nico** | Protagonista (jugador) | Conejo blanco, pequeño y valiente. No pelea: brinca, se esconde y huye. |
| **Raranes** | Motivo de la aventura | Amiga de Nico, enferma. Espera en el refugio y, al final de cada día, comenta lo que Nico encontró y anticipa el siguiente lugar. |
| **Ssspencer** | Antagonista | Víbora del bosque. Cada día es más rápida y astuta: patrulla, persigue, sale de madrigueras, nada en el pantano, bloquea caminos y, en el último nivel, entra en frenesí. |

---

## 3. Historia

**Introducción.** Raranes se siente mal. Nico promete conseguir comida y volver antes de que
anochezca, aunque salir es peligroso. Ssspencer, desde las sombras, ya lo vio: *"un pequeño
conejo... qué bocado tan fácil"*.

| Día | Nivel | Lo que pasa | Cómo termina (gancho al siguiente) |
| --- | --- | --- | --- |
| 1 | **El pequeño bosque** | Primera salida. La zona alrededor del refugio es relativamente segura; Ssspencer solo ronda su árbol. | Raranes mejora un poco, pero cerca ya no quedan manzanas: hay que ir al bosque profundo. Nico descubre que puede dar **doble brinco**. |
| 2 | **El bosque profundo** | Árboles gigantes; las manzanas están en las ramas. Ssspencer es más rápido y sale de distintas madrigueras. | Desde la copa más alta, Nico ve un **pantano** entre la niebla, con manzanos en la orilla. |
| 3 | **El pantano** | "Las manzanas cercanas al refugio comienzan a escasear. Raranes necesita alimento con mayor urgencia, por lo que Nico debe aventurarse más lejos." Agua, lodo, nenúfares que se hunden y plantas carnívoras. | En la orilla norte, Nico encuentra **huellas y pieles mudadas** de Ssspencer: el camino a las mejores manzanas pasa junto a su guarida. |
| 4 | **El territorio de Ssspencer** | Las últimas manzanas están en el territorio de la víbora, al anochecer. Ssspencer vigila puentes y pasos. | Desde lo alto de la guarida, Nico ve un árbol que brilla como el oro: **la Gran Manzana**. |
| 5 | **La gran manzana** | Nico sube al árbol dorado y toma la Gran Manzana; la rama se rompe y Ssspencer, en frenesí, lo persigue hasta la madriguera. | Raranes come la Gran Manzana y recupera todas sus fuerzas. *"Sin embargo, el bosque todavía guarda muchos secretos..."* |

---

## 4. Cómo se juega

### Controles

| Acción | Teclas |
| --- | --- |
| Moverse (8 direcciones) | `W` `A` `S` `D` o flechas |
| Brincar (troncos, piedras, huecos, agua) | `Espacio` |
| Doble brinco (desde el Día 2) | `Espacio` otra vez en el aire |
| Trepar lianas | `W` / `S` sobre la liana |
| Entrar (madrigueras, cuevas, tronco hueco) | `E` |
| Esconderse | Entrar en un arbusto |
| Avanzar diálogos | `Espacio`, `Enter` o botón **Siguiente** |
| Pausa | `Esc` |

### Reglas

- **3 vidas** por día. Se pierde una vida si Ssspencer atrapa a Nico, si cae en un agujero o
  al agua, si cae de las ramas o si lo muerde una planta. Nico reaparece cerca, con sus manzanas.
- **Corazones extra** escondidos (uno por nivel, normalmente en una zona oscura) dan una vida más.
- Con todas las manzanas, hay que **volver al refugio** para terminar el día.
- Una **flecha guía** en el HUD apunta a la manzana más cercana (o al refugio), y sabe por
  qué liana o portal hay que ir si la manzana está en otro piso o en una zona oscura.
- La **luz cambia** con cada manzana (el día avanza): de la mañana a la tarde, del atardecer a la noche.

### Mecánicas (se enseñan una a una y se combinan después)

| Mecánica | Se aprende en | Se reutiliza en |
| --- | --- | --- |
| Moverse y brincar troncos/piedras | Día 1 | Todos |
| Brincar huecos en altura (copas) | Día 1 | 2, 5 |
| Esconderse en arbustos | Día 1 | 2, 3, 4, 5 |
| Zonas oscuras con luciérnagas | Día 1 (madriguera secreta) | 3 (sauce hundido), 4 (cueva) |
| Doble brinco | Día 2 | 3, 4, 5 |
| Trepar lianas entre pisos | Día 2 | 4, 5 |
| Ssspencer sale de varias madrigueras | Día 2 | 3, 4, 5 |
| Agua, nenúfares que se hunden, lodo, plantas | Día 3 | — |
| Observar patrones y caminos bloqueados | Día 4 | 5 |
| Huida final (frenesí) | Día 5 | — |

### Comportamiento de Ssspencer (IA)

Máquina de estados (`EnemyAI`): **Patrulla → Alerta → Persecución → Búsqueda → Regreso**,
más estados por nivel: **Bajo tierra / Emergiendo** (sale de madrigueras y avisa con temblor y
polvo), **Bloqueo** (se enrosca sobre un puente o paso, Día 4) y **Frenesí** (persigue por todo
el mapa, Día 5). Si Nico está escondido en un arbusto, Ssspencer no lo ve.

| Día | Velocidad de persecución | Novedad |
| --- | --- | --- |
| 1 | Lenta | Solo patrulla su árbol |
| 2 | 3.1 | Sale de distintas madrigueras |
| 3 | 3.3 | Acecha desde el agua y el lodo (nada) |
| 4 | 3.4 | Recorre sus madrigueras en orden fijo y bloquea puentes |
| 5 | 4.6 (frenesí) | Persigue a Nico hasta la madriguera |

---

## 5. Los niveles

| Día | Escena | Manzanas | Dificultad | Ambiente | Zona especial |
| --- | --- | --- | --- | --- | --- |
| 1 | `Level01_ElPequenoBosque` | 3 | ⭐ | Mañana → tarde dorada | Copas de los árboles, madriguera secreta |
| 2 | `Level02_ElBosqueProfundo` | 5 | ⭐⭐ | Tarde nublada | Tres pisos (suelo, ramas bajas, ramas altas) |
| 3 | `Level03_ElPantano` | 6 | ⭐⭐⭐ | Atardecer violeta con niebla | Lagunas, lodo, el sauce hundido (oscuro) |
| 4 | `Level04_ElTerritorio` | 8 | ⭐⭐⭐⭐ | Anochecer | La grieta, la guarida, la cueva de las mudas |
| 5 | `Level05_LaGranManzana` | La Gran Manzana + huida | ⭐⭐⭐⭐⭐ | Atardecer rojo → noche | Árbol dorado, camino de las zarzas |

Resumen de cada nivel (mapas y detalle en [`DISENO_NIVELES.md`](DISENO_NIVELES.md)):

- **Día 1 — El pequeño bosque.** Mundo abierto con el refugio al centro. Tres manzanas en tres
  direcciones: el prado (troncos para brincar), las copas de los árboles (tablones y puentes;
  si pisas fuera, caes) y el árbol de Ssspencer (arbustos para esconderse). Una madriguera
  secreta oscura sirve de atajo y guarda un corazón.
- **Día 2 — El bosque profundo.** Zanja de práctica del doble brinco, pasillo de agujeros,
  laberinto de raíces, lianas a las ramas bajas y a las ramas altas (huecos de doble brinco).
- **Día 3 — El pantano.** Dos lagunas que no se pueden nadar, cada una con tres cruces (nenúfares
  firmes, un islote con doble brinco y nenúfares viejos o un tronco roto); lodo que hace lento
  a Nico; plantas carnívoras con un ciclo visible (cerrada → tiembla → muerde); un pasillo de
  juncos con plantas que muerden por turnos; el sauce hundido (zona oscura) por un tronco hueco.
- **Día 4 — El territorio de Ssspencer.** Una grieta con dos puentes de piedra y un paso angosto,
  una muralla de rocas con dos pasos, la guarida con lianas y una cueva oscura que pasa por
  debajo. Ssspencer sigue un ciclo fijo y bloquea cada paso unos segundos: hay que observarlo.
- **Día 5 — La gran manzana.** Fase 1: subir al árbol dorado combinando todo lo aprendido.
  Fase 2: al tomar la Gran Manzana la rama se rompe, se abre la zarza y empieza la huida por el
  camino de las zarzas con Ssspencer en frenesí. Final con el desenlace de la historia.

### Flujo de pantallas

```
MainMenu ──► Intro ──► Instructions ──► Nivel 1 ──► LevelComplete ──► Nivel 2 ──► … ──► Nivel 5 ──► Final ──► MainMenu
   │                                        │
   ├─ Continuar (último día desbloqueado)   └─ sin vidas ──► GameOver ──► Reintentar (mismo día) / Menú
   ├─ Elegir nivel (Días 1–5, directo, con 3 vidas)
   ├─ Opciones (volumen)
   └─ Créditos
```

El progreso (día desbloqueado) se guarda con `PlayerPrefs`.

---

## 6. Tecnología y herramientas

| Herramienta | Uso |
| --- | --- |
| **Unity 6** (`6000.3.23f1`) | Motor del juego (2D, física 2D, Tilemap, UI) |
| **C#** | Toda la lógica del juego y las herramientas de editor |
| `com.unity.2d.sprite`, `com.unity.modules.tilemap` | Sprites y mapas de tiles del suelo, agua y cuevas |
| `com.unity.ugui` | Interfaz: menús, HUD, diálogos, pausa |
| `com.unity.modules.physics2d` | Colisiones, triggers (agua, lodo, zonas, portales) |
| `com.unity.test-framework` | Pruebas automáticas en modo Play (NUnit) |
| **Python 3** (`tools/layout_level*.py`) | Diseño de los mapas por coordenadas: revisa distancias de brinco y genera el C# del trazado |
| **Git + GitHub** | Control de versiones, ramas por funcionalidad y Pull Requests |

### Contenido generado por código (procedural)

Una característica central del proyecto: **todo el contenido se construye con scripts de
editor**, de forma reproducible. No hay que acomodar objetos a mano en las escenas.

- **Arte:** los sprites (personajes, árboles, tiles, nenúfares, plantas, UI) se dibujan por
  código (`PixelArt.cs`, `PixelArtHD.cs`, `TerritoryArt.cs`, `SwampArt.cs`) y se guardan como PNG.
- **Audio:** la música de cada nivel (con una capa de tensión que sube cuando Ssspencer
  persigue) y los efectos se sintetizan en WAV (`SoundFactory.cs`).
- **Prefabs y escenas:** `AssetFactory.cs` crea los prefabs (Nico, Ssspencer, manzana, escondite,
  refugio, sistemas) y `SceneFactory*.cs` construye las 10 escenas a partir de los trazados.
- **Un solo comando** (`Raranes > Construir proyecto completo`) regenera todo y al final corre
  la validación automática.

---

## 7. Arquitectura del código

```
Assets/
  Scripts/                     (código del juego)
    Core/      GameManager (vidas, manzanas, estados, progreso), AudioManager (música + capa de
               tensión), SceneTransitionManager, CameraFollow2D, MusicCue, ParallaxLayer
    Player/    PlayerController (movimiento, brinco, doble brinco, trepar, esconderse, captura,
               lodo, retroceso), SpriteAnimator
    Enemies/   EnemyAI (máquina de estados de Ssspencer)
    Gameplay/  AppleCollectible, HeartPickup, HideSpot, ShelterZone (refugio/meta)
    Levels/    LevelManager (reglas de cada nivel), GreatAppleEscape (huida del Día 5)
    World/     LevelArea + AreaManager + Portal (zonas y zonas oscuras), CanopyZone/CanopyDeck
               (suelo elevado seguro), ClimbZone (lianas), PitHole (agujeros), LowObstacle,
               SnakeHole (madrigueras), StoryTrigger (diálogos en el mapa), Firefly, YSort,
               WaterZone, SinkingPad, MudZone, BitingPlant (pantano)
    UI/        MainMenuUI (+ selector de niveles), IntroSequence, InstructionsUI, UIManager (HUD),
               ObjectiveArrow, DayTint, PauseManager, LevelCompleteUI (finales), GameOverUI
  Editor/                      (herramientas, no van en el juego)
    RaranesBuilder       Punto de entrada: configura y construye todo
    PixelArt / PixelArtHD / TerritoryArt / SwampArt   Arte procedural
    SoundFactory         Música y efectos
    AssetFactory         Prefabs
    SceneFactory*.cs     Una clase parcial por nivel (+ archivos .Layout.cs generados)
    ValidationRunner     Comprobaciones automáticas → docs/VALIDACION_AUTOMATICA.md
    RaranesPreviewRenderer  Capturas de las escenas → docs/capturas/
  Tests/PlayMode/        Pruebas en modo Play sobre las escenas reales
  Scenes/                MainMenu, Intro, Instructions, Level01–Level05, LevelComplete, GameOver
tools/                   layout_level2..5.py (trazado y revisión de cada mapa)
docs/                    Documentación, informes de validación y pruebas, capturas
```

**Ideas de diseño del código:**

- **Vista superior con "altura" simulada:** el brinco es un desplazamiento visual del sprite
  (`HopOffset`) con sombra; mientras Nico está en el aire ignora agujeros, agua y obstáculos bajos.
- **Ordenamiento por Y** (`YSort`): lo que está más abajo en pantalla se dibuja delante.
- **Zonas por triggers:** agua, lodo, copas, agujeros y portales son colliders trigger con un
  componente que decide qué pasa (perder vida, ir lento, ser suelo seguro, cambiar de área).
- **Áreas** (`LevelArea`): un nivel puede tener varias zonas (por ejemplo, una cueva oscura);
  `AreaManager` hace el fundido, cambia la música, la cámara y la oscuridad.
- **Singletons persistentes** (`GameManager`, `AudioManager`, `SceneTransitionManager`) viven
  entre escenas; cada nivel tiene su `LevelManager`.

---

## 8. Arte y sonido

- **Estilo:** ilustración 2D de colores suaves, contornos oscuros, vista superior.
- **Paleta por nivel:** verdes claros y flores (Día 1); verdes oscuros y troncos gruesos (Día 2);
  verde musgo, violeta y agua turbia (Día 3); tierra, gris roca y mudas de piel (Día 4);
  dorado y rojo alarma (Día 5).
- **Iluminación:** tinte del día que cambia con cada manzana (`DayTint`), zonas oscuras
  con luciérnagas que alumbran, niebla en el bosque profundo y el pantano.
- **Música:** un tema por lugar (menú, bosque, bosque profundo, pantano, territorio, la gran
  manzana, madrigueras/cuevas, victoria, game over) y una **capa de tensión** que se mezcla
  cuando Ssspencer persigue a Nico.
- **Efectos:** brinco, aterrizaje, manzana, corazón, caída/agua, daño, captura, victoria, clic
  y sonidos propios de Ssspencer (alerta, movimiento, persecución, ambiente).

Capturas de todas las pantallas en [`docs/capturas/`](capturas/).

---

## 9. Calidad: validación y pruebas

| Verificación | Qué revisa | Resultado actual |
| --- | --- | --- |
| **Validación automática** (`ValidationRunner`) | Escenas y Build Settings, capas de dibujo, prefabs, sprites y audio, componentes de Nico y Ssspencer, contenido y conexiones de cada nivel (manzanas, vidas, siguiente nivel), que nada importante quede en el agua o dentro de paredes, que el agua se pueda cruzar, que la huida del Día 5 tenga salida, física del brinco y el selector de niveles | **101/101** ([informe](VALIDACION_AUTOMATICA.md)) |
| **Pruebas PlayMode** | Cargan las escenas reales y juegan: flujo de menús, captura y reaparición, game over y reintento, victoria, contenido de cada nivel, agua/lodo/nenúfares del pantano, ciclo de Ssspencer en el Día 4, frenesí del Día 5, selector de niveles | **13/13** ([detalle](PRUEBAS_PLAYMODE.md)) |
| **Revisión de mapas** (`tools/layout_level*.py`) | Que cada hueco se pueda brincar (brinco ≤ 2.45 u, doble brinco 2.8–3.6 u) y que las manzanas sean alcanzables | OK en los 4 trazados |
| **Capturas** | Renderizado de cada pantalla y zona para revisión visual | 28 capturas |

---

## 10. Cómo abrir, jugar y regenerar

1. Instalar **Unity Hub** y el editor **6000.3.23f1**.
2. Clonar el repositorio y abrir la carpeta desde Unity Hub.
3. Abrir `Assets/Scenes/MainMenu.unity` y pulsar **Play** (o menú **Raranes > Jugar desde MainMenu**).

Menú **Raranes** del editor:

| Opción | Qué hace |
| --- | --- |
| Construir proyecto completo | Regenera arte, audio, prefabs, escenas, Build Settings y la validación |
| Renderizar capturas de escenas | Actualiza `docs/capturas/` |
| Generar build Windows | Crea `Builds/Windows/Raranes.exe` |
| Generar arte del Nivel 3 / 4 / 5 | Regenera solo el arte de ese nivel |

En consola (con Unity cerrado), por ejemplo:

```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.3.23f1\Editor\Unity.exe" -batchmode -quit -projectPath "<ruta del proyecto>" -executeMethod Raranes.EditorTools.RaranesBuilder.BuildAll -logFile build.log
```

Pruebas: `-runTests -testPlatform PlayMode -testResults resultados.xml` (sin `-quit`).

Para modificar un mapa: editar `tools/layout_levelN.py`, ejecutarlo con
`python tools/layout_levelN.py Assets/Editor/SceneFactory.LevelNN.Layout.cs` (revisa los brincos y
genera el C#) y volver a construir.

---

## 11. Historia del desarrollo

| Etapa | Qué se hizo |
| --- | --- |
| Concepto | Propuesta de Videojuego 2D (UTTT): personajes, historia de 5 días, mecánicas y dificultad creciente. |
| Base del juego | Flujo completo (menú, intro, instrucciones, nivel, nivel completado, game over), Nico, Ssspencer, vidas y manzanas. |
| Vista superior y mundo abierto | El juego pasó a 2D en vista superior (estilo Zelda) con arte ilustrado HD, ordenamiento por Y y brinco simulado. |
| Nivel 1 y 2 | El pequeño bosque (copas, madriguera secreta) y el bosque profundo (tres pisos, lianas, doble brinco). |
| Pulido | Música ambiental, sonidos de Ssspencer, luz del día, flecha guía, luciérnagas, auditoría visual. |
| Niveles 4 y 5 (PR #2) | El territorio de Ssspencer (patrón de bloqueo, cueva) y la gran manzana (huida en frenesí, final). |
| Selector de niveles (PR #3) | Menú **Elegir nivel** para jugar cualquier día directo. |
| Nivel 3 | El pantano: agua, nenúfares que se hunden, lodo, plantas carnívoras y el sauce hundido. Con esto, los 5 días quedan completos. |

Se trabajó con **una rama por funcionalidad** (`feat/...`) y Pull Requests a `main`.

---

## 12. Créditos

- **Concepto original:** proyecto académico, Universidad Tecnológica de Tula-Tepeji (UTTT).
- **Equipo:** Alberto Yael Zongua Hernández, Aleks Andrew García Granados, Diego López Espinoza.
- **Arte, música y efectos:** generados por código específicamente para este proyecto.
- **Motor:** Unity 2D.

## 13. Posibles mejoras

- Pruebas con jugadores para ajustar la dificultad (cruces con doble brinco, ritmo de las
  plantas, la huida del Día 5).
- Soporte para control (gamepad) y opciones de accesibilidad (tamaño de texto, daltonismo).
- Guardado de récords por nivel (tiempo, vidas restantes) y logros.
- Build para WebGL para jugar desde el navegador.
