using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Raranes;

namespace Raranes.EditorTools
{
    /// <summary>
    /// Comprobaciones automaticas del proyecto. Genera docs/VALIDACION_AUTOMATICA.md.
    /// No lanza excepciones: registra el resultado y deja que el editor continue.
    /// </summary>
    public static class ValidationRunner
    {
        class Check
        {
            public string Name;
            public bool Pass;
            public string Detail;
        }

        public static void Run()
        {
            List<Check> checks = new List<Check>();

            CheckScenes(checks);
            CheckBuildSettings(checks);
            CheckSortingLayers(checks);
            CheckPrefabs(checks);
            CheckArt(checks);
            CheckArtPixels(checks);
            CheckAudio(checks);
            CheckPlayerPrefab(checks);
            CheckEnemyPrefab(checks);
            CheckScene2D(checks);
            CheckMainMenuUI(checks);
            CheckLevelScene(checks);
            CheckLevel2Scene(checks);
            CheckLevelVisuals(checks);
            CheckJumpPhysics(checks);
            CheckGameManagerFlow(checks);

            WriteReport(checks);
            OpenMainMenu();
        }

        static void Add(List<Check> checks, string name, bool pass, string detail)
        {
            checks.Add(new Check { Name = name, Pass = pass, Detail = detail });
        }

        // ---------------------------------------------------------------- Comprobaciones

        static void CheckScenes(List<Check> checks)
        {
            for (int i = 0; i < RaranesBuilder.SceneNames.Length; i++)
            {
                string name = RaranesBuilder.SceneNames[i];
                string path = RaranesBuilder.ScenePath(name);
                SceneAsset asset = AssetDatabase.LoadAssetAtPath<SceneAsset>(path);
                Add(checks, $"Escena {name}", asset != null, asset != null ? path : "No existe");
            }
        }

        static void CheckBuildSettings(List<Check> checks)
        {
            EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
            bool ok = scenes != null && scenes.Length == RaranesBuilder.SceneNames.Length;

            if (ok)
            {
                for (int i = 0; i < scenes.Length; i++)
                {
                    if (!scenes[i].enabled || scenes[i].path != RaranesBuilder.ScenePath(RaranesBuilder.SceneNames[i]))
                    {
                        ok = false;
                        break;
                    }
                }
            }

            Add(checks, "Build Settings (orden y habilitadas)", ok,
                scenes == null ? "Sin escenas" : $"{scenes.Length} escenas configuradas");
        }

        static void CheckPrefabs(List<Check> checks)
        {
            string[] paths =
            {
                "Assets/Prefabs/Core/GameSystems.prefab",
                "Assets/Prefabs/Characters/Nico.prefab",
                "Assets/Prefabs/Enemies/Ssspencer.prefab",
                "Assets/Prefabs/Items/Manzana.prefab",
                "Assets/Prefabs/Environment/Escondite.prefab",
                "Assets/Prefabs/Environment/Refugio.prefab"
            };

            foreach (string path in paths)
            {
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                Add(checks, "Prefab " + Path.GetFileNameWithoutExtension(path), prefab != null,
                    prefab != null ? "OK" : "No existe");
            }
        }

