using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
using Raranes;

namespace Raranes.EditorTools
{
    /// <summary>
    /// Nivel 1 — El pequeño bosque, en vista superior (mundo abierto estilo Zelda).
    ///
    ///                     COPAS (tablones, puentes y huecos)  🍎2   mirador → bosque profundo
    ///                 rampa NO ──────────────────────────────── rampa NE
    ///  PRADO (oeste) 🍎1 ─────────── REFUGIO (centro) ─────────── ÁRBOL DE SSSPENCER (este) 🍎3
    ///                                arbusto secreto ↓                ↑ salida
    ///                     MADRIGUERA SECRETA (oscura, luciérnagas, ❤ extra) — atajo
    /// </summary>
    public static partial class SceneFactory
    {
        // ------------------------------------------------------------ constantes del mapa
        static readonly Vector2 WorldMin = new Vector2(-32f, -24f);
        static readonly Vector2 WorldMax = new Vector2(32f, 30f);
        const float CanopyY = 10.6f;                 // borde sur de las copas
        const float LadderWX = -18f, LadderEX = 17f; // rampas
        const float BurrowY = -80f;                  // la madriguera vive "debajo" del mapa
        static readonly Vector2 BurrowMin = new Vector2(-4f, -86f);
        static readonly Vector2 BurrowMax = new Vector2(28f, -71f);
        static readonly Vector2 TreeCenter = new Vector2(21f, 1f);
        static readonly Vector2 MeadowApple = new Vector2(-21f, -1f);

        const int OrderGrass = 0, OrderCanopyFloor = 5, OrderPath = 20;
        const int OrderDeckShadow = 40, OrderDeck = 50, OrderBridge = 60, OrderOnDeck = 70;

        static System.Random _rng;
        static readonly List<Vector2> _pathPts = new List<Vector2>();
        static Transform _objects;

        static float R(float a, float b) => a + (float)_rng.NextDouble() * (b - a);

