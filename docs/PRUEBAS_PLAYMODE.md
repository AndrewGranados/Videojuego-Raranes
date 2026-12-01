# Pruebas de ejecución (PlayMode) — Raranes: El último bocado

Última ejecución: 2026-11-30 22:14 (UTC-6)

**Resultado: 6/6 pruebas aprobadas, 0 fallidas.** Duración total: 10.1 s.
Evidencia XML completa: [`docs/PRUEBAS_PLAYMODE.xml`](PRUEBAS_PLAYMODE.xml).

Estas pruebas no son estructurales: cargan las escenas reales en modo Play, esperan
las transiciones con `SceneManager`, simulan entrada y comprueban el estado del
`GameManager`, del jugador, del enemigo y del HUD. Se ejecutan en lote con Unity
`6000.3.23f1`.

## Resultados

| # | Prueba | Qué comprueba | Duración | Resultado |
| --- | --- | --- | --- | --- |
| 1 | `Captura_Descuenta_Vida_Y_Reaparece` | Ssspencer captura a Nico → pierde 1 vida → reaparece en el spawn y las 3 manzanas se restauran | 2.57 s | OK |
| 2 | `Escenas_Son_2D_Con_Camara_Ortografica` | Las 6 escenas tienen cámara ortográfica, sin luces 3D y con Canvas activo | 1.30 s | OK |
| 3 | `Flujo_Menu_Intro_Instrucciones_Nivel` | Menú → Intro → Instrucciones → Nivel 1 usando los botones reales | 2.27 s | OK |
| 4 | `GameOver_Y_Reintento` | 3 capturas → Game Over → Reintentar → Nivel 1 con 3 vidas | 1.45 s | OK |
| 5 | `Nivel1_Contenido_Y_Encuadre` | Nivel 1 con 1 jugador, 1 enemigo, 3 manzanas, 2 escondites, refugio y HUD; Nico visible en el encuadre inicial | 0.21 s | OK |
| 6 | `Victoria_Lleva_A_LevelComplete` | 3 manzanas + refugio → pantalla de nivel completado | 2.18 s | OK |

## Correcciones que hicieron falta

- `SceneTransitionManager` ignoraba las peticiones de carga recibidas mientras había
  un fundido en curso. Se añadió una cola (`_queued`) que ejecuta la escena pendiente
  al terminar la transición; sin esto, los clics rápidos de los tests (y del jugador)
  se perdían.
- `RaranesEditorBootstrap` abría `MainMenu` al cargar el editor, incluso en modo
  `-runTests`, lo que bloqueaba la ejecución. Ahora detecta `-runTests`/`-testPlatform`
  y no interfiere.
- Los tests esperan 0.5 s reales tras cada transición antes de simular el siguiente
  clic, para respetar el fundido.

## Cómo ejecutarlas

```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.3.23f1\Editor\Unity.exe" `
  -batchmode `
  -projectPath "C:\Users\Aleks Andrew\Videojuego" `
  -runTests -testPlatform PlayMode `
  -testResults "C:\Users\ALEKSA~1\AppData\Local\Temp\opencode\playmode-results.xml" `
  -logFile "C:\Users\ALEKSA~1\AppData\Local\Temp\opencode\unity_playmode.log"
```

No se usa `-quit` con `-runTests`: el editor termina solo al acabar la suite. El
código de salida `0` indica que todas las pruebas pasaron.

Las pruebas viven en `Assets/Tests/PlayMode/` (`Raranes.PlayModeTests.asmdef` y
`RaranesPlayModeTests.cs`). Usan reflexión para acceder a los tipos del juego y no
dependen de referencias directas al ensamblado principal.