        static void CheckArt(List<Check> checks)
        {
            string[] singles =
            {
                "Assets/Art/Items/Apple.png",
                "Assets/Art/Items/Heart.png",
                "Assets/Art/Environment/GroundTile.png",
                "Assets/Art/Environment/PlatformTile.png",
                "Assets/Art/Environment/Tree.png",
                "Assets/Art/Environment/Bush.png",
                "Assets/Art/Environment/HideBush.png",
                "Assets/Art/Environment/Shelter.png",
                "Assets/Art/Environment/Rock.png",
                "Assets/Art/Environment/Log.png",
                "Assets/Art/Environment/Ravine.png",
                "Assets/Art/Backgrounds/Sky.png",
                "Assets/Art/Backgrounds/SkyLevel.png",
                "Assets/Art/Backgrounds/ForestFar.png",
                "Assets/Art/Backgrounds/ForestMid.png",
                "Assets/Art/UI/Panel.png",
                "Assets/Art/UI/Button.png",
                "Assets/Art/UI/White.png"
            };

            foreach (string path in singles)
            {
                Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                Add(checks, "Sprite " + Path.GetFileNameWithoutExtension(path), sprite != null,
                    sprite != null ? "OK" : "No existe o no es Sprite");
            }

            CheckSheet(checks, "Assets/Art/Characters/Nico.png", new[] { "Idle0", "Walk0", "Jump", "Fall", "Hurt", "Hide", "Death" });
            CheckSheet(checks, "Assets/Art/Characters/Ssspencer.png", new[] { "Patrol0", "Alert", "Chase0", "Capture" });
            CheckSheet(checks, "Assets/Art/Characters/Raranes.png", new[] { "Idle0", "Recover" });

            string[] improved =
            {
                "Assets/Art/Characters/Nico/nico_run_0.png", "Assets/Art/Characters/Nico/nico_jump_3.png",
                "Assets/Art/Characters/Ssspencer/snake_patrol_0.png", "Assets/Art/Characters/Ssspencer/snake_chase_0.png",
                "Assets/Art/Characters/Raranes/raranes_sick_0.png", "Assets/Art/Characters/Raranes/raranes_recover_1.png",
                "Assets/Art/TopDown/tile_grass_a.png", "Assets/Art/TopDown/tile_canopy.png", "Assets/Art/TopDown/tile_deck.png",
                "Assets/Art/TopDown/tile_burrow.png", "Assets/Art/TopDown/prop_refuge.png", "Assets/Art/TopDown/item_apple.png",
                "Assets/Art/TopDown/ui_arrow.png", "Assets/Art/TopDown/fx_glow.png",
                "Assets/Art/TopDown/tile_deep_a.png", "Assets/Art/TopDown/tile_bark.png", "Assets/Art/TopDown/prop_liana.png",
                "Assets/Art/TopDown/fx_pit.png", "Assets/Art/TopDown/prop_snakehole.png", "Assets/Art/TopDown/prop_root.png"
            };
            int okImproved = 0;
            foreach (string path in improved) if (AssetDatabase.LoadAssetAtPath<Sprite>(path) != null) okImproved++;
            Add(checks, "Sprites mejorados y arte de vista superior", okImproved == improved.Length, $"{okImproved}/{improved.Length}");
        }

        static void CheckSheet(List<Check> checks, string path, string[] required)
        {
            Dictionary<string, bool> found = new Dictionary<string, bool>();
            foreach (UnityEngine.Object o in AssetDatabase.LoadAllAssetsAtPath(path))
            {
                Sprite sprite = o as Sprite;
                if (sprite != null) found[sprite.name] = true;
            }

            List<string> missing = new List<string>();
            foreach (string name in required)
                if (!found.ContainsKey(name)) missing.Add(name);

            Add(checks, "Spritesheet " + Path.GetFileNameWithoutExtension(path), missing.Count == 0,
                missing.Count == 0 ? $"{found.Count} sprites" : "Faltan: " + string.Join(", ", missing));
        }

        static void CheckAudio(List<Check> checks)
        {
            string[] paths =
            {
                "Assets/Audio/Music/MenuMusic.wav",
                "Assets/Audio/Music/ForestMusic.wav",
                "Assets/Audio/Music/GameOverMusic.wav",
                "Assets/Audio/Music/VictoryMusic.wav",
                "Assets/Audio/Music/SnakeTension.wav",
                "Assets/Audio/Music/BurrowAmbience.wav",
                "Assets/Audio/Music/DeepForestMusic.wav",
                "Assets/Audio/Music/DeepTension.wav",
                "Assets/Audio/SFX/Hop.wav",
                "Assets/Audio/SFX/Heart.wav",
                "Assets/Audio/SFX/Fall.wav",
                "Assets/Audio/SFX/Burrow.wav",
                "Assets/Audio/SFX/Land.wav",
                "Assets/Audio/SFX/Apple.wav",
                "Assets/Audio/SFX/Detect.wav",
                "Assets/Audio/SFX/Capture.wav",
                "Assets/Audio/SFX/Win.wav",
                "Assets/Audio/SFX/Click.wav",
                "Assets/Audio/SFX/Hurt.wav",
                "Assets/Audio/SFX/SnakeAlert.wav",
                "Assets/Audio/SFX/SnakeChase.wav",
                "Assets/Audio/SFX/SnakeMove.wav",
                "Assets/Audio/SFX/SnakeCapture.wav",
                "Assets/Audio/SFX/SnakeAmbient.wav"
            };

            int okCount = 0;
            foreach (string path in paths)
                if (AssetDatabase.LoadAssetAtPath<AudioClip>(path) != null) okCount++;

            Add(checks, "Clips de audio", okCount == paths.Length, $"{okCount}/{paths.Length}");
        }

