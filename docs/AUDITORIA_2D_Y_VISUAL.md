# Auditoría 2D y visual — Raranes: El último bocado

Fecha: 2026-11-30. Motor: Unity `6000.3.23f1`.

## Resumen ejecutivo

El proyecto ya no es un conjunto de scripts sueltos: las 6 escenas se generan y se
guardan, el editor abre directamente el menú principal, el Nivel 1 se juega de
principio a fin y todo el contenido 2D está integrado en escenas reales.

Estado verificado:

- **71/71** comprobaciones automáticas de estructura y contenido
  ([`VALIDACION_AUTOMATICA.md`](VALIDACION_AUTOMATICA.md)).
- **6/6** pruebas PlayMode sobre las escenas reales
  ([`PRUEBAS_PLAYMODE.md`](PRUEBAS_PLAYMODE.md)).
- **Build Windows** generada y arrancada sin errores en `Builds/Windows/Raranes.exe`.

## Síntomas reportados y causa raíz

| Síntoma | Causa raíz | Corrección |
| --- | --- | --- |
| Al abrir el proyecto se veía una escena **Untitled** | Unity restauraba una escena vacía de la sesión anterior | `RaranesEditorBootstrap` detecta escena sin ruta al cargar el editor y abre `MainMenu` |
| Las escenas no parecían 2D | Cámaras sin configurar como ortográficas y contenido sin jerarquía de sorting layers | `SceneFactory` crea cámaras ortográficas con `PixelArt.PPU`, límites y `CameraFollow2D` |
| Fondos, personajes y props se tapaban entre sí | Todo usaba el sorting layer por defecto (`Default`) | Se añadieron 6 sorting layers con orden estable y se asignó cada objeto a la capa correcta |
| Textos de UI invisibles o sin contraste | Canvas en `ScreenSpaceOverlay` y textos sin contorno sobre fondos claros | Canvas a `ScreenSpaceCamera` en capa `Foreground`; `AddOutline` en títulos y textos del HUD |
| Árboles y arbustos gigantes tapaban el nivel | Escalas de decorado demasiado grandes | Escalas reducidas a 0.85–1.0 según el árbol |
| Capturas de preview sin textos | El renderer no rellenaba los textos de Intro/LevelComplete/GameOver y el Canvas Overlay no se veía en la cámara | `PopulatePreviewText`, conversión Overlay→ScreenSpaceCamera y restauración de sorting layer/orden |
| La build de previews fallaba al compilar | Error CS8076 por un condicional dentro de una cadena interpolada | Condicional entre paréntesis en `RaranesPreviewRenderer` |
| Unity se colgaba al ejecutar tests en lote | El bootstrap abría `MainMenu` durante `-runTests` | El bootstrap se desactiva si detecta `-runTests` o `-testPlatform` |
| Los tests de flujo fallaban por clics perdidos | `SceneTransitionManager` ignoraba cargas mientras `_busy` | Cola `_queued` que procesa la escena pendiente al acabar el fundido |
| El sol del menú se veía ovalado | `Sky.png` medía 2048×768 y se estiraba a 16:9 | Cielo de menús regenerado a 2048×1152 |
| Los huecos del suelo mostraban el fondo en vez de un abismo | No había decorado de profundidad en los saltos | Sprite `Ravine.png` colocado bajo los huecos `14–16` y `30–33` |
| Un árbol tapaba el hueco y un arbusto flotaba junto al borde | Decorado colocado sobre el vacío | `Tree3` movido a `x=34.8` y `Bush2` a `x=38.8` |
| La capa `Platforms` quedaba por encima de la UI | Se añadió al final de la lista de sorting layers | `RaranesBuilder` reordena las capas conocidas: `Platforms` antes de `Foreground` |
| Ssspencer no tenía presencia sonora | Solo existían los efectos genéricos | 5 WAV nuevos (alerta, persecución, movimiento, captura, ambiente) y disparadores en `EnemyAI` |

## Configuración 2D aplicada

- **Cámaras:** ortográficas, `orthographicSize = 5.5`, fondo sólido, sin luces 3D.
  `CameraFollow2D` limita el encuadre a `x ∈ [9.78, 50.22]`, `y ∈ [4.2, 5.0]`.
- **Píxeles:** `PixelArt.HD = 64` px por unidad; sprites ilustrados con
  `FilterMode.Bilinear` y sin compresión. Los elementos de UI conservan el pipeline
  anterior (`PixelArt.PPU = 16`, `FilterMode.Point`).
- **Pixel snapping:** el paquete *Pixel Perfect* no está instalado; `CameraFollow2D`
  redondea la posición de cámara a múltiplos de `1/64` unidad para evitar temblor.
- **Física:** solo `Rigidbody2D`/`Collider2D`; capas `Ground=6`, `Player=7`, `Enemy=8`
  y `GroundMask = 1 << 6`. No hay `Rigidbody` 3D ni luces.
- **UI:** uGUI legacy con Canvas en `ScreenSpaceCamera`, `sortingLayerName = Foreground`
  y `sortingOrder = 100 + índice`; escalado a 1280×720.

### Sorting layers