        static void BuildLevel01TopDown()
        {
            _rng = new System.Random(7);
            _pathPts.Clear();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            AddGameSystems();
            AddMusicCue("Assets/Audio/Music/ForestMusic.wav");
            Camera cam = CreateCamera(new Color(0.36f, 0.6f, 0.3f), 6f, new Vector3(0f, 0f, -10f));

            GameObject world = new GameObject("World");
            _objects = new GameObject("Objetos").transform;
            _objects.SetParent(world.transform, false);

            // --- Suelo (tilemaps)
            BuildTilemaps(world.transform, out Tilemap ground, out Tilemap canopy, out Tilemap burrowFloor, out Tilemap burrowWalls);

            // --- Áreas
            LevelArea forest = new GameObject("Área: Bosque").AddComponent<LevelArea>();
            forest.transform.SetParent(world.transform, false);
            forest.displayName = "El pequeño bosque";
            forest.worldMin = WorldMin; forest.worldMax = WorldMax;
            forest.music = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Music/ForestMusic.wav");

            LevelArea burrow = new GameObject("Área: Madriguera").AddComponent<LevelArea>();
            burrow.transform.SetParent(world.transform, false);
            burrow.displayName = "Madriguera secreta";
            burrow.worldMin = BurrowMin; burrow.worldMax = BurrowMax;
            burrow.music = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Music/BurrowAmbience.wav");
            burrow.dark = true;
            burrow.playerTint = new Color(0.72f, 0.7f, 0.82f);
            burrow.firstVisitMessage = "Una madriguera secreta... Las luciérnagas iluminan el camino.";

            // --- Caminos
            var paths = new GameObject("Caminos").transform; paths.SetParent(world.transform, false);
            PathLine(paths, new Vector2(0f, -1.0f), new Vector2(0f, -4f));
            PathLine(paths, new Vector2(-2.4f, -0.6f), new Vector2(-8f, -0.4f), new Vector2(-13.5f, -1.0f), new Vector2(-17f, -1.2f));
            PathLine(paths, new Vector2(2.4f, -0.6f), new Vector2(8f, -0.2f), new Vector2(12.5f, 0.3f), new Vector2(15.5f, 0.4f));
            PathLine(paths, new Vector2(-1.5f, 2.8f), new Vector2(-7f, 5f), new Vector2(-13.5f, 7.4f), new Vector2(LadderWX, 8.8f));
            PathLine(paths, new Vector2(1.5f, 2.8f), new Vector2(7.5f, 5f), new Vector2(13f, 7.4f), new Vector2(LadderEX, 8.8f));

            // --- Zonas
            Transform refugeDoor = BuildRefugeZone(world.transform, out ShelterZone shelterZone);
            BuildMeadow();
            BuildCanopy(world.transform);
            BuildTreeZone(world.transform);
            Transform exitHint = BuildBurrow(world.transform, forest, burrow);
            burrow.exitHint = exitHint;
            BuildForestFill();
            BuildDecoration();
            BuildBounds(world.transform);

            // --- Jugador
            GameObject spawn = new GameObject("SpawnPoint");
            spawn.transform.SetParent(world.transform, false);
            spawn.transform.position = new Vector3(0f, -1.7f, 0f);

            GameObject player = InstantiatePrefab("Assets/Prefabs/Characters/Nico.prefab", spawn.transform.position, world.transform);
            player.name = "Nico";
            PlayerController pc = player.GetComponent<PlayerController>();
            pc.spawnPoint = spawn.transform;

            // --- Ssspencer
            GameObject enemy = InstantiatePrefab("Assets/Prefabs/Enemies/Ssspencer.prefab", new Vector3(TreeCenter.x, TreeCenter.y - 0.5f, 0f), world.transform);
            enemy.name = "Ssspencer";
            EnemyAI ai = enemy.GetComponent<EnemyAI>();
            ai.player = player.transform;
            ai.territoryCenter = TreeCenter;
            ai.leashRange = 8f;
            ai.patrolPoints = new[]
            {
                TreeCenter + new Vector2(-3.5f, -2.5f), TreeCenter + new Vector2(3.5f, -3.5f),
                TreeCenter + new Vector2(4f, 3.5f), TreeCenter + new Vector2(-2.5f, 4f)
            };

            // --- Manzanas (3 direcciones distintas)
            GameObject applesRoot = new GameObject("Apples");
            applesRoot.transform.SetParent(world.transform, false);
            CreateApple(applesRoot.transform, new Vector3(MeadowApple.x, MeadowApple.y + 0.55f, 0f));
            CreateApple(applesRoot.transform, new Vector3(1.6f, 21.4f, 0f));
            CreateApple(applesRoot.transform, new Vector3(TreeCenter.x + 1.6f, TreeCenter.y - 2.4f, 0f));

            // --- Cámara
            CameraFollow2D follow = cam.gameObject.AddComponent<CameraFollow2D>();
            follow.target = player.transform;
            follow.smoothTime = 0.16f;
            follow.offset = new Vector2(0f, 0.5f);
            follow.lookAhead = 1.4f;
            follow.pixelSnap = false;
            follow.useBounds = true;
            float halfH = 6f, halfW = 6f * 16f / 9f;
            follow.minX = WorldMin.x + halfW; follow.maxX = WorldMax.x - halfW;
            follow.minY = WorldMin.y + halfH; follow.maxY = WorldMax.y - halfH;
            cam.transform.position = new Vector3(0f, -1.2f, -10f);

            // --- HUD, pausa y nivel
            Canvas canvas = CreateCanvas("LevelCanvas", 10);
            BuildLevelHud(canvas, out UIManager ui, out PauseManager pause);
            pause.gameObject.SetActive(true);
            var arrow = canvas.GetComponentInChildren<ObjectiveArrow>(true);
            if (arrow != null) { arrow.player = player.transform; arrow.refuge = refugeDoor; }

            var areas = new GameObject("AreaManager").AddComponent<AreaManager>();
            areas.startArea = forest;
            areas.player = pc;
            areas.cameraFollow = follow;
            areas.ui = ui;
            var glow = player.transform.Find("Brillo");
            if (glow != null) areas.playerGlow = glow.gameObject;

            GameObject lmGo = new GameObject("LevelManager");
            LevelManager lm = lmGo.AddComponent<LevelManager>();
            lm.levelNumber = 1;
            lm.levelDisplayName = "El pequeño bosque";
            lm.applesRequired = 3;
            lm.killY = -9999f;
            lm.player = pc;
            lm.enemy = ai;
            lm.ui = ui;
            lm.spawnPoint = spawn.transform;
            lm.introLines = new[]
            {
                "Nico: Tres manzanas para Raranes... ¡y volver antes de que anochezca!",
                "Nico: El prado del oeste es tranquilo. Buen lugar para empezar.",
                "La flecha de arriba señala la manzana más cercana."
            };
            lm.winMessage = "¡Lo lograste! Nico vuelve al refugio antes de que anochezca.";
            shelterZone.level = lm;

            SaveScene(scene, "Level01_ElPequenoBosque");
        }

        // ================================================================== helpers

        static Sprite TDS(string name) => S($"{AssetFactory.TopDownDir}/{name}.png");

        static SpriteRenderer Prop(string name, string sprite, Vector2 pos, float scale = 1f, bool flip = false, Transform parent = null)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent != null ? parent : _objects, false);
            go.transform.position = pos;
            go.transform.localScale = new Vector3(scale, scale, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = TDS(sprite);
            sr.flipX = flip;
            sr.sortingLayerName = RaranesBuilder.SortingWorld;
            sr.sortingOrder = YSort.OrderFor(pos.y);
            return sr;
        }

        static BoxCollider2D Footprint(SpriteRenderer sr, float width, float height)
        {
            var box = sr.gameObject.AddComponent<BoxCollider2D>();
            float s = sr.transform.localScale.x;
            box.size = new Vector2(width / s, height / s);
            box.offset = new Vector2(0f, height * 0.5f / s);
            return box;
        }

        static void Low(Component c) => c.gameObject.AddComponent<LowObstacle>();

        static void Tree(Vector2 pos, float scale = 1f)
        {
            bool pine = _rng.NextDouble() < 0.35;
            var sr = Prop(pine ? "Pino" : "Árbol", pine ? "prop_pine" : "prop_tree", pos, scale, _rng.NextDouble() < 0.5);
            Footprint(sr, 0.55f * scale, 0.4f * scale);
        }

        static SpriteRenderer Tiled(string name, string sprite, Vector2 center, Vector2 size, string layer, int order, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = center;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = TDS(sprite);
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.tileMode = SpriteTileMode.Continuous;
            sr.size = size;
            sr.sortingLayerName = layer;
            sr.sortingOrder = order;
            return sr;
        }

