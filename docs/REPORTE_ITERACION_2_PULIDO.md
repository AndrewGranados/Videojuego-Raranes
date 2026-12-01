# Reporte de Iteración 2 — Pulido visual y ambiental

**Proyecto:** Raranes: El último bocado  
**Motor:** Unity `6000.3.23f1`  
**Fecha:** 2026-11-30  
**Alcance:** pulir el arte, el escenario y el audio del Nivel 1 sin alterar la estructura 2D, las seis escenas, la jugabilidad ni los sistemas existentes.

---

## 1. Resumen

La Iteración 2 sustituye el look pixel-art duro por un conjunto de sprites ilustrados
generados por código a 64 px por unidad, conservando los tamaños de mundo y todos los
puntos de juego. El Nivel 1 ahora tiene personajes con volumen y animaciones suaves,
un bosque en capas, un abismo visible bajo los huecos del suelo, decorado corregido y
audio propio para Ssspencer (alerta, persecución, movimiento, captura y ambiente).

No se añadieron niveles nuevos ni se modificó el diseño del Nivel 1. La iteración se
cierra con **71/71 comprobaciones automáticas**, **6/6 pruebas PlayMode**, **7 capturas
regeneradas** y **build Windows** actualizada.

## 2. Auditoría: problemas detectados y causa raíz

| Problema observado | Causa raíz | Corrección aplicada |
| --- | --- | --- |
| Personajes y entorno con bordes duros, poco volumen | Todo el arte se dibujaba a `PPU = 16` con `FilterMode.Point` | Pipeline HD a `PixelArt.HD = 64` con antialiasing y `FilterMode.Bilinear` |
| El sol del menú se veía ovalado | `Sky.png` medía 2048×768 (2.67:1) y se estiraba a 16:9 | Cielo de menús regenerado a 2048×1152 (16:9) |
| Los huecos del suelo mostraban el fondo del bosque | No existía decorado de profundidad en los saltos | Sprite `Ravine.png` bajo los huecos, con pivote superior |
| Un árbol tapaba el hueco y un arbusto quedaba junto al borde | Decorado colocado sobre el vacío | `Tree3` a `x=34.8`, `Bush2` a `x=38.8`; escala ajustada |
| La capa `Platforms` cubría la interfaz | Se añadió al final de la lista de sorting layers | `RaranesBuilder` reordena `Platforms` antes de `Foreground` |
| Ssspencer no tenía identidad sonora | Solo existían los efectos genéricos de salto, daño, etc. | 5 WAV nuevos y disparadores contextuales en `EnemyAI` |
| El bosque se leía como una pared de copas | Franjas de fondo muy densas y uniformes | Copas traseras/medias/frontales con alturas, huecos y luces distintas |

La causa común era que el prototipo priorizaba estructura y lógica sobre acabado
visual. La Iteración 2 mantiene esa base y añade una capa de presentación reproducible.

## 3. Cambios realizados

### Arte

- Añadido `PixelArt.HD = 64` y sobrecargas de `CreateSprite`/`CreateSpritesheet`
  con `pixelsPerUnit` y `FilterMode` explícitos.
- `PixelCanvas` incorpora mezcla alfa, elipses, cápsulas y líneas con antialiasing.
- Nuevo generador `PixelArtHD.cs` para personajes, entorno, objetos y fondos.
- `PixelArt.GenerateAll` delega el arte de juego en `PixelArtHD`; la UI conserva el
  pipeline anterior.
- Cielo de menús a 16:9; cielo de nivel y bosque en formato panorámico.

### Escenario

- `SkyLevel.png` reemplaza al cielo estirado en el nivel.
- `Ravine.png` en los dos huecos del suelo (`x=15` y `x=31.5`), orden `-5`.
- `Tree3` y `Bush2` reubicados para no tapar el vacío.
- Las plataformas usan la sorting layer `Platforms`, entre `Characters` y
  `Foreground`, para ocluir la parte superior de Ssspencer sin cubrir el HUD.
- La cámara usa `PixelArt.HD` para el snapping.

### Audio

- `SoundFactory` genera `SnakeAlert`, `SnakeChase`, `SnakeMove`, `SnakeCapture` y
  `SnakeAmbient`.
- `AudioManager` expone `PlaySnakeAlert/Chase/Move/Capture/Ambient(volume)`.
- `EnemyAI` dispara alerta al detectar, persecución periódica, roce al moverse,
  captura al atrapar y ambiente por proximidad.

