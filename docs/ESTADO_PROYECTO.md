# Estado del proyecto — Raranes: El último bocado

Última actualización: 2026-12-04

## Actualización 2026-12-04 (2) — Nivel 3: El pantano

- **Los 5 niveles son jugables**, en orden: 1 → 2 → 3 → 4 → 5. En el selector, el Día 3 ya
  se puede elegir; en los créditos dice "Los 5 niveles jugables".
- **Nivel 3:** 6 manzanas (una en el sauce hundido, zona oscura), agua que no se puede nadar,
  nenúfares que se hunden, lodo que hace lento a Nico, plantas carnívoras con ciclo visible
  y Ssspencer acechando desde el agua y el lodo. Atardecer violeta con niebla y luciérnagas.
  Cierre: huellas y mudas de Ssspencer → gancho al Día 4 (detalle en
  [`DISENO_NIVELES.md`](DISENO_NIVELES.md)).
- **Código nuevo:** `WaterZone`, `SinkingPad`, `MudZone`, `BitingPlant`; en `PlayerController`,
  `SpeedMultiplier` (lodo) y `Knockback` (mordida); `SwampArt.cs`; `SwampMusic`/`SwampTension`.
- **Validación:** 101/101 (contenido y conexiones del Nivel 3, manzanas/inicio/plantas en suelo
  firme, cada banda de agua se puede cruzar, flecha guía y zona oscura). **PlayMode:** 13/13.
- **Capturas:** `docs/capturas/23_*`–`28_*`.
- **Pendiente de prueba manual:** la dificultad de los cruces con doble brinco, el ritmo de las
  plantas del pasillo y si el lodo junto a las madrigueras se siente justo.

## Actualización 2026-12-04 — Selector de niveles

- El menú principal tiene **Elegir nivel**: un panel con los 5 días. Cada uno abre su nivel
  directo, con 3 vidas, sin jugar los anteriores; el Día 3 aparece como "próximamente" mientras
  no exista. Por defecto se pueden elegir todos los niveles que existen (para probar y presentar);
  con `MainMenuUI.onlyUnlockedLevels` se limita a los ya desbloqueados.
- **Validación:** 94/94. **PlayMode:** 12/12. **Captura:** `docs/capturas/22_MainMenu_elegir_nivel.png`.

## Actualización 2026-12-03 (2) — Nivel 5: La gran manzana

- **Niveles jugables:** 1, 2, 4 y **5 (La gran manzana, el último)**. Solo falta el Nivel 3
  (El pantano); mientras no exista, del Nivel 2 se continúa al 4. Del 4 se continúa al 5 y,
  tras el final del 5, el juego vuelve al menú.
- **Nivel 5:** fase 1, subir al árbol dorado combinando todas las mecánicas (agujeros,
  brincos, madrigueras, arbustos, lianas, doble brinco) hasta la Gran Manzana; fase 2, la rama
  se rompe, la zarza se abre y Ssspencer en **frenesí** persigue a Nico por el estrecho camino
  de las zarzas hasta la madriguera. Final con el diálogo y el texto de cierre de la propuesta
  (detalle en [`DISENO_NIVELES.md`](DISENO_NIVELES.md)).
- **Código nuevo:** `GreatAppleEscape.cs` (guion de la huida), estado `Frenzy` en `EnemyAI`
  (persigue viendo a Nico, si no sigue `frenzyPath`; ignora obstáculos bajos), `title` y
  `lastButton` en los finales de `LevelCompleteUI`, `singleAppleName` en `UIManager`
  ("consigue la Gran Manzana").
- **Validación:** 93/93 comprobaciones (5 nuevas del Nivel 5, incluida una búsqueda de
  caminos que confirma que la huida está cerrada en la fase 1 y abierta hasta la madriguera
  en la fase 2). **PlayMode:** 11/11 pruebas.