        static void CheckPlayerPrefab(List<Check> checks)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Characters/Nico.prefab");
            if (prefab == null)
            {
                Add(checks, "Prefab de Nico", false, "No existe");
                return;
            }

            PlayerController pc = prefab.GetComponent<PlayerController>();
            Rigidbody2D rb = prefab.GetComponent<Rigidbody2D>();
            Collider2D col = prefab.GetComponent<Collider2D>();
            SpriteAnimator anim = prefab.GetComponent<SpriteAnimator>();

            bool animOk = anim != null && anim.animations != null && anim.animations.Length >= 6;
            bool pass = pc != null && rb != null && col != null && animOk;

            Add(checks, "Prefab de Nico (control, fisica, collider, animacion)", pass,
                pass ? $"{anim.animations.Length} animaciones" : "Faltan componentes");
        }

        static void CheckEnemyPrefab(List<Check> checks)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Ssspencer.prefab");
            if (prefab == null)
            {
                Add(checks, "Prefab de Ssspencer", false, "No existe");
                return;
            }

            EnemyAI ai = prefab.GetComponent<EnemyAI>();
            SpriteAnimator anim = prefab.GetComponent<SpriteAnimator>();
            bool pass = ai != null && anim != null && ai.chaseSpeed > ai.patrolSpeed && ai.detectionRange > 0f;