| Layer | uniqueID | Uso |
| --- | --- | --- |
| `Background` | 1000 | Cielo y bosque lejano |
| `Midground` | 1001 | Bosque medio |
| `World` | 1002 | Suelo, plataformas, refugio, árboles |
| `Props` | 1003 | Arbustos, rocas, troncos, manzanas |
| `Characters` | 1004 | Nico y Ssspencer |
| `Platforms` | 1006 | Plataformas que ocultan la capa superior de Ssspencer |
| `Foreground` | 1005 | Canvas/UI y etiqueta del refugio |

El orden de dibujo lo fija la posición en la lista, no el `uniqueID`: `Platforms` se
inserta antes de `Foreground` para tapar a los personajes sin cubrir el HUD.

Dentro de `World`, los árboles usan orden `-20` para quedar detrás del suelo; el
refugio usa orden `3`. En `Props`, el decorado usa orden `3` y las manzanas `5`.

## Escenas y contenido corregido

- **MainMenu:** título y subtítulo con contorno, 5 botones, 3 paneles y 3 sliders de
  audio; fondo con parallax en `Background`/`Midground`.
- **Intro / Instructions / LevelComplete / GameOver:** cámara ortográfica, Canvas
  visible y textos rellenados; botones conectados al `SceneTransitionManager`.
- **Level01_ElPequenoBosque:** suelo en 4 tramos con huecos, 4 plataformas, 3 manzanas,
  2 escondites, refugio, Ssspencer patrullando `x ∈ [17, 29.5]`, HUD con 3 corazones
  y pausa. 32 sprites activos, 0 referencias nulas.

## Validación y pruebas

- `ValidationRunner` comprueba escenas, Build Settings, prefabs, sprites, PNG visibles
  (dimensiones y variedad de color), audio, componentes, contenido del nivel, física
  del salto, lógica de `GameManager` y asignación de sorting layers.
- Las pruebas PlayMode cargan las escenas y verifican los flujos completos
  (menú→nivel, captura→vida→reaparición, game over→reintento, victoria→nivel
  completado).
- Build Windows de 123.2 MB; se ejecutó durante 8 s y se cerró correctamente. El
  `Player.log` no contiene excepciones (solo el aviso normal de `XInput1_3.dll`, que
  cae a `XInput9_1_0.dll`).

## Evidencia visual

Las capturas se regeneran con `RaranesPreviewRenderer.RenderAll` y están en
`docs/capturas/`:

| Archivo | Contenido |
| --- | --- |
| `01_MainMenu.png` | Menú principal con título, botones y sliders |
| `02_Intro.png` | Introducción narrativa con texto y botón |
| `03_Instructions.png` | Instrucciones y controles |
| `04_Level01_inicio.png` | Inicio del nivel: refugio, Nico y HUD |
| `05_Level01_centro.png` | Tramo central con plataformas, enemigo y manzanas |
| `06_LevelComplete.png` | Pantalla de nivel completado |
| `07_GameOver.png` | Pantalla de derrota con reintento |

## Limitaciones

- Solo el Nivel 1 es jugable; los niveles 2–5 están definidos pero no implementados.
- El arte y el audio son generados por código (arte ilustrado HD y WAV sintetizados),
  no recursos finales.
- No se instaló el paquete *Pixel Perfect*; el snapping es propio y suficiente para
  este proyecto, pero no sustituye al paquete oficial.
- Las pruebas automáticas validan lógica y flujo, no la "sensación" de juego, la
  legibilidad en todos los monitores ni la mezcla de audio.
- La build usa el backend gráfico disponible en el equipo (D3D11 en esta sesión);
  no se probó en otras GPUs.

## Comandos de verificación

```powershell
# Regenerar arte, audio, prefabs, escenas, validación e informe
& "C:\Program Files\Unity\Hub\Editor\6000.3.23f1\Editor\Unity.exe" `
  -batchmode -quit -projectPath "C:\Users\Aleks Andrew\Videojuego" `
  -executeMethod Raranes.EditorTools.RaranesBuilder.BuildAll `
  -logFile "C:\Users\ALEKSA~1\AppData\Local\Temp\opencode\unity_buildall.log"

# Regenerar capturas
& "C:\Program Files\Unity\Hub\Editor\6000.3.23f1\Editor\Unity.exe" `
  -batchmode -quit -projectPath "C:\Users\Aleks Andrew\Videojuego" `
  -executeMethod Raranes.EditorTools.RaranesPreviewRenderer.RenderAll `
  -logFile "C:\Users\ALEKSA~1\AppData\Local\Temp\opencode\unity_preview.log"

# Ejecutar pruebas PlayMode
& "C:\Program Files\Unity\Hub\Editor\6000.3.23f1\Editor\Unity.exe" `
  -batchmode -projectPath "C:\Users\Aleks Andrew\Videojuego" `
  -runTests -testPlatform PlayMode `
  -testResults "C:\Users\ALEKSA~1\AppData\Local\Temp\opencode\playmode-results.xml" `
  -logFile "C:\Users\ALEKSA~1\AppData\Local\Temp\opencode\unity_playmode.log"

# Generar build Windows
& "C:\Program Files\Unity\Hub\Editor\6000.3.23f1\Editor\Unity.exe" `
  -batchmode -quit -projectPath "C:\Users\Aleks Andrew\Videojuego" `
  -executeMethod Raranes.EditorTools.RaranesBuilder.BuildWindows `
  -logFile "C:\Users\ALEKSA~1\AppData\Local\Temp\opencode\unity_build_windows.log"
```