### Validación y documentación

- `ValidationRunner` comprueba las nuevas dimensiones y los 17 clips de audio.
- `RaranesBuilder` garantiza el orden de las sorting layers conocidas.
- Actualizados `README.md`, `docs/ESTADO_PROYECTO.md`, `docs/AUDITORIA_2D_Y_VISUAL.md`,
  `docs/PRUEBAS_PLAYMODE.md` y `docs/PRUEBAS_PLAYMODE.xml`.

## 4. Archivos principales

| Archivo | Rol |
| --- | --- |
| `Assets/Editor/PixelArt.cs` | Motor de dibujo, helpers AA, importación de sprites |
| `Assets/Editor/PixelArtHD.cs` | Arte ilustrado HD de personajes, entorno y fondos |
| `Assets/Editor/SoundFactory.cs` | Música y 13 efectos, incluidos los 5 de Ssspencer |
| `Assets/Editor/AssetFactory.cs` | Prefabs, animaciones y asignación de clips al `AudioManager` |
| `Assets/Editor/SceneFactory.cs` | Montaje de las 6 escenas, parallax, abismo y decorado |
| `Assets/Editor/RaranesBuilder.cs` | `BuildAll`, build Windows, capas y sorting layers |
| `Assets/Editor/ValidationRunner.cs` | 71 comprobaciones e informe automático |
| `Assets/Editor/RaranesPreviewRenderer.cs` | Render de las 7 capturas de `docs/capturas` |
| `Assets/Scripts/Core/AudioManager.cs` | API de audio de Ssspencer |
| `Assets/Scripts/Enemies/EnemyAI.cs` | Timers y disparadores de audio del enemigo |
| `Assets/Scripts/Core/CameraFollow2D.cs` | Snapping a 1/64 de unidad |
| `Assets/Art/`, `Assets/Audio/`, `Assets/Prefabs/`, `Assets/Scenes/` | Salidas regeneradas |
| `docs/capturas/` | Evidencia visual actualizada |
| `Backups/Iteracion2_2026-11-30/` | Respaldo previo a la iteración |

## 5. Personajes

| Personaje | Formato | Animaciones | Cambios |
| --- | --- | --- | --- |
| **Nico** | Hoja `480×192`, frames `80×96` (1.25×1.5 u) | 11: Idle×2, Walk×4, Jump, Fall, Hurt, Hide, Death | Pelaje con luz/sombra, orejas y cola suaves, ojos con brillo, animaciones conservadas |
| **Ssspencer** | Hoja `1152×192`, frames `192×192` (3×3 u) | 6: Patrol×2, Alert, Chase×2, Capture | Cuerpo más grueso, capucha y patrón dorsal, ojos amarillos, lengua y colmillos; se mantiene el crecimiento 2×1.5 → 3×3 |
| **Raranes** | Hoja `192×64`, frames `64×64` (1×1 u) | 3: Idle×2, Recover | Rana con volumen, vientre claro y mejillas; uso en menús y pantalla de victoria |

Los colliders, pivotes (pies en `0.5, 0`), velocidades y lógica de `PlayerController`
y `EnemyAI` no cambiaron. El arte es más detallado, pero ocupa el mismo espacio jugable.

## 6. Escenario

| Elemento | Tamaño | Notas |
| --- | --- | --- |
| `GroundTile` | 64×64 | Tierra con hierba, borde irregular y guijarros |
| `PlatformTile` | 64×32 | Tablón de madera con hierba y soporte |
| `Tree` | 192×256 | Tronco con raíces, copa por capas y luces |
| `Bush` / `HideBush` | 160×96 | Arbusto normal y arbusto oscuro de escondite |
| `Rock` / `Log` | 96×64 / 160×56 | Decorado de suelo |
| `Shelter` | 240×176 | Refugio con entrada oscura y techo vegetal |
| `Ravine` | 256×384 | Pared de abismo con rocas y vegetación colgante |
| `Sky` | 2048×1152 | Cielo de menús en 16:9 |
| `SkyLevel` | 4096×832 | Cielo panorámico del nivel |
| `ForestFar` / `ForestMid` | 4096×512 | Bosque lejano y medio con parallax |
| `Apple` / `Heart` | 56×56 / 56×48 | Objetos ilustrados |

