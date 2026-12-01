# Raranes: El último bocado

Videojuego 2D de aventura, exploración y plataformas. Nico, un pequeño conejo, debe
recolectar manzanas en el bosque y volver al refugio sin ser atrapado por Ssspencer,
la víbora que amenaza el camino, para alimentar a su amiga Raranes, que está enferma.

- **Motor:** Unity `6000.3.23f1` (2D, Input clásico).
- **Género:** aventura 2D con exploración, plataformas, recolección y evasión.
- **Estado:** Nivel 1 jugable completo (menú, intro, instrucciones, nivel, nivel
  completado y game over) con arte ilustrado HD y audio ambiental de Ssspencer.
  **71/71** comprobaciones automáticas, **6/6** pruebas PlayMode y build Windows
  generada. Niveles 2–5 definidos en el concepto, pendientes de implementar.

## Requisitos

- Unity Hub con el editor **6000.3.23f1** (o una versión 6 compatible).
- El proyecto usa los paquetes `com.unity.2d.sprite`, `com.unity.ugui` y
  `com.unity.test-framework`, ya declarados en `Packages/manifest.json`.

## Cómo abrir y jugar

1. Abre la carpeta del proyecto desde Unity Hub.
2. En la ventana **Project**, abre `Assets/Scenes/MainMenu.unity`.
3. Pulsa **Play**.

También puedes generar una compilación desde `File > Build Settings` (las 6 escenas
ya están añadidas y habilitadas en el orden correcto) o ejecutar directamente la
build incluida:

```powershell
.\Builds\Windows\Raranes.exe
```

La build se puede regenerar con el menú **Raranes > Generar build Windows** o por
consola (ver más abajo).

## Controles

| Acción | Teclas |
| --- | --- |
| Moverse | `A` / `D` o flechas izquierda/derecha |
| Saltar | `W`, flecha arriba o `Espacio` |
| Pausa | `Esc` |
| Avanzar diálogo | `Espacio`, `Enter` o botón **Siguiente** |
| Esconderse | entrar en un arbusto oscuro |

## Mecánicas del nivel 1

- Recolecta **3 manzanas** repartidas entre el suelo y las plataformas.
- Vuelve al **refugio** (x ≈ 2) una vez tengas las 3 manzanas.
- Ssspencer patrulla el tramo central y persigue a Nico si lo ve.
- Los arbustos oscuros te ocultan mientras permanezcas dentro.
- Si te atrapan, pierdes una vida y las manzanas se dispersan (vuelven a aparecer).
- Con **0 vidas** se muestra la pantalla de derrota; al reintentar se recuperan 3 vidas.

## Estructura

```
Assets/
  Editor/            Generadores y validación (solo editor)
    PixelArt.cs        Motor de dibujo procedural, sprites e importación
    PixelArtHD.cs      Arte ilustrado HD (personajes, escenario, fondos)
    SoundFactory.cs    Música y efectos sintetizados en WAV
    AssetFactory.cs    Prefabs (GameSystems, Nico, Ssspencer, manzana, escondite, refugio)
    SceneFactory.cs    Construcción de las 6 escenas y su UI
    RaranesBuilder.cs  Punto de entrada + capas + Build Settings
    ValidationRunner.cs Comprobaciones automáticas e informe
  Scripts/
    Core/      GameManager, AudioManager, SceneTransitionManager, cámara y parallax
    Player/    PlayerController, SpriteAnimator
    Enemies/   EnemyAI (patrulla, alerta, persecución, búsqueda, retorno)
    Gameplay/  AppleCollectible, HideSpot, ShelterZone
    Levels/    LevelManager
    UI/        Menús, HUD, pausa, intro, instrucciones, fin de nivel y game over
  Scenes/      MainMenu, Intro, Instructions, Level01_ElPequenoBosque,
               LevelComplete, GameOver
  Art/         Sprites ilustrados HD generados (personajes, escenario, fondos, UI)
  Audio/       Música y 13 efectos generados (incluye 5 de Ssspencer)
  Prefabs/     Prefabs reutilizables
  Tests/PlayMode/  Pruebas de ejecución sobre las escenas reales
Builds/Windows/  Build jugable (Raranes.exe)
docs/
  VALIDACION_AUTOMATICA.md  Informe generado por la validación
  PRUEBAS_PLAYMODE.md       Resultados de las 6 pruebas PlayMode
  PRUEBAS_PLAYMODE.xml      Evidencia XML de la última ejecución
  AUDITORIA_2D_Y_VISUAL.md  Causas, correcciones y evidencia visual
  ESTADO_PROYECTO.md        Estado detallado y limitaciones
  REPORTE_ITERACION_2_PULIDO.md  Informe de la iteración de pulido visual y ambiental
  capturas/                 Capturas renderizadas de las pantallas
```

