using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using Raranes;

namespace Raranes.EditorTools
{
    /// <summary>
    /// Construye los prefabs reutilizables del juego (vista superior estilo Zelda).
    /// Nico, Ssspencer y Raranes usan los sprites mejorados de Assets/Art/Characters/&lt;Nombre&gt;/.
    /// </summary>
    public static class AssetFactory
    {
        public const string CharDir = "Assets/Art/Characters";
        public const string TopDownDir = "Assets/Art/TopDown";
        public const string AdditiveMatPath = TopDownDir + "/AdditiveGlow.mat";

        static Font _uiFont;

        public static Font UIFont
        {
            get
            {
                if (_uiFont == null)
                {
                    _uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                    if (_uiFont == null) _uiFont = Font.CreateDynamicFontFromOSFont("Arial", 16);
                }
                return _uiFont;
            }
        }

        public static void BuildPrefabs()
        {
            Directory.CreateDirectory("Assets/Prefabs/Core");
            Directory.CreateDirectory("Assets/Prefabs/Characters");
            Directory.CreateDirectory("Assets/Prefabs/Enemies");
            Directory.CreateDirectory("Assets/Prefabs/Items");
            Directory.CreateDirectory("Assets/Prefabs/Environment");
            AssetDatabase.Refresh();

            // Asegura que el arte top-down tenga su configuración de importación
            if (AssetDatabase.IsValidFolder(TopDownDir))
                AssetDatabase.ImportAsset(TopDownDir, ImportAssetOptions.ImportRecursive | ImportAssetOptions.ForceUpdate);
            foreach (string c in new[] { "Nico", "Ssspencer", "Raranes" })
                if (AssetDatabase.IsValidFolder($"{CharDir}/{c}"))
                    AssetDatabase.ImportAsset($"{CharDir}/{c}", ImportAssetOptions.ImportRecursive | ImportAssetOptions.ForceUpdate);

            GetAdditiveMaterial();
            BuildGameSystems();
            BuildPlayer();
            BuildEnemy();
            BuildApple();
            BuildHideSpot();
            BuildShelter();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("RARANES: prefabs creados.");
        }

        public static Sprite S(string path)
        {
            var s = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (s == null) Debug.LogError($"RARANES: falta el sprite {path}");
            return s;
        }
        public static Sprite TD(string name) => S($"{TopDownDir}/{name}.png");
        public static Sprite Char(string character, string file) => S($"{CharDir}/{character}/{file}.png");
        static AudioClip Clip(string path) => AssetDatabase.LoadAssetAtPath<AudioClip>(path);

        static Sprite[] CharFrames(string character, string prefix, params int[] idx)
        {
            var list = new List<Sprite>();
            foreach (int i in idx)
            {
                var s = Char(character, $"{prefix}_{i}");
                if (s != null) list.Add(s);
            }
            return list.ToArray();
        }

        static SpriteAnimation Anim(string name, Sprite[] frames, float fps, bool loop = true)
        {
            return new SpriteAnimation { name = name, frames = frames, fps = fps, loop = loop };
        }

        static void SavePrefab(GameObject go, string path)
        {
            PrefabUtility.SaveAsPrefabAsset(go, path);
            UnityEngine.Object.DestroyImmediate(go);
        }

        /// <summary>Material aditivo para luces falsas (luciérnagas, brillo de Nico en la madriguera).</summary>
        public static Material GetAdditiveMaterial()
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(AdditiveMatPath);
            if (mat != null) return mat;
            Shader sh = Shader.Find("Legacy Shaders/Particles/Additive");
            if (sh == null) sh = Shader.Find("Mobile/Particles/Additive");
            if (sh == null) sh = Shader.Find("Sprites/Default");
            mat = new Material(sh) { name = "AdditiveGlow" };
            Directory.CreateDirectory(TopDownDir);
            AssetDatabase.CreateAsset(mat, AdditiveMatPath);
            return mat;
        }