- **Capturas:** `docs/capturas/15_*`–`20_*` (Nivel 5) y `21_LevelComplete_final.png`.
- **Pendiente de prueba manual:** si la huida es justa (frenesí 4.6 contra 5 de Nico, 1.2 s
  de ventaja), la dificultad de las copas doradas y la mezcla de la música final.

## Actualización 2026-12-03 — Nivel 4: El territorio de Ssspencer

- **Niveles jugables:** 1 (El pequeño bosque), 2 (El bosque profundo) y **4 (El territorio
  de Ssspencer)**. El Nivel 3 (El pantano) y el Nivel 5 (La gran manzana) están pendientes.
  Mientras el 3 no exista, al terminar el Nivel 2 se continúa al 4; al terminar el 4 se
  vuelve al menú hasta que exista el 5.
- **Nivel 4:** 8 manzanas (2 en una cueva oscura), la grieta con dos puentes de piedra y un
  paso angosto de doble brinco, una muralla de rocas con dos pasos estrechos, la guarida de
  rocas con lianas y el mirador desde donde se ve el gran árbol dorado. Ssspencer recorre sus
  madrigueras siempre en el mismo orden y bloquea puentes y pasos (detalle en
  [`DISENO_NIVELES.md`](DISENO_NIVELES.md)).
- **Validación:** 85/85 comprobaciones (5 nuevas del Nivel 4). **PlayMode:** 10/10 pruebas.
- **Capturas:** `docs/capturas/08_*` (Nivel 2) y `09_*`–`14_*` (Nivel 4).
- **Pendiente de prueba manual:** cuánto tarda el ciclo de Ssspencer en sentirse justo (7 s
  por paso), la dificultad del paso angosto de la grieta y la mezcla de la música nueva.

*(El resto de este documento describe el estado del 2026-11-30, antes de la vista superior.)*

## Resumen

El proyecto arranca, compila sin errores y genera de forma reproducible todo su
contenido (arte, audio, prefabs y escenas). El **Nivel 1** está implementado de
principio a fin: menú principal, introducción narrativa, instrucciones, nivel
jugable, pantalla de nivel completado y game over, con pausa, vidas, manzanas,
persecución del enemigo y escondites.

La **validación automática** ([`VALIDACION_AUTOMATICA.md`](VALIDACION_AUTOMATICA.md))
pasa las **71 comprobaciones**. Además, las **6 pruebas PlayMode**
([`PRUEBAS_PLAYMODE.md`](PRUEBAS_PLAYMODE.md)) cargan las escenas reales y verifican
los flujos completos de juego. La build Windows (`Builds/Windows/Raranes.exe`) se
generó y se ejecutó sin excepciones.

Estas pruebas validan estructura, lógica y flujo; **no sustituyen una prueba jugada
manual** para valorar sensaciones, legibilidad o mezcla de audio (ver checklist).

## Implementado y verificado por código

| Sistema | Detalle | Estado |
| --- | --- | --- |
| Flujo de escenas | Menú → Intro → Instrucciones → Nivel 1 → Nivel completado / Game Over | Verificado |
| Vidas y manzanas | 3 vidas, 3 manzanas, reinicio y game over | Verificado |
| Movimiento y salto | Salto de ~2.65 u de altura y ~5.1 u de alcance horizontal | Verificado |
| Enemigo | Patrulla 17–29.5, alerta, persecución, búsqueda, retorno, captura | Verificado (componentes y configuración) |
| Escondites | Ocultar a Nico dentro del arbusto y perder el rastro del enemigo | Verificado (componentes) |
| Refugio | Inicio y meta; exige las 3 manzanas para completar | Verificado |
| Pausa | `Time.timeScale`, continuar, reiniciar, menú | Verificado (referencias) |
| Audio | 4 pistas de música y 13 efectos sintetizados (incluye 5 de Ssspencer) | Verificado (17/17 clips) |
| Arte | Spritesheets HD de Nico (11), Ssspencer (6), Raranes (3); entorno, fondos y UI | Verificado |
| Escenas | 6 escenas guardadas y ordenadas en Build Settings | Verificado |
| Capas y física | Capas 6/7/8 y máscara de suelo | Verificado |
| Sorting layers 2D | Background, Midground, World, Props, Characters, Platforms, Foreground | Verificado |
| Pixel snapping | Cámara redondeada a 1/64 unidad (PPU 64, arte ilustrado HD) | Verificado |
| Validación | 71/71 comprobaciones automáticas | Verificado |
| Pruebas PlayMode | 6/6 flujos sobre escenas reales | Verificado |
| Build Windows | `Builds/Windows/Raranes.exe` arranca y se cierra sin errores | Verificado |