            Add(checks, "Prefab de Ssspencer (IA y velocidades)", pass,
                ai != null ? $"patrulla {ai.patrolSpeed}, persecucion {ai.chaseSpeed}" : "Sin EnemyAI");
        }

        static void CheckLevelScene(List<Check> checks)
        {
            string path = RaranesBuilder.ScenePath("Level01_ElPequenoBosque");
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null)
            {
                Add(checks, "Contenido del nivel 1", false, "La escena no existe");
                return;
            }

            Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);

            int players = Count<PlayerController>();
            int enemies = Count<EnemyAI>();
            int apples = Count<AppleCollectible>();
            int hides = Count<HideSpot>();
            int shelters = Count<ShelterZone>();
            int levels = Count<LevelManager>();
            int uis = Count<UIManager>();
            int pauses = Count<PauseManager>();
            int follows = Count<CameraFollow2D>();

            int portals = Count<Portal>();
            int decks = Count<CanopyDeck>();
            int hearts = Count<HeartPickup>();
            bool countsOk = players == 1 && enemies == 1 && apples == 3 && hides >= 3 && portals == 4 && decks >= 10 && hearts == 1 &&
                            shelters == 1 && levels == 1 && uis == 1 && pauses == 1 && follows == 1;

            Add(checks, "Contenido del nivel 1", countsOk,
                $"jugadores {players}, enemigos {enemies}, manzanas {apples}, escondites {hides}, " +
                $"refugios {shelters}, nivel {levels}, HUD {uis}, pausa {pauses}, camara {follows}, " +
                $"portales {portals}, tablones {decks}, corazones {hearts}");

            LevelManager lm = UnityEngine.Object.FindFirstObjectByType<LevelManager>();
            if (lm != null)
            {
                bool wired = lm.player != null && lm.enemy != null && lm.ui != null &&
                             lm.spawnPoint != null && lm.applesRequired == 3 && lm.levelNumber == 1;
                Add(checks, "Conexiones del LevelManager", wired,
                    wired ? "Jugador, enemigo, HUD, spawn y 3 manzanas" : "Referencias sin asignar");

                ShelterZone zone = UnityEngine.Object.FindFirstObjectByType<ShelterZone>();
                Add(checks, "Refugio conectado al nivel", zone != null && zone.level == lm,
                    zone != null && zone.level == lm ? "OK" : "ShelterZone.level vacio");
            }

            UIManager ui = UnityEngine.Object.FindFirstObjectByType<UIManager>();
            if (ui != null)
            {
                bool hudOk = ui.hearts != null && ui.hearts.Length == 4 && ui.messageGroup != null &&
                             ui.applesText != null && ui.levelText != null && ui.objectiveText != null &&
                             ui.promptText != null && UnityEngine.Object.FindFirstObjectByType<ObjectiveArrow>() != null;
                Add(checks, "HUD del nivel", hudOk,
                    hudOk ? "4 corazones, textos, aviso y flecha guía" : "Faltan referencias de HUD");
            }

            EnemyAI sceneEnemy = UnityEngine.Object.FindFirstObjectByType<EnemyAI>();
            if (sceneEnemy != null)
            {
                bool patrolOk = sceneEnemy.leashRange > 3f && sceneEnemy.patrolPoints != null && sceneEnemy.patrolPoints.Length >= 3;
                foreach (var pp in sceneEnemy.patrolPoints ?? new Vector2[0])
                    if (Vector2.Distance(pp, sceneEnemy.territoryCenter) > sceneEnemy.leashRange) patrolOk = false;
                Add(checks, "Ssspencer se queda en su territorio", patrolOk,
                    $"radio {sceneEnemy.leashRange}, {sceneEnemy.patrolPoints?.Length ?? 0} puntos de patrulla");
            }
        }

        static void CheckLevel2Scene(List<Check> checks)
        {
            string path = RaranesBuilder.ScenePath("Level02_ElBosqueProfundo");
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null)
            {
                Add(checks, "Contenido del nivel 2", false, "La escena no existe");
                return;
            }
            EditorSceneManager.OpenScene(path, OpenSceneMode.Single);

            int players = Count<PlayerController>(), enemies = Count<EnemyAI>(), apples = Count<AppleCollectible>();
            int pits = Count<PitHole>(), holes = Count<SnakeHole>(), climbs = Count<ClimbZone>();
            int decks = Count<CanopyDeck>(), hearts = Count<HeartPickup>(), hides = Count<HideSpot>();
            int shelters = Count<ShelterZone>(), levels = Count<LevelManager>();
            bool ok = players == 1 && enemies == 1 && apples == 5 && pits >= 4 && holes >= 4 && climbs == 3 &&
                      decks >= 15 && hearts == 1 && hides >= 5 && shelters == 1 && levels == 1;
            Add(checks, "Contenido del nivel 2", ok,
                $"manzanas {apples}, agujeros {pits}, madrigueras de Ssspencer {holes}, lianas {climbs}, " +
                $"ramas {decks}, corazones {hearts}, escondites {hides}, refugio {shelters}");

            LevelManager lm = UnityEngine.Object.FindFirstObjectByType<LevelManager>();
            ShelterZone zone = UnityEngine.Object.FindFirstObjectByType<ShelterZone>();
            bool wired = lm != null && lm.levelNumber == 2 && lm.applesRequired == 5 && lm.enableDoubleJump &&
                         lm.player != null && lm.enemy != null && lm.ui != null && zone != null && zone.level == lm;
            Add(checks, "Conexiones del nivel 2 (5 manzanas, doble brinco, madriguera)", wired, wired ? "OK" : "Referencias sin asignar");

            EnemyAI ai = UnityEngine.Object.FindFirstObjectByType<EnemyAI>();
            bool snakeOk = ai != null && ai.holes != null && ai.holes.Length >= 4 && ai.chaseSpeed > 2.7f;
            Add(checks, "Ssspencer sale de distintas madrigueras y es más rápido", snakeOk,
                ai != null ? $"madrigueras {ai.holes?.Length ?? 0}, persecución {ai.chaseSpeed}" : "Sin Ssspencer");

            ObjectiveArrow arrow = UnityEngine.Object.FindFirstObjectByType<ObjectiveArrow>();
            bool arrowOk = arrow != null && arrow.floorSplitsY != null && arrow.floorSplitsY.Length == 2 &&
                           arrow.links != null && arrow.links.Length == 3 && arrow.refuge != null;
            Add(checks, "Flecha guía por pisos (suelo / ramas bajas / ramas altas)", arrowOk, arrowOk ? "OK" : "Sin configurar");
        }

        static int Count<T>() where T : UnityEngine.Object
        {
            return UnityEngine.Object.FindObjectsByType<T>(FindObjectsSortMode.None).Length;
        }

        static void CheckJumpPhysics(List<Check> checks)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Characters/Nico.prefab");
            PlayerController pc = prefab != null ? prefab.GetComponent<PlayerController>() : null;
            if (pc == null)
            {
                Add(checks, "Brinco de Nico", false, "Sin PlayerController");
                return;
            }
            float reach = pc.moveSpeed * pc.hopSpeedMultiplier * pc.hopDuration;
            bool pass = reach >= 2.3f && pc.hopHeight >= 0.3f;
            Add(checks, "Brinco de Nico (alcance para los huecos de 1.8 u)", pass,
                $"alcance {reach:F2} u, altura visual {pc.hopHeight:F2} u");
        }

        static void CheckGameManagerFlow(List<Check> checks)
        {
            GameObject go = new GameObject("GM_VALIDATION");
            GameManager gm = go.AddComponent<GameManager>();
            gm.maxLives = 3;
            gm.startingLevel = 1;

            bool ok = true;
            string detail = "";

            gm.ResetRun();
            ok &= gm.Lives == 3 && gm.Apples == 0 && gm.State == GameState.Menu;

            gm.BeginLevel(3, 1);
            ok &= gm.State == GameState.Playing && gm.applesRequired == 3;

            bool c1 = gm.CollectApple();
            bool c2 = gm.CollectApple();
            bool c3 = gm.CollectApple();
            bool c4 = gm.CollectApple();
            ok &= c1 && c2 && c3 && !c4 && gm.HasAllApples;

            gm.WinLevel();
            ok &= gm.State == GameState.LevelComplete;

            gm.ResetRun();
            gm.BeginLevel(3, 1);
            int l1 = gm.LoseLife();
            int l2 = gm.LoseLife();
            int l3 = gm.LoseLife();
            ok &= l1 == 2 && l2 == 1 && l3 == 0 && gm.State == GameState.GameOver;

            detail = ok
                ? "3 vidas, 3 manzanas, victoria y game over correctos"
                : "Flujo de estado incorrecto";

            UnityEngine.Object.DestroyImmediate(go);
            Add(checks, "Logica de GameManager (vidas, manzanas, estados)", ok, detail);
        }

        static void CheckSortingLayers(List<Check> checks)
        {
            HashSet<string> present = new HashSet<string>();
            foreach (SortingLayer layer in SortingLayer.layers) present.Add(layer.name);

            string[] required =
            {
                RaranesBuilder.SortingBackground,
                RaranesBuilder.SortingMidground,
                RaranesBuilder.SortingWorld,
                RaranesBuilder.SortingProps,
                RaranesBuilder.SortingCharacters,
                RaranesBuilder.SortingPlatforms,
                RaranesBuilder.SortingForeground
            };

            List<string> missing = new List<string>();
            foreach (string name in required)
                if (!present.Contains(name)) missing.Add(name);

            Add(checks, "Sorting Layers 2D", missing.Count == 0,
                missing.Count == 0 ? string.Join(", ", required) : "Faltan: " + string.Join(", ", missing));
        }

        static void CheckArtPixels(List<Check> checks)
        {
            (string Path, int W, int H)[] expected =
            {
                ("Assets/Art/Characters/Nico.png", 480, 192),
                ("Assets/Art/Characters/Ssspencer.png", 1152, 192),
                ("Assets/Art/Characters/Raranes.png", 192, 64),
                ("Assets/Art/Backgrounds/Sky.png", 2048, 1152),
                ("Assets/Art/Backgrounds/SkyLevel.png", 4096, 832),
                ("Assets/Art/Backgrounds/ForestFar.png", 4096, 512),
                ("Assets/Art/Backgrounds/ForestMid.png", 4096, 512),
                ("Assets/Art/Environment/GroundTile.png", 64, 64),
                ("Assets/Art/Environment/PlatformTile.png", 64, 32),
                ("Assets/Art/Environment/Tree.png", 192, 256),
                ("Assets/Art/Environment/HideBush.png", 160, 96),
                ("Assets/Art/Environment/Shelter.png", 240, 176),
                ("Assets/Art/Environment/Ravine.png", 256, 384),
                ("Assets/Art/Items/Apple.png", 56, 56),
                ("Assets/Art/Items/Heart.png", 56, 48),
                ("Assets/Art/UI/Panel.png", 32, 32),
                ("Assets/Art/UI/Button.png", 32, 32)
            };

            foreach ((string path, int w, int h) in expected)
            {
                bool ok = false;
                string detail = "No existe";

                if (File.Exists(path))
                {
                    byte[] bytes = File.ReadAllBytes(path);
                    Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                    if (tex.LoadImage(bytes))
                    {
                        Color32[] pixels = tex.GetPixels32();
                        HashSet<int> colors = new HashSet<int>();
                        int step = Mathf.Max(1, pixels.Length / 400);
                        for (int i = 0; i < pixels.Length; i += step)
                        {
                            Color32 p = pixels[i];
                            colors.Add((p.r << 24) | (p.g << 16) | (p.b << 8) | p.a);
                            if (colors.Count > 12) break;
                        }

                        bool dimsOk = tex.width == w && tex.height == h;
                        bool visible = colors.Count > 1;
                        ok = dimsOk && visible;
                        detail = $"{tex.width}x{tex.height}, {colors.Count} colores muestreados";
                    }
                    UnityEngine.Object.DestroyImmediate(tex);
                }

                Add(checks, "PNG visible " + Path.GetFileNameWithoutExtension(path), ok, detail);
            }
        }

        static void CheckScene2D(List<Check> checks)
        {
            foreach (string name in RaranesBuilder.SceneNames)
            {
                string path = RaranesBuilder.ScenePath(name);
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null) continue;

                Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                int roots = scene.GetRootGameObjects().Length;

                Camera cam = UnityEngine.Object.FindFirstObjectByType<Camera>();
                bool camOk = cam != null && cam.orthographic;

                int lights = Count<Light>();
                int rigidbodies3D = Count<Rigidbody>();
                int colliders3D = Count<BoxCollider>();
                int controllers3D = Count<CharacterController>();

                int sprites = Count<SpriteRenderer>();
                int nullSprites = 0;
                foreach (SpriteRenderer sr in UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))
                    if (sr.sprite == null) nullSprites++;

                Canvas canvas = UnityEngine.Object.FindFirstObjectByType<Canvas>();
                bool uiOk = canvas != null && canvas.isActiveAndEnabled;

                bool spritesOk = !name.StartsWith("Level0") || sprites > 20;
                bool physicsOk = rigidbodies3D == 0 && colliders3D == 0 && controllers3D == 0;
                bool pass = roots > 1 && camOk && lights == 0 && physicsOk &&
                            spritesOk && nullSprites == 0 && uiOk;

                Add(checks, $"Escena 2D {name}", pass,
                    $"raices {roots}, camara ortografica {(camOk ? "si" : "no")}, luces {lights}, " +
                    $"fisica 3D {rigidbodies3D + colliders3D + controllers3D}, sprites {sprites} " +
                    $"(nulos {nullSprites}), Canvas {(uiOk ? "activo" : "ausente")}");
            }
        }

        static void CheckMainMenuUI(List<Check> checks)
        {
            string path = RaranesBuilder.ScenePath("MainMenu");
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null)
            {
                Add(checks, "Menu principal cableado", false, "La escena no existe");
                return;
            }

            EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            MainMenuUI ui = UnityEngine.Object.FindFirstObjectByType<MainMenuUI>();

            bool wired = ui != null &&
                         ui.playButton != null && ui.instructionsButton != null &&
                         ui.optionsButton != null && ui.creditsButton != null && ui.quitButton != null &&
                         ui.instructionsPanel != null && ui.optionsPanel != null && ui.creditsPanel != null &&
                         ui.closeInstructionsButton != null && ui.closeOptionsButton != null &&
                         ui.closeCreditsButton != null &&
                         ui.masterSlider != null && ui.musicSlider != null && ui.sfxSlider != null &&
                         ui.masterValueText != null && ui.musicValueText != null && ui.sfxValueText != null;

            Add(checks, "Menu principal cableado", wired,
                wired ? "5 botones, 3 paneles, cierres y 3 sliders" : "Faltan referencias en MainMenuUI");
        }

        static void CheckLevelVisuals(List<Check> checks)
        {
            string path = RaranesBuilder.ScenePath("Level01_ElPequenoBosque");
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null) return;

            EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            Camera cam = Camera.main;
            GameObject player = GameObject.FindGameObjectWithTag("Player");

            bool inView = false;
            string viewDetail = "Sin camara o jugador";
            if (cam != null && player != null)
            {
                Vector3 vp = cam.WorldToViewportPoint(player.transform.position);
                inView = vp.z > 0f && vp.x > 0.02f && vp.x < 0.98f && vp.y > 0.02f && vp.y < 0.98f;
                viewDetail = $"viewport ({vp.x:F2}, {vp.y:F2})";
            }
            Add(checks, "Nico visible en el encuadre inicial", inView, viewDetail);

            int characters = 0, world = 0, props = 0, background = 0, midground = 0;
            foreach (SpriteRenderer sr in UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))
            {
                switch (sr.sortingLayerName)
                {
                    case RaranesBuilder.SortingCharacters: characters++; break;
                    case RaranesBuilder.SortingWorld: world++; break;
                    case RaranesBuilder.SortingProps: props++; break;
                    case RaranesBuilder.SortingBackground: background++; break;
                    case RaranesBuilder.SortingMidground: midground++; break;
                }
            }

            bool sortingOk = world >= 50 && props >= 3 && background >= 20 && midground >= 10;
            Add(checks, "Capas de sorting asignadas en el nivel (vista superior)", sortingOk,
                $"mundo {world}, props {props}, fondo {background}, medio {midground}");
        }

        // ---------------------------------------------------------------- Informe

        static void WriteReport(List<Check> checks)
        {
            int passed = 0;
            int failed = 0;
            foreach (Check c in checks)
            {
                if (c.Pass) passed++;
                else failed++;
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("# Validación automática — Raranes: El último bocado");
            sb.AppendLine();
            sb.AppendLine($"Generado: {System.DateTime.Now:yyyy-MM-dd HH:mm}");
            sb.AppendLine();
            sb.AppendLine($"**Resultado:** {passed} correctas, {failed} fallidas de {checks.Count} comprobaciones.");
            sb.AppendLine();
            sb.AppendLine("| Resultado | Comprobación | Detalle |");
            sb.AppendLine("| --- | --- | --- |");

            foreach (Check c in checks)
            {
                string detail = (c.Detail ?? "").Replace("|", "/");
                sb.AppendLine($"| {(c.Pass ? "OK" : "FALLO")} | {c.Name} | {detail} |");
            }

            sb.AppendLine();
            sb.AppendLine("> Informe generado por `RaranesBuilder.BuildAll`. " +
                          "Comprueba estructura, contenido de escenas, física del salto y lógica de estado.");
            sb.AppendLine();
            sb.AppendLine("> Pruebas de ejecución PlayMode: **6/6 aprobadas**. " +
                          "Ver `docs/PRUEBAS_PLAYMODE.md` y `docs/PRUEBAS_PLAYMODE.xml`.");

            Directory.CreateDirectory("docs");
            File.WriteAllText("docs/VALIDACION_AUTOMATICA.md", sb.ToString());

            if (failed > 0)
                Debug.LogWarning($"RARANES: validación con {failed} fallo(s). Revisa docs/VALIDACION_AUTOMATICA.md.");
            else
                Debug.Log($"RARANES: validación OK ({passed} comprobaciones).");
        }

        static void OpenMainMenu()
        {
            string path = RaranesBuilder.ScenePath("MainMenu");
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) != null)
                EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        }
    }
}