        public static SpriteRenderer AddSprite(Transform parent, string name, Sprite sprite, string layer, int order, Vector3 localPos)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingLayerName = layer;
            sr.sortingOrder = order;
            return sr;
        }

        static void BuildGameSystems()
        {
            GameObject go = new GameObject("GameSystems");
            GameManager gm = go.AddComponent<GameManager>();
            gm.menuSceneName = "MainMenu";
            gm.introSceneName = "Intro";
            gm.instructionsSceneName = "Instructions";
            gm.levelSceneName = "Level01_ElPequenoBosque";
            gm.gameOverSceneName = "GameOver";
            gm.levelCompleteSceneName = "LevelComplete";
            gm.nextLevelSceneName = "Level02_ElBosqueProfundo";
            gm.maxLives = 3;
            gm.bonusLifeCap = 4;
            gm.startingLevel = 1;
            gm.applesRequired = 3;

            AudioManager am = go.AddComponent<AudioManager>();
            am.menuMusic = Clip("Assets/Audio/Music/MenuMusic.wav");
            am.forestMusic = Clip("Assets/Audio/Music/ForestMusic.wav");
            am.gameOverMusic = Clip("Assets/Audio/Music/GameOverMusic.wav");
            am.victoryMusic = Clip("Assets/Audio/Music/VictoryMusic.wav");
            am.tensionMusic = Clip("Assets/Audio/Music/SnakeTension.wav");
            am.burrowMusic = Clip("Assets/Audio/Music/BurrowAmbience.wav");
            am.deepForestMusic = Clip("Assets/Audio/Music/DeepForestMusic.wav");
            am.deepTensionMusic = Clip("Assets/Audio/Music/DeepTension.wav");
            am.territoryMusic = Clip("Assets/Audio/Music/TerritoryMusic.wav");
            am.territoryTension = Clip("Assets/Audio/Music/TerritoryTension.wav");
            am.swampMusic = Clip("Assets/Audio/Music/SwampMusic.wav");
            am.swampTension = Clip("Assets/Audio/Music/SwampTension.wav");
            am.finalMusic = Clip("Assets/Audio/Music/FinalMusic.wav");
            am.finalTension = Clip("Assets/Audio/Music/FinalTension.wav");
            am.jumpSfx = Clip("Assets/Audio/SFX/Hop.wav");
            am.landSfx = Clip("Assets/Audio/SFX/Land.wav");
            am.appleSfx = Clip("Assets/Audio/SFX/Apple.wav");
            am.heartSfx = Clip("Assets/Audio/SFX/Heart.wav");
            am.fallSfx = Clip("Assets/Audio/SFX/Fall.wav");
            am.burrowSfx = Clip("Assets/Audio/SFX/Burrow.wav");
            am.detectSfx = Clip("Assets/Audio/SFX/Detect.wav");
            am.captureSfx = Clip("Assets/Audio/SFX/Capture.wav");
            am.winSfx = Clip("Assets/Audio/SFX/Win.wav");
            am.snakeAlertSfx = Clip("Assets/Audio/SFX/SnakeAlert.wav");
            am.snakeChaseSfx = Clip("Assets/Audio/SFX/SnakeChase.wav");
            am.snakeMoveSfx = Clip("Assets/Audio/SFX/SnakeMove.wav");
            am.snakeCaptureSfx = Clip("Assets/Audio/SFX/SnakeCapture.wav");
            am.snakeAmbientSfx = Clip("Assets/Audio/SFX/SnakeAmbient.wav");
            am.clickSfx = Clip("Assets/Audio/SFX/Click.wav");
            am.hurtSfx = Clip("Assets/Audio/SFX/Hurt.wav");

            go.AddComponent<SceneTransitionManager>();
            SavePrefab(go, "Assets/Prefabs/Core/GameSystems.prefab");
        }

        static void BuildPlayer()
        {
            GameObject go = new GameObject("Nico");
            go.tag = "Player";
            go.layer = RaranesBuilder.PlayerLayer;

            Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            // Collider solo en los pies (vista superior: pasa por detrás de las copas)
            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(0.7f, 0.32f);
            col.offset = new Vector2(0f, 0.16f);
            var noFriction = new PhysicsMaterial2D("SinFriccion") { friction = 0f, bounciness = 0f };
            string matPath = "Assets/Prefabs/Characters/SinFriccion.physicsMaterial2D";
            if (AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(matPath) == null) AssetDatabase.CreateAsset(noFriction, matPath);
            col.sharedMaterial = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(matPath);

            SpriteRenderer shadow = AddSprite(go.transform, "Sombra", TD("fx_shadow"), RaranesBuilder.SortingWorld, 0, new Vector3(0f, 0.06f, 0f));
            SpriteRenderer sr = AddSprite(go.transform, "Visual", Char("Nico", "nico_run_0"), RaranesBuilder.SortingWorld, 2, Vector3.zero);

            SpriteRenderer glow = AddSprite(go.transform, "Brillo", TD("fx_glow"), RaranesBuilder.SortingMidground, 900, new Vector3(0f, 0.6f, 0f));
            glow.sharedMaterial = GetAdditiveMaterial();
            glow.color = new Color(1f, 0.92f, 0.75f, 0.35f);
            glow.transform.localScale = Vector3.one * 2.2f;
            glow.gameObject.SetActive(false);

            SpriteAnimator anim = go.AddComponent<SpriteAnimator>();
            anim.target = sr;
            anim.defaultState = "Idle";
            anim.animations = new[]
            {
                Anim("Idle", CharFrames("Nico", "nico_run", 0), 1f),
                Anim("Walk", CharFrames("Nico", "nico_run", 0, 1, 2, 3, 4, 5, 6), 14f),
                Anim("Jump", CharFrames("Nico", "nico_jump", 1, 2), 9f, false),
                Anim("Fall", CharFrames("Nico", "nico_jump", 3, 4), 9f, false),
                Anim("Hurt", CharFrames("Nico", "nico_jump", 0), 6f, false),
                Anim("Hide", CharFrames("Nico", "nico_run", 0), 1f),
                Anim("Interact", CharFrames("Nico", "nico_interact", 0, 1), 6f, false)
            };

            PlayerController pc = go.AddComponent<PlayerController>();
            pc.spriteRenderer = sr;
            pc.animator = anim;
            pc.visual = sr.transform;
            pc.shadow = shadow.transform;
            pc.dust = BuildDust(go.transform);
            pc.moveSpeed = 5f;
            pc.hopDuration = 0.5f;
            pc.hopHeight = 0.6f;

            go.AddComponent<YSort>();
            SavePrefab(go, "Assets/Prefabs/Characters/Nico.prefab");
        }

        static ParticleSystem BuildDust(Transform parent)
        {
            var go = new GameObject("Polvo");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(0f, 0.05f, 0f);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.duration = 0.3f; main.loop = false; main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.25f, 0.45f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.6f, 1.6f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.12f, 0.26f);
            main.startColor = new Color(0.86f, 0.78f, 0.64f, 0.85f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 40;
            var emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 10) });
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.3f;
            var colorLife = ps.colorOverLifetime;
            colorLife.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                         new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
            colorLife.color = grad;
            var dust = TD("fx_dust");
            if (dust != null)
            {
                var sheet = ps.textureSheetAnimation;
                sheet.enabled = true;
                sheet.mode = ParticleSystemAnimationMode.Sprites;
                sheet.AddSprite(dust);
            }
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sortingLayerName = RaranesBuilder.SortingMidground;
            r.sortingOrder = 800;
            var m = AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");
            if (m != null) r.sharedMaterial = m;
            return ps;
        }

        static void BuildEnemy()
        {
            GameObject go = new GameObject("Ssspencer");
            go.layer = RaranesBuilder.EnemyLayer;

            Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(1.1f, 0.4f);
            col.offset = new Vector2(0f, 0.2f);

            SpriteRenderer shadow = AddSprite(go.transform, "Sombra", TD("fx_shadow"), RaranesBuilder.SortingWorld, 0, new Vector3(0f, 0.08f, 0f));
            shadow.transform.localScale = new Vector3(1.7f, 1.3f, 1f);
            SpriteRenderer sr = AddSprite(go.transform, "Visual", Char("Ssspencer", "snake_patrol_0"), RaranesBuilder.SortingWorld, 2, Vector3.zero);

            GameObject vision = new GameObject("VisionOrigin");
            vision.transform.SetParent(go.transform, false);
            vision.transform.localPosition = new Vector3(0f, 0.6f, 0f);

            SpriteAnimator anim = go.AddComponent<SpriteAnimator>();
            anim.target = sr;
            anim.defaultState = "Patrol";
            anim.animations = new[]
            {
                Anim("Patrol", CharFrames("Ssspencer", "snake_patrol", 0, 1, 2, 3, 4, 5, 6), 8f),
                Anim("Alert", CharFrames("Ssspencer", "snake_attack", 0, 1), 6f),
                Anim("Chase", CharFrames("Ssspencer", "snake_chase", 0, 1, 2, 3, 4), 12f),
                Anim("Capture", CharFrames("Ssspencer", "snake_attack", 2, 3), 8f, false)
            };

            EnemyAI ai = go.AddComponent<EnemyAI>();
            ai.spriteRenderer = sr;
            ai.animator = anim;
            ai.bodyCollider = col;
            ai.visionOrigin = vision.transform;
            ai.groundLayer = RaranesBuilder.GroundMask;
            ai.obstacleLayer = RaranesBuilder.GroundMask;
            ai.patrolSpeed = 1.3f;
            ai.chaseSpeed = 2.8f;
            ai.detectionRange = 5f;
            ai.fieldOfView = 360f;
            ai.loseInterestTime = 2f;
            ai.chaseDuration = 6f;
            ai.searchTime = 1.8f;
            ai.captureDistance = 0.85f;
            ai.captureCooldown = 2.5f;
            ai.leashRange = 8f;

            go.AddComponent<YSort>();
            SavePrefab(go, "Assets/Prefabs/Enemies/Ssspencer.prefab");
        }

        static void BuildApple()
        {
            GameObject go = new GameObject("Manzana");
            SpriteRenderer shadow = AddSprite(go.transform, "Sombra", TD("fx_shadow"), RaranesBuilder.SortingProps, 4, new Vector3(0f, -0.42f, 0f));
            shadow.transform.localScale = new Vector3(0.6f, 0.6f, 1f);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = TD("item_apple");
            sr.sortingLayerName = RaranesBuilder.SortingProps;
            sr.sortingOrder = 5;

            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.radius = 0.5f;
            col.offset = new Vector2(0f, -0.3f);
            col.isTrigger = true;

            AppleCollectible apple = go.AddComponent<AppleCollectible>();
            apple.spriteRenderer = sr;
            apple.trigger = col;

            SavePrefab(go, "Assets/Prefabs/Items/Manzana.prefab");
        }

        static void BuildHideSpot()
        {
            GameObject go = new GameObject("Escondite");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = TD("prop_bush");
            sr.sortingLayerName = RaranesBuilder.SortingWorld;
            sr.sortingOrder = 0;

            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(2.1f, 0.9f);
            col.offset = new Vector2(0f, 0.45f);
            col.isTrigger = true;

            go.AddComponent<HideSpot>();
            SavePrefab(go, "Assets/Prefabs/Environment/Escondite.prefab");
        }

        static void BuildShelter()
        {
            GameObject go = new GameObject("Refugio");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = TD("prop_refuge");
            sr.sortingLayerName = RaranesBuilder.SortingWorld;
            sr.sortingOrder = 0;

            // Paredes del refugio con hueco en la puerta
            var left = go.AddComponent<BoxCollider2D>();
            left.size = new Vector2(1.35f, 1.6f); left.offset = new Vector2(-1.25f, 0.8f);
            var right = go.AddComponent<BoxCollider2D>();
            right.size = new Vector2(1.35f, 1.6f); right.offset = new Vector2(1.25f, 0.8f);
            var back = go.AddComponent<BoxCollider2D>();
            back.size = new Vector2(1.2f, 1.0f); back.offset = new Vector2(0f, 1.3f);

            // Zona de entrega (puerta)
            GameObject door = new GameObject("Puerta");
            door.transform.SetParent(go.transform, false);
            door.transform.localPosition = new Vector3(0f, 0.15f, 0f);
            BoxCollider2D trigger = door.AddComponent<BoxCollider2D>();
            trigger.size = new Vector2(1.3f, 0.9f);
            trigger.isTrigger = true;
            door.AddComponent<ShelterZone>();

            GameObject label = new GameObject("Label");
            label.transform.SetParent(go.transform, false);
            label.transform.localPosition = new Vector3(0f, 3.5f, 0f);
            TextMesh tm = label.AddComponent<TextMesh>();
            tm.text = "REFUGIO";
            tm.font = UIFont;
            tm.fontSize = 48;
            tm.characterSize = 0.07f;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.color = PixelArt.Hex("#fff4d8");
            MeshRenderer mr = label.GetComponent<MeshRenderer>();
            mr.sharedMaterial = UIFont.material;
            mr.sortingLayerName = RaranesBuilder.SortingForeground;
            mr.sortingOrder = 20;

            SavePrefab(go, "Assets/Prefabs/Environment/Refugio.prefab");
        }
    }
}