## Regenerar todo el contenido

Todo el arte, audio, prefabs y escenas se pueden reconstruir de forma reproducible:

- Desde el editor: menú **Raranes > Construir proyecto completo**.
- Desde consola (batch mode):

```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.3.23f1\Editor\Unity.exe" `
  -batchmode -quit `
  -projectPath "C:\Users\Aleks Andrew\Videojuego" `
  -executeMethod Raranes.EditorTools.RaranesBuilder.BuildAll `
  -logFile "C:\Users\ALEKSA~1\AppData\Local\Temp\opencode\unity_buildall.log"
```

La construcción ejecuta: configuración de proyecto → arte → audio → prefabs →
escenas → Build Settings → validación → informe en `docs/VALIDACION_AUTOMATICA.md`.

### Capturas renderizadas

Menú **Raranes > Renderizar capturas**, o:

```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.3.23f1\Editor\Unity.exe" `
  -batchmode -quit `
  -projectPath "C:\Users\Aleks Andrew\Videojuego" `
  -executeMethod Raranes.EditorTools.RaranesPreviewRenderer.RenderAll `
  -logFile "C:\Users\ALEKSA~1\AppData\Local\Temp\opencode\unity_preview.log"
```

Las imágenes se guardan en `docs/capturas/`.

### Pruebas PlayMode

Menú **Window > General > Test Runner > PlayMode**, o por consola:

```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.3.23f1\Editor\Unity.exe" `
  -batchmode `
  -projectPath "C:\Users\Aleks Andrew\Videojuego" `
  -runTests -testPlatform PlayMode `
  -testResults "C:\Users\ALEKSA~1\AppData\Local\Temp\opencode\playmode-results.xml" `
  -logFile "C:\Users\ALEKSA~1\AppData\Local\Temp\opencode\unity_playmode.log"
```

No se añade `-quit`: el editor termina al acabar la suite. Resultado actual: **6/6**
aprobadas ([detalle](docs/PRUEBAS_PLAYMODE.md)).

### Build Windows

Menú **Raranes > Generar build Windows**, o:

```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.3.23f1\Editor\Unity.exe" `
  -batchmode -quit `
  -projectPath "C:\Users\Aleks Andrew\Videojuego" `
  -executeMethod Raranes.EditorTools.RaranesBuilder.BuildWindows `
  -logFile "C:\Users\ALEKSA~1\AppData\Local\Temp\opencode\unity_build_windows.log"
```

Genera `Builds/Windows/Raranes.exe`.

## Validación

`ValidationRunner` comprueba escenas, Build Settings, sorting layers, prefabs, sprites,
PNG visibles, audio, componentes del jugador y del enemigo, contenido y conexiones del
nivel, física del salto, asignación de capas de dibujo y el flujo de
vidas/manzanas/estados del `GameManager`. Resultado actual: **71/71**. Consulta el
informe en [`docs/VALIDACION_AUTOMATICA.md`](docs/VALIDACION_AUTOMATICA.md) y la
auditoría visual en [`docs/AUDITORIA_2D_Y_VISUAL.md`](docs/AUDITORIA_2D_Y_VISUAL.md).

## Créditos

Concepto original: proyecto académico (UTTT). Programación, arte pixel y audio
generados específicamente para este proyecto. Motor: Unity 2D.