## Verificado por pruebas de ejecución (PlayMode)

Estos flujos se ejecutan sobre las escenas reales y ya están cubiertos:

- [x] Menú → Intro → Instrucciones → Nivel 1 con los botones reales.
- [x] Captura → pérdida de vida → reaparición → manzanas restauradas.
- [x] Tres capturas → Game Over → Reintentar con 3 vidas.
- [x] Victoria (3 manzanas + refugio) → pantalla de nivel completado.
- [x] Las 6 escenas tienen cámara ortográfica, sin luces 3D y Canvas activo.
- [x] Nico visible en el encuadre inicial del Nivel 1.

Detalle y duraciones en [`PRUEBAS_PLAYMODE.md`](PRUEBAS_PLAYMODE.md).

## Pendiente de prueba manual

La lógica y la estructura están comprobadas, pero conviene jugar el nivel para
afinar sensaciones (no es posible validar "diversión", legibilidad visual ni mezcla
de audio solo con código):

- [ ] Comprobar que la cámara no muestra bordes vacíos al recorrer todo el nivel.
- [ ] Verificar que las 3 manzanas son alcanzables y que los saltos se sienten bien.
- [ ] Confirmar que Ssspencer no se queda atascado en bordes ni atraviesa el suelo.
- [ ] Revisar que los escondites ocultan correctamente y que el enemigo pierde el rastro.
- [ ] Revisar legibilidad de textos, botones y sliders a 1280×720 y en pantalla completa.
- [ ] Ajustar volúmenes por defecto (música/efectos) si hace falta.
- [ ] Revisar que no haya dobles `AudioListener` ni chasquidos al cambiar de escena.
- [ ] Jugar la build `Builds/Windows/Raranes.exe` en el equipo objetivo.

## Limitaciones conocidas

- Solo el **Nivel 1** es jugable. Los niveles 2–5 están descritos en el concepto
  (bosque profundo, pantano, territorio de Ssspencer y la gran manzana) pero no
  implementados.
- Las animaciones usan `SpriteAnimator` (reproductor propio por sprites) en lugar de
  Animator Controllers, para mantener los clips generados bajo control.
- El arte y el audio son **generados por código** (arte ilustrado HD sobre lienzo y
  WAV sintetizados), sin recursos externos. Es coherente y funcional, pero no sustituye
  a arte/audio finales.
- La UI usa uGUI legacy (`Text`, `Image`, `Button`, `Slider`) y la fuente integrada
  `LegacyRuntime.ttf`.
- Entrada por teclado clásico (`Input.GetKey`); no se usa el nuevo Input System.
- No hay guardado de partida persistente más allá de los volúmenes (PlayerPrefs).
- No se instaló el paquete *Pixel Perfect*; el snapping de cámara es propio
  (`CameraFollow2D`, PPU 64) y suficiente para este proyecto.
- Las pruebas PlayMode validan flujos y lógica, no la "sensación" de juego ni la
  legibilidad en todos los monitores.
- La build se probó con el backend disponible (D3D11 en esta sesión); no se validó en
  otras GPUs ni en pantalla completa.

## Diseño del Nivel 1 (referencia)