La geometría del nivel se mantuvo intacta: suelo en cuatro tramos, huecos en `14–16`
y `30–33`, plataformas en `x=24/37/41/45`, manzanas en `(9, 0.65)`, `(24, 2.65)` y
`(41, 3.65)`, escondites en `19.5` y `44.5`, refugio en `x=2` y patrulla de Ssspencer
entre `17` y `29.5`.

## 7. Audio

Se añadieron cinco efectos sintetizados, además de la música y los efectos previos:

| Clip | Uso |
| --- | --- |
| `SnakeAlert.wav` | Siseo corto al detectar a Nico |
| `SnakeChase.wav` | Siseo rítmico mientras persigue |
| `SnakeMove.wav` | Roce de escamas al desplazarse |
| `SnakeCapture.wav` | Golpe y siseo al atrapar |
| `SnakeAmbient.wav` | Presencia lejana modulada por proximidad |

`EnemyAI` calcula la proximidad (`1 - distancia/18`), ajusta el volumen entre 0.28 y
1.0 y espacia los clips (ambiente cada 9 s, persecución cada 1.6 s, movimiento cada
0.72 s). La música de menú, bosque, derrota y victoria se conserva sin cambios.

## 8. Pruebas y evidencias

| Evidencia | Resultado |
| --- | --- |
| `RaranesBuilder.BuildAll` | 71/71 comprobaciones OK |
| `ValidationRunner` | 17/17 clips de audio, sprites y dimensiones HD OK |
| PlayMode (`playmode-results5.xml`) | 6/6 aprobadas, 0 fallidas, 10.1 s |
| Capturas (`docs/capturas`) | 7 imágenes regeneradas |
| Build Windows | `Builds/Windows/Raranes.exe`, 123.2 MB, arrancada 8 s sin excepciones |
| `Player.log` | Sin excepciones ni `NullReferenceException` |

Duración de las pruebas PlayMode: captura/vida 2.57 s, escenas 2D 1.30 s, flujo de
menús 2.27 s, game over 1.45 s, contenido del nivel 0.21 s y victoria 2.18 s.

Capturas disponibles: `01_MainMenu` (sol ya circular), `02_Intro`, `03_Instructions`,
`04_Level01_inicio`, `05_Level01_centro` (Ssspencer, plataforma y abismo),
`06_LevelComplete` y `07_GameOver`.

## 9. Pendientes

- Prueba jugada manual: sensación de salto, cámara, legibilidad y mezcla de audio.
- Revisar el bosque en pantalla completa; el follaje sigue siendo generado y puede
  simplificarse si se busca un look más pictórico.
- Ajustar el tamaño de la cabeza de Ssspencer si se desea una silueta más amenazante
  en la capucha durante la persecución.
- Verificar la build en otros equipos/GPUs y en pantalla completa.
- Niveles 2–5: siguen definidos en el concepto y no implementados.

## 10. Siguiente etapa sugerida

1. Cerrar una prueba jugada manual y anotar ajustes de sensaciones y volúmenes.
2. Usar `SceneFactory` como plantilla para el Nivel 2 (bosque profundo), reutilizando
   el nuevo pipeline HD y el audio de Ssspencer.
3. Ampliar `GameManager` para progresión entre niveles y añadir selección de nivel.
4. Añadir guardado de progreso y, si se desea, sustituir el arte/audio generado por
   recursos finales.
5. Opcional: instalar *Pixel Perfect* y migrar el snapping propio de la cámara.

## 11. Estado de aceptación

- [x] Se conservan las 6 escenas, el flujo, el movimiento, las manzanas, el refugio,
      las vidas, la IA de Ssspencer, la pausa, las transiciones y la música.
- [x] El Nivel 1 mantiene su diseño y sus posiciones jugables.
- [x] El arte se regenera de forma reproducible y sin recursos externos.
- [x] Ssspencer tiene presencia visual y sonora coherente.
- [x] El abismo y el decorado ya no dejan huecos visuales evidentes.
- [x] La UI queda por encima de las plataformas.
- [x] 71/71 comprobaciones automáticas y 6/6 pruebas PlayMode.
- [x] Build Windows regenerada y arrancada sin excepciones.
- [x] Documentación y capturas actualizadas.
- [ ] Prueba jugada manual en el equipo objetivo (pendiente de la siguiente sesión).