        static BoxCollider2D Wall(string name, Vector2 center, Vector2 size, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var c = go.AddComponent<BoxCollider2D>();
            c.offset = center; c.size = size;
            return c;
        }

        static T Trigger<T>(string name, Vector2 center, Vector2 size, Transform parent) where T : Component
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = center;
            var c = go.AddComponent<BoxCollider2D>();
            c.size = size; c.isTrigger = true;
            return go.AddComponent<T>();
        }

        static StoryTrigger Story(string name, Vector2 center, Vector2 size, Transform parent, params string[] lines)
        {
            var t = Trigger<StoryTrigger>(name, center, size, parent);
            t.lines = lines;
            return t;
        }

        static float DistToPath(Vector2 p)
        {
            float best = float.MaxValue;
            foreach (var q in _pathPts) best = Mathf.Min(best, (p - q).sqrMagnitude);
            return Mathf.Sqrt(best);
        }

        static Tile MakeTile(string sprite, bool collider = false)
        {
            string dir = "Assets/Art/TopDown/Tiles";
            if (!AssetDatabase.IsValidFolder(dir)) AssetDatabase.CreateFolder("Assets/Art/TopDown", "Tiles");
            string path = $"{dir}/{sprite}{(collider ? "_col" : "")}.asset";
            var tile = AssetDatabase.LoadAssetAtPath<Tile>(path);
            if (tile == null) { tile = ScriptableObject.CreateInstance<Tile>(); AssetDatabase.CreateAsset(tile, path); }
            tile.sprite = TDS(sprite);
            tile.colliderType = collider ? Tile.ColliderType.Grid : Tile.ColliderType.None;
            EditorUtility.SetDirty(tile);
            return tile;
        }

        static Tilemap NewTilemap(Transform grid, string name, int order, Color tint)
        {
            var go = new GameObject(name);
            go.transform.SetParent(grid, false);
            var tm = go.AddComponent<Tilemap>();
            tm.color = tint;
            var r = go.AddComponent<TilemapRenderer>();
            r.sortingLayerName = RaranesBuilder.SortingBackground;
            r.sortingOrder = order;
            return tm;
        }

        // ================================================================== suelo

        static readonly List<Vector2Int> _burrowFloorCells = new List<Vector2Int>();

        static void BuildTilemaps(Transform world, out Tilemap ground, out Tilemap canopy, out Tilemap burrowFloor, out Tilemap burrowWalls)
        {
            var grid = new GameObject("Grid").AddComponent<Grid>();
            grid.transform.SetParent(world, false);

            ground = NewTilemap(grid.transform, "Pasto", OrderGrass, Color.white);
            canopy = NewTilemap(grid.transform, "Copas", OrderCanopyFloor, Color.white);
            Color dark = new Color(0.42f, 0.38f, 0.5f);
            burrowFloor = NewTilemap(grid.transform, "Madriguera - suelo", OrderGrass, dark);
            burrowWalls = NewTilemap(grid.transform, "Madriguera - paredes", OrderGrass + 1, dark * 0.85f);
            burrowWalls.gameObject.AddComponent<TilemapCollider2D>();

            Tile a = MakeTile("tile_grass_a"), b = MakeTile("tile_grass_b"), c = MakeTile("tile_grass_c");
            Tile leaves = MakeTile("tile_canopy");
            for (int x = (int)WorldMin.x - 8; x < (int)WorldMax.x + 8; x++)
                for (int y = (int)WorldMin.y - 8; y < (int)WorldMax.y + 8; y++)
                {
                    var cell = new Vector3Int(x, y, 0);
                    if (y >= Mathf.CeilToInt(CanopyY)) { canopy.SetTile(cell, leaves); continue; }
                    double r = _rng.NextDouble();
                    ground.SetTile(cell, r < 0.8 ? a : (r < 0.9 ? b : c));
                }

            // Madriguera: suelo = unión de cuartos y túneles; paredes = borde alrededor
            _burrowFloorCells.Clear();
            var rects = new[]
            {
                new RectInt(-2, (int)BurrowY - 2, 5, 5),   // entrada
                new RectInt(3, (int)BurrowY - 1, 6, 3),    // túnel 1
                new RectInt(9, (int)BurrowY, 5, 6),        // cámara del corazón (hacia arriba)
                new RectInt(14, (int)BurrowY - 1, 6, 3),   // túnel 2
                new RectInt(20, (int)BurrowY - 3, 5, 6),   // salida
            };
            var floorSet = new HashSet<Vector2Int>();
            foreach (var rc in rects)
                for (int x = rc.xMin; x < rc.xMax; x++)
                    for (int y = rc.yMin; y < rc.yMax; y++) floorSet.Add(new Vector2Int(x, y));
            Tile bf = MakeTile("tile_burrow"), bw = MakeTile("tile_burrow_wall", true);
            for (int x = (int)BurrowMin.x - 2; x <= (int)BurrowMax.x + 2; x++)
                for (int y = (int)BurrowMin.y - 2; y <= (int)BurrowMax.y + 2; y++)
                {
                    var p = new Vector2Int(x, y);
                    var cell = new Vector3Int(x, y, 0);
                    if (floorSet.Contains(p)) { burrowFloor.SetTile(cell, bf); _burrowFloorCells.Add(p); }
                    else burrowWalls.SetTile(cell, bw);
                }
        }

        static void PathLine(Transform parent, params Vector2[] pts)
        {
            for (int i = 0; i < pts.Length - 1; i++)
            {
                float len = Vector2.Distance(pts[i], pts[i + 1]);
                int n = Mathf.Max(1, Mathf.CeilToInt(len / 0.45f));
                for (int k = 0; k <= n; k++)
                {
                    Vector2 p = Vector2.Lerp(pts[i], pts[i + 1], k / (float)n);
                    _pathPts.Add(p);
                    var go = new GameObject("Camino");
                    go.transform.SetParent(parent, false);
                    go.transform.position = p + new Vector2(R(-0.15f, 0.15f), R(-0.15f, 0.15f));
                    go.transform.rotation = Quaternion.Euler(0f, 0f, R(0f, 360f));
                    float s = R(1.05f, 1.35f);
                    go.transform.localScale = new Vector3(s, s * 0.85f, 1f);
                    var sr = go.AddComponent<SpriteRenderer>();
                    sr.sprite = TDS("fx_path");
                    sr.sortingLayerName = RaranesBuilder.SortingBackground;
                    sr.sortingOrder = OrderPath + (_pathPts.Count % 200);
                }
            }
        }

        // ================================================================== zonas

        static Transform BuildRefugeZone(Transform world, out ShelterZone zone)
        {
            GameObject refuge = InstantiatePrefab("Assets/Prefabs/Environment/Refugio.prefab", Vector3.zero, world);
            refuge.name = "Refugio";
            var sr = refuge.GetComponent<SpriteRenderer>();
            sr.sortingOrder = YSort.OrderFor(0f);
            zone = refuge.GetComponentInChildren<ShelterZone>();
            Transform door = zone != null ? zone.transform : refuge.transform;

            Prop("Flor", "prop_flower_pink", new Vector2(-2.3f, -0.5f));
            Prop("Flor", "prop_flower_yellow", new Vector2(-2.0f, -0.9f));
            Prop("Flor", "prop_flower_blue", new Vector2(2.2f, -0.6f));
            Prop("Pasto", "prop_grass", new Vector2(2.7f, -0.2f));
            Prop("Letrero", "prop_sign", new Vector2(2.4f, -2.2f));
            return door;
        }

        static void BuildMeadow()
        {
            var z = new GameObject("Zona: Prado (oeste)").transform; z.SetParent(_objects, false);
            Vector2 c = MeadowApple;
            Low(Footprint(Prop("Tronco", "prop_log", c + new Vector2(0f, 2.1f), 1f, false, z), 2.0f, 0.5f));
            Low(Footprint(Prop("Tronco", "prop_log", c + new Vector2(0f, -2.3f), 1f, true, z), 2.0f, 0.5f));
            Low(Footprint(Prop("Piedra chica", "prop_rock", c + new Vector2(-1.9f, 1.0f), 1f, false, z), 1.0f, 0.45f));
            Low(Footprint(Prop("Piedra chica", "prop_rock", c + new Vector2(-2.2f, -0.6f), 1f, false, z), 1.0f, 0.45f));
            Low(Footprint(Prop("Piedra chica", "prop_rock", c + new Vector2(1.9f, 0.9f), 0.95f, true, z), 1.0f, 0.45f));
            Low(Footprint(Prop("Piedra chica", "prop_rock", c + new Vector2(2.2f, -0.7f), 1f, false, z), 1.0f, 0.45f));
            Low(Footprint(Prop("Tronco", "prop_log", c + new Vector2(-1.25f, -1.6f), 0.6f, false, z), 1.2f, 0.35f));
            Low(Footprint(Prop("Tronco", "prop_log", c + new Vector2(1.25f, 1.6f), 0.6f, true, z), 1.2f, 0.35f));

            Low(Footprint(Prop("Tronco en el camino", "prop_log", new Vector2(-9f, -0.3f), 1f, false, z), 2.0f, 0.5f));
            Low(Footprint(Prop("Tronco en el camino", "prop_log", new Vector2(-13.5f, -0.9f), 1f, true, z), 2.0f, 0.5f));
            Prop("Letrero", "prop_sign", new Vector2(-6f, -1.9f), 1f, false, z);
            Story("Aviso: brincar", new Vector2(-6.8f, -0.5f), new Vector2(2f, 4f), z,
                "Nico: Un tronco en el camino... ¡Espacio para brincar por encima!");
            Story("Aviso: círculo de troncos", new Vector2(-17.5f, -1f), new Vector2(2f, 6f), z,
                "Nico: ¡Ahí está la primera manzana! Está rodeada de troncos... tendré que brincar.");

            Footprint(Prop("Tocón", "prop_stump", new Vector2(-15f, 4f), 1f, false, z), 1.1f, 0.5f);
            for (int i = 0; i < 30; i++)
            {
                Vector2 p = c + new Vector2(R(-7f, 7f), R(-6f, 6f));
                if ((p - c).magnitude < 3.2f || DistToPath(p) < 1f) continue;
                string f = i % 3 == 0 ? "prop_flower_pink" : (i % 3 == 1 ? "prop_flower_yellow" : "prop_flower_blue");
                Prop("Flor", f, p, 1f, false, z);
            }
            PlaceHide(new Vector2(-15f, -5f), z);
        }

        static void BuildCanopy(Transform world)
        {
            var z = new GameObject("Zona: Copas de los árboles (norte)").transform; z.SetParent(world, false);

            // Borde: troncos que sostienen las copas + pared con huecos en las rampas
            for (float x = WorldMin.x; x <= WorldMax.x; x += 1.6f)
            {
                if (Mathf.Abs(x - LadderWX) < 1.6f || Mathf.Abs(x - LadderEX) < 1.6f) continue;
                var t = Prop("Tronco de las copas", "prop_tree", new Vector2(x + R(-0.2f, 0.2f), CanopyY - 0.3f), R(1.0f, 1.15f), _rng.NextDouble() < 0.5, z);
                Footprint(t, 0.6f, 0.45f);
                // Debajo de los tablones: Nico siempre está al frente de esta fila (no puede pasar al norte)
                t.sortingLayerName = RaranesBuilder.SortingMidground;
                t.sortingOrder = 30;
            }

            // Copas de árboles vistas desde arriba, debajo de los tablones (profundidad)
            for (int i = 0; i < 46; i++)
            {
                Vector2 p = new Vector2(R(WorldMin.x + 1f, WorldMax.x - 1f), R(CanopyY + 2.5f, WorldMax.y - 0.5f));
                var crown = new GameObject("Copa (fondo)");
                crown.transform.SetParent(z, false);
                crown.transform.position = p;
                float sc = R(0.8f, 1.4f);
                crown.transform.localScale = new Vector3(sc, sc, 1f);
                crown.transform.rotation = Quaternion.Euler(0f, 0f, R(0f, 360f));
                var csr = crown.AddComponent<SpriteRenderer>();
                csr.sprite = TDS(_rng.NextDouble() < 0.5 ? "fx_crown_a" : "fx_crown_b");
                csr.sortingLayerName = RaranesBuilder.SortingBackground;
                csr.sortingOrder = OrderCanopyFloor + 1 + (int)(sc * 10f);
            }
            float g = 1.0f;
            Wall("Borde copas (oeste)", new Vector2((WorldMin.x + LadderWX - g) * 0.5f, CanopyY + 0.2f), new Vector2(LadderWX - g - WorldMin.x, 0.8f), z);
            Wall("Borde copas (centro)", new Vector2((LadderWX + g + LadderEX - g) * 0.5f, CanopyY + 0.2f), new Vector2(LadderEX - LadderWX - 2f * g, 0.8f), z);
            Wall("Borde copas (este)", new Vector2((LadderEX + g + WorldMax.x) * 0.5f, CanopyY + 0.2f), new Vector2(WorldMax.x - LadderEX - g, 0.8f), z);

            // Zona de caída
            var zone = Trigger<CanopyZone>("Zona de caída (copas)", new Vector2(0f, (CanopyY + 0.4f + WorldMax.y) * 0.5f),
                new Vector2(WorldMax.x - WorldMin.x, WorldMax.y - CanopyY - 0.4f), z);

            // Rampas (escaleras en los troncos)
            foreach (float lx in new[] { LadderWX, LadderEX })
            {
                var lad = Prop("Escalera a las copas", "prop_ladder", new Vector2(lx, CanopyY - 1.6f), 1f, false, z);
                lad.sortingLayerName = RaranesBuilder.SortingMidground;
                lad.sortingOrder = OrderDeck - 1;
                Deck("Escalera (seguro)", new Vector2(lx, CanopyY + 0.2f), new Vector2(1.8f, 1.6f), z, false);
            }
            Story("Aviso: escalera", new Vector2(LadderWX, CanopyY - 2.2f), new Vector2(3f, 2f), z,
                "Nico: Una escalera a las copas de los árboles. Desde arriba se cruza el bosque.",
                "Nico: Fuera de los tablones solo hay hojas... ¡a brincar los huecos!");

            // Tablones y puentes
            Deck("Tablón NO", new Vector2(-18f, 12.6f), new Vector2(4f, 2.6f), z);
            Bridge("Puente 1", new Vector2(-13.25f, 13f), new Vector2(5.5f, 1.2f), true, z);
            Deck("Tablón 2", new Vector2(-9f, 13.5f), new Vector2(3f, 3f), z);
            Deck("Tablón 3", new Vector2(-4f, 14.5f), new Vector2(3.4f, 2.4f), z);           // hueco para brincar
            Bridge("Puente 2", new Vector2(-4f, 17.1f), new Vector2(1.2f, 2.8f), false, z);
            Deck("Plataforma central", new Vector2(0f, 20.5f), new Vector2(7f, 4f), z);
            Bridge("Puente al mirador", new Vector2(0f, 23.65f), new Vector2(1.2f, 2.3f), false, z);
            Deck("Mirador", new Vector2(0f, 26f), new Vector2(3.4f, 2.4f), z);
            Deck("Tablón 5", new Vector2(7f, 20.5f), new Vector2(3.4f, 2.4f), z);            // hueco para brincar
            Bridge("Puente 3", new Vector2(10.85f, 20.5f), new Vector2(4.3f, 1.2f), true, z);
            Deck("Tablón 6", new Vector2(14.5f, 20f), new Vector2(3f, 3f), z);
            Bridge("Puente 4", new Vector2(15f, 17.15f), new Vector2(1.2f, 2.7f), false, z);
            Deck("Tablón NE", new Vector2(17f, 12.7f), new Vector2(4f, 2.6f), z);            // hueco para brincar

            // Decoración sobre la plataforma central y el mirador
            var f1 = Prop("Flor", "prop_flower_yellow", new Vector2(-2.6f, 19.2f), 1f, false, z);
            var f2 = Prop("Flor", "prop_flower_pink", new Vector2(2.8f, 22.0f), 1f, false, z);
            var sign = Prop("Letrero del mirador", "prop_sign", new Vector2(1.1f, 25.4f), 0.9f, false, z);
            foreach (var s in new[] { f1, f2, sign }) { s.sortingLayerName = RaranesBuilder.SortingMidground; s.sortingOrder = OrderOnDeck; }
            Story("Mirador", new Vector2(0f, 26f), new Vector2(3f, 2f), z,
                "Nico: Desde aquí se ve todo... Al norte empieza el bosque profundo.",
                "Nico: Los árboles allá son enormes y oscuros. Hoy no... Raranes me espera.");
        }

        static void Deck(string name, Vector2 center, Vector2 size, Transform parent, bool visible = true)
        {
            if (visible)
            {
                var shadow = Tiled(name + " (sombra)", "tile_deck", center + new Vector2(0.18f, -0.3f), size, RaranesBuilder.SortingMidground, OrderDeckShadow, parent);
                shadow.color = new Color(0f, 0f, 0f, 0.35f);
                Tiled(name, "tile_deck", center, size, RaranesBuilder.SortingMidground, OrderDeck, parent);
            }
            var d = Trigger<CanopyDeck>(name + " (seguro)", center, size, parent);
            d.safePoint = d.transform;
        }

        static void Bridge(string name, Vector2 center, Vector2 size, bool horizontal, Transform parent)
        {
            var shadow = Tiled(name + " (sombra)", horizontal ? "tile_bridge_h" : "tile_bridge_v", center + new Vector2(0.15f, -0.25f), size, RaranesBuilder.SortingMidground, OrderDeckShadow, parent);
            shadow.color = new Color(0f, 0f, 0f, 0.3f);
            Tiled(name, horizontal ? "tile_bridge_h" : "tile_bridge_v", center, size, RaranesBuilder.SortingMidground, OrderBridge, parent);
            var d = Trigger<CanopyDeck>(name + " (seguro)", center, size * 0.9f, parent);
            d.safePoint = d.transform;
        }

        static void PlaceHide(Vector2 pos, Transform parent, float scale = 1f)
        {
            GameObject h = InstantiatePrefab("Assets/Prefabs/Environment/Escondite.prefab", pos, parent);
            h.transform.localScale = Vector3.one * scale;
            var sr = h.GetComponent<SpriteRenderer>();
            if (sr != null) sr.sortingOrder = YSort.OrderFor(pos.y);
        }

        static void BuildTreeZone(Transform world)
        {
            var z = new GameObject("Zona: Árbol de Ssspencer (este)").transform; z.SetParent(_objects, false);
            var tree = Prop("Árbol de Ssspencer", "prop_tree_ssspencer", TreeCenter + new Vector2(0f, 1f), 1f, false, z);
            Footprint(tree, 1.6f, 0.7f);
            Footprint(Prop("Tocón", "prop_stump", TreeCenter + new Vector2(4f, -3.8f), 1f, false, z), 1.1f, 0.5f);
            Low(Footprint(Prop("Tronco", "prop_log", TreeCenter + new Vector2(-4.5f, -4.2f), 1f, false, z), 2.0f, 0.5f));
            Footprint(Prop("Piedra grande", "prop_rock_big", TreeCenter + new Vector2(5.5f, 4.5f), 1f, false, z), 1.7f, 0.6f);
            Prop("Pasto", "prop_grass", TreeCenter + new Vector2(-1.5f, -2.4f), 1f, false, z);
            Prop("Pasto", "prop_grass", TreeCenter + new Vector2(2.6f, -1.8f), 1f, false, z);

            var hides = new GameObject("HideSpots").transform; hides.SetParent(world, false);
            PlaceHide(TreeCenter + new Vector2(-4.5f, -2.2f), hides);
            PlaceHide(TreeCenter + new Vector2(-2f, 4.8f), hides);
            PlaceHide(TreeCenter + new Vector2(4.6f, -0.2f), hides, 0.95f);
            PlaceHide(TreeCenter + new Vector2(0.5f, -5.6f), hides);

            Story("Aviso: árbol de Ssspencer", new Vector2(14.5f, 0.5f), new Vector2(2f, 9f), z,
                "Nico: Ese árbol enorme... huele a víbora.",
                "Nico: Si Ssspencer me ve, me esconderé en los arbustos.");
        }

        static Transform BuildBurrow(Transform world, LevelArea forest, LevelArea burrow)
        {
            var z = new GameObject("Zona: Madriguera secreta").transform; z.SetParent(world, false);
            Material add = AssetFactory.GetAdditiveMaterial();

            // Entrada secreta: agujero detrás de un arbusto al sur del refugio
            Vector2 secretHole = new Vector2(-4f, -9.3f);
            Prop("Agujero (entrada secreta)", "prop_hole", secretHole, 1f, false, z).sortingOrder = YSort.OrderFor(secretHole.y + 0.6f);
            Prop("Arbusto (tapa la entrada)", "prop_bush", secretHole + new Vector2(0f, -0.65f), 1.05f, false, z);
            Story("Aviso: brillo", secretHole + new Vector2(0f, 2.5f), new Vector2(4f, 2.5f), z,
                "Nico: ¿Qué es ese brillo detrás del arbusto...?");
            for (int i = 0; i < 3; i++) Firefly(z, secretHole + new Vector2(R(-1.2f, 1.2f), R(0.2f, 1.4f)), add, 1.6f, 0.35f);

            // Salida junto al árbol de Ssspencer (visible)
            Vector2 exitHole = TreeCenter + new Vector2(-2f, -8.3f);
            Prop("Agujero (salida de la madriguera)", "prop_hole", exitHole, 1f, false, z).sortingOrder = YSort.OrderFor(exitHole.y + 0.6f);

            // Puntos de llegada
            Transform arriveForestSecret = Point("Llegada: arbusto secreto", secretHole + new Vector2(0f, -1.6f), z);
            Transform arriveForestExit = Point("Llegada: junto al árbol", exitHole + new Vector2(0f, -1.1f), z);
            Transform arriveBurrowEntry = Point("Llegada: entrada madriguera", new Vector2(0.5f, BurrowY - 0.5f), z);
            Transform arriveBurrowExit = Point("Llegada: salida madriguera", new Vector2(22f, BurrowY - 0.8f), z);

            MakePortal("Portal: entrar (arbusto)", secretHole + new Vector2(0f, 0.45f), arriveBurrowEntry, burrow, "E: entrar a la madriguera", z);
            MakePortal("Portal: entrar (árbol)", exitHole + new Vector2(0f, 0.45f), arriveBurrowExit, burrow, "E: entrar a la madriguera", z);

            // Dentro de la madriguera
            Vector2 upEntry = new Vector2(-0.8f, BurrowY + 1f);
            Vector2 upExit = new Vector2(23.2f, BurrowY + 1.2f);
            var h1 = Prop("Agujero (subir al arbusto)", "prop_hole", upEntry, 1f, false, z);
            var h2 = Prop("Agujero (subir al árbol)", "prop_hole", upExit, 1f, false, z);
            h1.color = h2.color = new Color(0.8f, 0.75f, 0.9f);
            MakePortal("Portal: subir (arbusto)", upEntry + new Vector2(0f, 0.45f), arriveForestSecret, forest, "E: subir (refugio)", z);
            MakePortal("Portal: subir (árbol)", upExit + new Vector2(0f, 0.45f), arriveForestExit, forest, "E: subir (árbol de Ssspencer)", z);

            // Corazón extra en la cámara de arriba
            GameObject heart = new GameObject("Corazón extra");
            heart.transform.SetParent(z, false);
            heart.transform.position = new Vector3(11.5f, BurrowY + 3.6f, 0f);
            var hs = heart.AddComponent<SpriteRenderer>();
            hs.sprite = TDS("item_heart");
            hs.sortingLayerName = RaranesBuilder.SortingProps;
            hs.sortingOrder = 10;
            var hc = heart.AddComponent<CircleCollider2D>();
            hc.isTrigger = true; hc.radius = 0.5f;
            heart.AddComponent<HeartPickup>().spriteRenderer = hs;
            Firefly(z, heart.transform.position + new Vector3(0f, 0.2f), add, 4f, 0.7f, 0.1f).color = new Color(1f, 0.55f, 0.6f, 0.5f);

            // Luciérnagas a lo largo del túnel
            Vector2[] flies =
            {
                new Vector2(0f, BurrowY + 1f), new Vector2(2f, BurrowY - 1.5f), new Vector2(5f, BurrowY + 0.3f),
                new Vector2(7.5f, BurrowY - 0.6f), new Vector2(10f, BurrowY + 1.5f), new Vector2(12.8f, BurrowY + 4.5f),
                new Vector2(15.5f, BurrowY + 0.4f), new Vector2(18f, BurrowY - 0.5f), new Vector2(21f, BurrowY + 1.5f),
                new Vector2(23.5f, BurrowY - 2f)
            };
            foreach (var f in flies) Firefly(z, f, add, R(2.8f, 3.6f), 0.55f);

            // Raíces y piedras (decoración oscura)
            Color dim = new Color(0.55f, 0.5f, 0.62f);
            foreach (var p in new[] { new Vector2(-1.5f, BurrowY - 2f), new Vector2(6f, BurrowY + 1.1f), new Vector2(13f, BurrowY + 0.3f), new Vector2(24f, BurrowY - 2.6f) })
                Prop("Piedra", "prop_rock", p, 0.8f, _rng.NextDouble() < 0.5, z).color = dim;
            return h2.transform;
        }

        static Transform Point(string name, Vector2 pos, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            return go.transform;
        }

        static void MakePortal(string name, Vector2 pos, Transform dest, LevelArea area, string prompt, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            var c = go.AddComponent<CircleCollider2D>();
            c.isTrigger = true; c.radius = 0.75f;
            var p = go.AddComponent<Portal>();
            p.destination = dest; p.destinationArea = area; p.prompt = prompt;
        }

        static Firefly Firefly(Transform parent, Vector2 pos, Material add, float glowScale, float alpha, float wander = 0.6f)
        {
            var go = new GameObject("Luciérnaga");
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            var ff = go.AddComponent<Firefly>();
            var glow = AssetFactory.AddSprite(go.transform, "Brillo", TDS("fx_glow"), RaranesBuilder.SortingForeground, 0, Vector3.zero);
            glow.sharedMaterial = add;
            var dot = AssetFactory.AddSprite(go.transform, "Luz", TDS("fx_firefly"), RaranesBuilder.SortingForeground, 1, Vector3.zero);
            ff.glow = glow; ff.dot = dot; ff.glowScale = glowScale; ff.wander = wander;
            ff.color = new Color(0.85f, 1f, 0.45f, alpha);
            return ff;
        }

        static bool Reserved(Vector2 p)
        {
            if (p.y > CanopyY - 2.2f) return true;                                  // borde de copas
            if (DistToPath(p) < 2.0f) return true;
            if ((p - new Vector2(0f, 0f)).magnitude < 6.5f) return true;            // refugio
            if ((p - MeadowApple).magnitude < 6.5f) return true;                    // prado
            if ((p - TreeCenter).magnitude < 9.5f) return true;                     // territorio de Ssspencer
            if ((p - new Vector2(-4f, -9.3f)).magnitude < 3f) return true;          // entrada secreta
            if ((p - (TreeCenter + new Vector2(-2f, -8.3f))).magnitude < 2.5f) return true; // salida
            if (Mathf.Abs(p.x - LadderWX) < 3f && p.y > 5f) return true;
            if (Mathf.Abs(p.x - LadderEX) < 3f && p.y > 5f) return true;
            return false;
        }

        static void BuildForestFill()
        {
            var z = new GameObject("Bosque").transform; z.SetParent(_objects, false);
            // Borde del mapa
            for (float x = WorldMin.x; x <= WorldMax.x; x += 1.8f)
                Tree(new Vector2(x + R(-0.3f, 0.3f), WorldMin.y + 0.5f + R(-0.3f, 0.3f)), R(1f, 1.2f));
            for (float y = WorldMin.y + 2f; y < CanopyY - 1f; y += 1.8f)
            {
                Tree(new Vector2(WorldMin.x + 0.8f + R(-0.3f, 0.3f), y + R(-0.3f, 0.3f)), R(1f, 1.2f));
                Tree(new Vector2(WorldMax.x - 0.8f + R(-0.3f, 0.3f), y + R(-0.3f, 0.3f)), R(1f, 1.2f));
            }
            var placed = new List<Vector2>();
            int tries = 0;
            while (placed.Count < 48 && tries++ < 4000)
            {
                Vector2 p = new Vector2(R(WorldMin.x + 3f, WorldMax.x - 3f), R(WorldMin.y + 3f, CanopyY - 2.5f));
                if (Reserved(p)) continue;
                bool close = false;
                foreach (var q in placed) if ((p - q).sqrMagnitude < 2.6f * 2.6f) { close = true; break; }
                if (close) continue;
                placed.Add(p);
                Tree(p, R(0.85f, 1.2f));
            }
            // Algunos arbustos y piedras sueltas
            for (int i = 0; i < 10; i++)
            {
                Vector2 p = new Vector2(R(-28f, 28f), R(-21f, 7f));
                if (Reserved(p)) continue;
                if (i % 2 == 0) Prop("Arbusto", "prop_bush", p, R(0.8f, 1f), _rng.NextDouble() < 0.5, z);
                else Low(Footprint(Prop("Piedra", "prop_rock", p, R(0.8f, 1f), false, z), 0.9f, 0.4f));
            }
        }

        static void BuildDecoration()
        {
            var z = new GameObject("Decoración").transform; z.SetParent(_objects, false);
            string[] deco = { "prop_grass", "prop_grass", "prop_flower_pink", "prop_flower_yellow", "prop_flower_blue" };
            int n = 0, tries = 0;
            while (n < 120 && tries++ < 4000)
            {
                Vector2 p = new Vector2(R(WorldMin.x + 1f, WorldMax.x - 1f), R(WorldMin.y + 1f, CanopyY - 1.2f));
                if (DistToPath(p) < 1.0f) continue;
                Prop("Decoración", deco[_rng.Next(deco.Length)], p, R(0.8f, 1.1f), _rng.NextDouble() < 0.5, z);
                n++;
            }
        }

        static void BuildBounds(Transform world)
        {
            var w = new GameObject("Límites").transform; w.SetParent(world, false);
            float W = WorldMax.x - WorldMin.x, H = WorldMax.y - WorldMin.y;
            Vector2 mid = (WorldMin + WorldMax) * 0.5f;
            Wall("Norte", new Vector2(mid.x, WorldMax.y + 0.5f), new Vector2(W + 2f, 1f), w);
            Wall("Sur", new Vector2(mid.x, WorldMin.y + 0.5f), new Vector2(W + 2f, 1f), w);
            Wall("Oeste", new Vector2(WorldMin.x + 0.5f, mid.y), new Vector2(1f, H + 2f), w);
            Wall("Este", new Vector2(WorldMax.x - 0.5f, mid.y), new Vector2(1f, H + 2f), w);
        }
    }
}