- Suelo en cuatro tramos con huecos de 2 y 3 unidades (top en `y = 0`).
- Plataformas en `x = 24` (top 2), `37` (top 1.5), `41` (top 3) y `45` (top 1.5).
- Manzanas en `(9, 0.65)`, `(24, 2.65)` y `(41, 3.65)`.
- Escondites en `x = 19.5` y `x = 44.5`; refugio en `x = 2`; aparición en `x = 4`.
- Ssspencer patrulla entre `x = 17` y `x = 29.5`.
- Cámara ortográfica 5.5 con límites `x ∈ [9.78, 50.22]`, `y ∈ [4.2, 5.0]`.

## Pruebas de ejecución (PlayMode)

Resultado: **6/6 aprobadas** en 10.1 s. Evidencia:
[`PRUEBAS_PLAYMODE.md`](PRUEBAS_PLAYMODE.md) y
[`PRUEBAS_PLAYMODE.xml`](PRUEBAS_PLAYMODE.xml).

| Prueba | Resultado |
| --- | --- |
| `Captura_Descuenta_Vida_Y_Reaparece` | OK (2.57 s) |
| `Escenas_Son_2D_Con_Camara_Ortografica` | OK (1.30 s) |
| `Flujo_Menu_Intro_Instrucciones_Nivel` | OK (2.27 s) |
| `GameOver_Y_Reintento` | OK (1.45 s) |
| `Nivel1_Contenido_Y_Encuadre` | OK (0.21 s) |
| `Victoria_Lleva_A_LevelComplete` | OK (2.18 s) |

## Build Windows

`Builds/Windows/Raranes.exe` (123.2 MB) generada con
`RaranesBuilder.BuildWindows`. Se arrancó durante 8 s y se cerró correctamente; el
`Player.log` no contiene excepciones.

## Cómo regenerar y validar

Menú **Raranes > Construir proyecto completo**, o por consola:

```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.3.23f1\Editor\Unity.exe" `
  -batchmode -quit `
  -projectPath "C:\Users\Aleks Andrew\Videojuego" `
  -executeMethod Raranes.EditorTools.RaranesBuilder.BuildAll `
  -logFile "C:\Users\ALEKSA~1\AppData\Local\Temp\opencode\unity_buildall.log"
```

El informe se escribe en `docs/VALIDACION_AUTOMATICA.md`.

Para capturas, pruebas PlayMode y build:

```powershell
# Capturas
& "C:\Program Files\Unity\Hub\Editor\6000.3.23f1\Editor\Unity.exe" `
  -batchmode -quit -projectPath "C:\Users\Aleks Andrew\Videojuego" `
  -executeMethod Raranes.EditorTools.RaranesPreviewRenderer.RenderAll `
  -logFile "C:\Users\ALEKSA~1\AppData\Local\Temp\opencode\unity_preview.log"

# PlayMode (sin -quit)
& "C:\Program Files\Unity\Hub\Editor\6000.3.23f1\Editor\Unity.exe" `
  -batchmode -projectPath "C:\Users\Aleks Andrew\Videojuego" `
  -runTests -testPlatform PlayMode `
  -testResults "C:\Users\ALEKSA~1\AppData\Local\Temp\opencode\playmode-results.xml" `
  -logFile "C:\Users\ALEKSA~1\AppData\Local\Temp\opencode\unity_playmode.log"

# Build Windows
& "C:\Program Files\Unity\Hub\Editor\6000.3.23f1\Editor\Unity.exe" `
  -batchmode -quit -projectPath "C:\Users\Aleks Andrew\Videojuego" `
  -executeMethod Raranes.EditorTools.RaranesBuilder.BuildWindows `
  -logFile "C:\Users\ALEKSA~1\AppData\Local\Temp\opencode\unity_build_windows.log"
```

## Siguientes pasos sugeridos

1. Prueba jugada manual y ajuste de sensaciones (velocidad, salto, cámara, volúmenes).
2. Convertir los niveles 2–5 en escenas usando `SceneFactory` como plantilla y
   ampliar `GameManager` para progresión entre niveles.
3. Añadir menú de selección de nivel y guardado de progreso.
4. Sustituir el arte/audio procedural por recursos finales si se desea.
5. Opcional: instalar *Pixel Perfect* y migrar el snapping propio al paquete oficial.
