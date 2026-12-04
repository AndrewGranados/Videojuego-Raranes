# Pruebas de ejecución (PlayMode) — Raranes: El último bocado

Última ejecución: 2026-12-04 (UTC-6)

**Resultado: 12/12 pruebas aprobadas, 0 fallidas.** Duración total: 52.7 s.
Evidencia XML completa: [`docs/PRUEBAS_PLAYMODE.xml`](PRUEBAS_PLAYMODE.xml).

Estas pruebas no son estructurales: cargan las escenas reales en modo Play, esperan
las transiciones con `SceneManager`, simulan entrada y comprueban el estado del
`GameManager`, del jugador, del enemigo y del HUD. Se ejecutan en lote con Unity
`6000.3.23f1`.

## Resultados

| # | Prueba | Qué comprueba | Duración | Resultado |
| --- | --- | --- | --- | --- |
| 1 | `Captura_Descuenta_Vida_Y_Reaparece` | Ssspencer captura a Nico → pierde 1 vida → reaparece en el spawn | 2.99 s | OK |
| 2 | `Escenas_Son_2D_Con_Camara_Ortografica` | Las 9 escenas tienen cámara ortográfica, sin luces ni físicas 3D y con Canvas activo | 3.15 s | OK |
| 3 | `Flujo_Menu_Intro_Instrucciones_Nivel` | Menú → Intro → Instrucciones → Nivel 1 usando los botones reales | 2.50 s | OK |
| 4 | `GameOver_Y_Reintento` | 3 capturas → Game Over → Reintentar → Nivel 1 con 3 vidas | 1.92 s | OK |
| 5 | `Nivel1_Contenido_Y_Encuadre` | Nivel 1: jugador (sprite en su objeto Visual), enemigo, 3 manzanas, refugio; Nico en el encuadre inicial | 0.39 s | OK |
| 6 | `Nivel2_Cinco_Manzanas_Doble_Brinco_Y_Reinicio_Correcto` | Nivel 2: 5 manzanas, doble brinco y el Game Over reinicia el Nivel 2 | 2.06 s | OK |
| 7 | `Nivel2_Continua_Al_Siguiente_Nivel_Que_Exista` | Del Nivel 2 se continúa al Nivel 3 si existe; si no, al Nivel 4 | 0.90 s | OK |
| 8 | `Nivel4_Ocho_Manzanas_Y_Ssspencer_Sigue_Su_Ciclo` | Nivel 4: 8 manzanas, doble brinco, Ssspencer recorre sus madrigueras en orden (0 → 1 → 2) y la cueva oscura funciona como área | 20.76 s | OK |
| 9 | `Nivel5_La_Gran_Manzana_Desata_El_Frenesi` | Nivel 5: solo la Gran Manzana, último nivel; al tomarla la zarza se abre, Nico cae al inicio del camino de las zarzas (nuevo punto de reaparición) y Ssspencer entra en frenesí y lo persigue | 4.85 s | OK |
| 10 | `Selector_De_Niveles_Lleva_Directo_Al_Nivel_5` | Menú → Elegir nivel: el Día 3 solo se elige si existe, el 4 se elige sin pasar el 2, y el Día 5 abre el Nivel 5 con 3 vidas | 1.31 s | OK |
| 11 | `Tres_Capturas_Conservan_Manzanas_Y_Llevan_A_GameOver` | Las manzanas se conservan entre capturas; la tercera lleva a Game Over | 9.48 s | OK |
| 12 | `Victoria_Lleva_A_LevelComplete` | Todas las manzanas + refugio → pantalla de nivel completado | 2.37 s | OK |

## Correcciones que hicieron falta

- (2026-12-03) `Nivel1_Contenido_Y_Encuadre` buscaba el `SpriteRenderer` en la raíz de Nico;
  desde la vista superior el sprite está en su hijo `Visual`. Ahora lo busca en los hijos.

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
