using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using Raranes;

namespace Raranes.EditorTools
{
    /// <summary>Construye los prefabs reutilizables del juego.</summary>
    public static class AssetFactory
    {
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

        static Sprite S(string path) => AssetDatabase.LoadAssetAtPath<Sprite>(path);
        static AudioClip Clip(string path) => AssetDatabase.LoadAssetAtPath<AudioClip>(path);

        static Dictionary<string, Sprite> LoadSheet(string path)
        {
            var dict = new Dictionary<string, Sprite>();
            foreach (UnityEngine.Object o in AssetDatabase.LoadAllAssetsAtPath(path))
            {
                Sprite s = o as Sprite;
                if (s != null) dict[s.name] = s;
            }
            return dict;
        }

        static Sprite[] Frames(Dictionary<string, Sprite> dict, params string[] names)
        {
            Sprite[] result = new Sprite[names.Length];
            for (int i = 0; i < names.Length; i++)
            {
                if (!dict.TryGetValue(names[i], out result[i]))
                    Debug.LogError($"RARANES: falta el sprite '{names[i]}'.");
            }
            return result;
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
            gm.maxLives = 3;
            gm.startingLevel = 1;
            gm.applesRequired = 3;

            AudioManager am = go.AddComponent<AudioManager>();
            am.menuMusic = Clip("Assets/Audio/Music/MenuMusic.wav");
            am.forestMusic = Clip("Assets/Audio/Music/ForestMusic.wav");
            am.gameOverMusic = Clip("Assets/Audio/Music/GameOverMusic.wav");
            am.victoryMusic = Clip("Assets/Audio/Music/VictoryMusic.wav");
            am.jumpSfx = Clip("Assets/Audio/SFX/Jump.wav");
            am.landSfx = Clip("Assets/Audio/SFX/Land.wav");
            am.appleSfx = Clip("Assets/Audio/SFX/Apple.wav");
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
            var nico = LoadSheet("Assets/Art/Characters/Nico.png");
            GameObject go = new GameObject("Nico");
            go.tag = "Player";
            go.layer = RaranesBuilder.PlayerLayer;

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = nico["Idle0"];
            sr.sortingLayerName = RaranesBuilder.SortingCharacters;
            sr.sortingOrder = 10;

            Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
            rb.gravityScale = 3f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            CapsuleCollider2D col = go.AddComponent<CapsuleCollider2D>();
            col.size = new Vector2(0.65f, 1.1f);
            col.offset = new Vector2(0f, 0.55f);
            col.direction = CapsuleDirection2D.Vertical;

            GameObject groundCheck = new GameObject("GroundCheck");
            groundCheck.transform.SetParent(go.transform, false);
            groundCheck.transform.localPosition = new Vector3(0f, 0.06f, 0f);

            SpriteAnimator anim = go.AddComponent<SpriteAnimator>();
            anim.target = sr;
            anim.defaultState = "Idle";
            anim.animations = new[]
            {
                Anim("Idle", Frames(nico, "Idle0", "Idle1"), 4f),
                Anim("Walk", Frames(nico, "Walk0", "Walk1", "Walk2", "Walk3"), 8f),
                Anim("Jump", Frames(nico, "Jump"), 8f, false),
                Anim("Fall", Frames(nico, "Fall"), 8f, false),
                Anim("Hurt", Frames(nico, "Hurt"), 6f, false),
                Anim("Hide", Frames(nico, "Hide"), 4f)
            };

            PlayerController pc = go.AddComponent<PlayerController>();
            pc.spriteRenderer = sr;
            pc.animator = anim;
            pc.groundCheck = groundCheck.transform;
            pc.groundLayer = RaranesBuilder.GroundMask;
            pc.moveSpeed = 6f;
            pc.jumpForce = 12.5f;
            pc.gravityScale = 3f;
            pc.groundCheckRadius = 0.14f;

            SavePrefab(go, "Assets/Prefabs/Characters/Nico.prefab");
        }

