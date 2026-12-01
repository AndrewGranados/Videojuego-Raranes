# Estado del proyecto — Raranes: El último bocado

Última actualización: 2026-11-30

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
