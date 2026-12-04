# Raranes: El último bocado

Videojuego 2D de aventura en **vista superior y mundo abierto** (estilo Zelda). Nico, un
pequeño conejo, debe recolectar manzanas en el bosque y volver al refugio sin ser atrapado
por Ssspencer, la víbora que amenaza el camino, para alimentar a su amiga Raranes, que
está enferma. Cada nivel es un día: Nico va cada vez más lejos y el bosque cambia.

- **Motor:** Unity `6000.3.23f1` (2D, Input clásico).
- **Género:** aventura 2D en vista superior: exploración libre, brincos, recolección y evasión.
- **Diseño de los 5 niveles:** [`docs/DISENO_NIVELES.md`](docs/DISENO_NIVELES.md).
- **Estado:** los **5 niveles jugables** (menú, intro, instrucciones, selector de niveles,
  nivel completado y game over). **101/101** comprobaciones automáticas y **14/14** pruebas
  PlayMode.
- **Documentación general del proyecto** (qué es, historia, mecánicas, tecnología,
  arquitectura, pruebas): [`docs/DOCUMENTACION_PROYECTO.md`](docs/DOCUMENTACION_PROYECTO.md).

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
| Moverse (8 direcciones) | `W` `A` `S` `D` o flechas |
| Brincar (troncos, piedras, huecos de las copas) | `Espacio` |
| Doble brinco (Nivel 2) | `Espacio` otra vez en el aire |
| Trepar lianas (Nivel 2) | `W` / `S` sobre la liana |
| Entrar / interactuar (madriguera) | `E` |
| Pausa | `Esc` |
| Avanzar diálogo | `Espacio`, `Enter` o botón **Siguiente** |
| Esconderse | entrar en un arbusto |

## Nivel 1 — El pequeño bosque (mundo abierto)

- El **refugio** está al centro; desde ahí se puede ir a cualquier lado.
- **3 manzanas** en 3 direcciones, en el orden que quieras:
  - **Oeste — prado:** zona tranquila; la manzana está rodeada de troncos (hay que brincar).
  - **Norte — copas de los árboles:** tablones y puentes sobre las copas; si pisas fuera
    de los tablones caes al suelo, pierdes una vida y vuelves al último tablón.
  - **Este — árbol de Ssspencer:** Ssspencer patrulla solo su territorio; escóndete en
    los arbustos si te ve.
- **Madriguera secreta** (sur del refugio, detrás de un arbusto): oscura, con luciérnagas
  y un **corazón extra**; es un atajo hasta el árbol de Ssspencer.
- Una **flecha** en el HUD apunta a la manzana más cercana y, con 3/3, al refugio.
- La luz pasa de la mañana a la tarde dorada conforme juntas manzanas.
- Al terminar, Raranes cuenta que hay que ir al **bosque profundo** (gancho al Nivel 2).

## Nivel 2 — El bosque profundo (tres pisos)

- Empieza y termina en la **madriguera de Nico**. Una zanja de práctica enseña el
  **doble brinco** (ahí no se pierden vidas).
- **5 manzanas:** 2 en el suelo (pasillo de agujeros y laberinto de raíces), 2 en las
  **ramas bajas** y 1 en la **copa más alta**. Se sube por **lianas** (`W`/`S`).
- **Agujeros:** pisarlos sin brincar cuesta una vida; las ramas altas piden doble brinco.
- **Ssspencer** es más rápido y **sale de distintas madrigueras** (avisa con temblor y
  polvo). No sube a las ramas.
- La flecha indica qué liana trepar cuando la manzana está en otro piso.
- Al terminar, Nico cuenta que vio un **pantano** desde la copa más alta (gancho al Nivel 3).
- En el menú aparece **Continuar: Día 2** cuando ya se desbloqueó.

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