        static void BuildEnemy()
        {
            var snake = LoadSheet("Assets/Art/Characters/Ssspencer.png");
            GameObject go = new GameObject("Ssspencer");
            go.layer = RaranesBuilder.EnemyLayer;

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = snake["Patrol0"];
            sr.sortingLayerName = RaranesBuilder.SortingCharacters;
            sr.sortingOrder = 8;

            Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
            rb.gravityScale = 3f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(1.5f, 0.9f);
            col.offset = new Vector2(0f, 0.45f);

            GameObject vision = new GameObject("VisionOrigin");
            vision.transform.SetParent(go.transform, false);
            vision.transform.localPosition = new Vector3(0f, 1.1f, 0f);

            SpriteAnimator anim = go.AddComponent<SpriteAnimator>();
            anim.target = sr;
            anim.defaultState = "Patrol";
            anim.animations = new[]
            {
                Anim("Patrol", Frames(snake, "Patrol0", "Patrol1"), 5f),
                Anim("Alert", Frames(snake, "Alert"), 6f),
                Anim("Chase", Frames(snake, "Chase0", "Chase1"), 8f),
                Anim("Capture", Frames(snake, "Capture"), 6f, false)
            };

            EnemyAI ai = go.AddComponent<EnemyAI>();
            ai.spriteRenderer = sr;
            ai.animator = anim;
            ai.bodyCollider = col;
            ai.visionOrigin = vision.transform;
            ai.groundLayer = RaranesBuilder.GroundMask;
            ai.obstacleLayer = RaranesBuilder.GroundMask;
            ai.patrolLeftX = 17f;
            ai.patrolRightX = 29.5f;
            ai.patrolOrigin = new Vector2(23f, 0.1f);
            ai.patrolSpeed = 1.4f;
            ai.chaseSpeed = 2.6f;
            ai.detectionRange = 7f;
            ai.fieldOfView = 110f;
            ai.loseInterestTime = 2.5f;
            ai.chaseDuration = 7f;
            ai.searchTime = 1.6f;
            ai.captureDistance = 1.05f;
            ai.captureCooldown = 2.5f;
            ai.leashRange = 10f;

            SavePrefab(go, "Assets/Prefabs/Enemies/Ssspencer.prefab");
        }

        static void BuildApple()
        {
            GameObject go = new GameObject("Manzana");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = S("Assets/Art/Items/Apple.png");
            sr.sortingLayerName = RaranesBuilder.SortingProps;
            sr.sortingOrder = 5;

            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.radius = 0.4f;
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
            sr.sprite = S("Assets/Art/Environment/HideBush.png");
            sr.sortingLayerName = RaranesBuilder.SortingProps;
            sr.sortingOrder = 4;

            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(2f, 1.1f);
            col.offset = new Vector2(0f, 0.55f);
            col.isTrigger = true;

            go.AddComponent<HideSpot>();
            SavePrefab(go, "Assets/Prefabs/Environment/Escondite.prefab");
        }

        static void BuildShelter()
        {
            GameObject go = new GameObject("Refugio");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = S("Assets/Art/Environment/Shelter.png");
            sr.sortingLayerName = RaranesBuilder.SortingWorld;
            sr.sortingOrder = 3;

            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(2.4f, 2f);
            col.offset = new Vector2(0f, 1f);
            col.isTrigger = true;

            go.AddComponent<ShelterZone>();

            GameObject label = new GameObject("Label");
            label.transform.SetParent(go.transform, false);
            label.transform.localPosition = new Vector3(0f, 2.7f, 0f);

            TextMesh tm = label.AddComponent<TextMesh>();
            tm.text = "REFUGIO";
            tm.font = UIFont;
            tm.fontSize = 48;
            tm.characterSize = 0.08f;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.color = PixelArt.Hex("#f4e4c1");

            MeshRenderer mr = label.GetComponent<MeshRenderer>();
            mr.sharedMaterial = UIFont.material;
            mr.sortingLayerName = RaranesBuilder.SortingForeground;
            mr.sortingOrder = 20;

            SavePrefab(go, "Assets/Prefabs/Environment/Refugio.prefab");
        }
    }
}
