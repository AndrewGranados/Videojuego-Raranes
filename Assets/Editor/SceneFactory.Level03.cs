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
    /// Nivel 3 — El pantano (Día 3, atardecer violeta con niebla). Vista superior:
    ///
    ///   ORILLA NORTE      lodo · plantas · 🍎 🍎 · huellas y mudas de Ssspencer (hacia su territorio)
    ///   ~~~~ EL CHARCO GRANDE ~~~~   nenúfares (oeste, uno viejo) · isla de la planta (doble brinco) · tronco roto (este)
    ///   ISLA DEL CENTRO   pasillo de plantas carnívoras 🍎 · campo de lodo 🍎 · tronco hueco → el sauce hundido 🍎 ❤
    ///   ~~~~ LA LAGUNA DE LOS NENÚFARES ~~~~   nenúfares (oeste) · islote del sauce 🍎 (doble brinco) · nenúfares viejos (este)
    ///   MADRIGUERA DE NICO (inicio y meta) · lodo de práctica
    ///
    /// Nico no sabe nadar (<see cref="WaterZone"/>), el lodo lo frena (<see cref="MudZone"/>),
    /// los nenúfares viejos se hunden (<see cref="SinkingPad"/>) y las plantas muerden (<see cref="BitingPlant"/>).
    /// El trazado vive en SceneFactory.Level03.Layout.cs, generado y revisado por tools/layout_level3.py.
    /// </summary>
    public static partial class SceneFactory
    {
        const string Level03Scene = "Level03_ElPantano";
        const int L3OrderWater = 22, L3OrderShore = 23, L3OrderMud = 235, L3OrderPad = 260, L3OrderTrack = 280;
        static readonly Color L3BushTint = new Color(0.78f, 0.86f, 0.8f);
        static readonly Color L3TreeTint = new Color(0.74f, 0.8f, 0.76f);

        static void BuildLevel03()
        {
            SwampArt.GenerateAll();
            _rng = new System.Random(33);
            _pathPts.Clear();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            AddGameSystems();
            AddMusicCue("Assets/Audio/Music/SwampMusic.wav");
            Camera cam = CreateCamera(new Color(0.2f, 0.18f, 0.26f), 6f, new Vector3(0f, L3Spawn.y + 1f, -10f));

            GameObject world = new GameObject("World");
            _objects = new GameObject("Objetos").transform;
            _objects.SetParent(world.transform, false);

            BuildL3Tilemaps(world.transform);

            // --- Áreas: el pantano y el sauce hundido (oscuro, se entra por el tronco hueco)
            LevelArea swamp = new GameObject("Área: El pantano").AddComponent<LevelArea>();
            swamp.transform.SetParent(world.transform, false);
            swamp.displayName = "El pantano";
            swamp.worldMin = L3WorldMin; swamp.worldMax = L3WorldMax;
            swamp.music = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Music/SwampMusic.wav");

            LevelArea willow = new GameObject("Área: El sauce hundido").AddComponent<LevelArea>();
            willow.transform.SetParent(world.transform, false);
            willow.displayName = "El sauce hundido";
            willow.worldMin = L3DarkMin; willow.worldMax = L3DarkMax;
            willow.music = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Music/BurrowAmbience.wav");
            willow.dark = true;
            willow.playerTint = new Color(0.74f, 0.72f, 0.84f);
            willow.entranceLabel = "Tronco hueco";
            willow.firstVisitMessage = "Bajo las raíces de un sauce hundido... Hay un estanque oscuro. Las luciérnagas alumbran el camino.";

            // --- Caminos
            var paths = new GameObject("Caminos").transform; paths.SetParent(world.transform, false);
            foreach (var p in L3Paths) PathLine(paths, p);

            Transform home = BuildL3Home(world.transform, out ShelterZone shelter);
            BuildL3Water(world.transform);
            BuildL3Mud(world.transform);
            BuildL3Reeds(world.transform);
            BuildL3Plants(world.transform);
            BuildL3Lows();
            SnakeHole[] holes = BuildL3SnakeHoles(world.transform);
            var hides = new GameObject("HideSpots").transform; hides.SetParent(world.transform, false);
            foreach (var h in L3Hides)
            {
                PlaceHide(h, hides);
                var hs = hides.GetChild(hides.childCount - 1).GetComponent<SpriteRenderer>();
                if (hs != null) hs.color = L3BushTint;
            }

            Transform exitHint = BuildL3Willow(world.transform, swamp, willow, out Transform entranceHint);
            willow.exitHint = exitHint;
            willow.entranceHint = entranceHint;

            BuildL3Tracks(world.transform);
            BuildL3Fill();
            BuildL3Decoration(world.transform);
            BuildL3Story(world.transform);
            BuildBoundsRect(world.transform, L3WorldMin, L3WorldMax);

            // --- Jugador
            GameObject spawn = new GameObject("SpawnPoint");
            spawn.transform.SetParent(world.transform, false);
            spawn.transform.position = L3Spawn;
            GameObject player = InstantiatePrefab("Assets/Prefabs/Characters/Nico.prefab", spawn.transform.position, world.transform);
            player.name = "Nico";
            PlayerController pc = player.GetComponent<PlayerController>();
            pc.spawnPoint = spawn.transform;
            pc.allowDoubleJump = true;

            // --- Ssspencer: acecha desde el agua y el lodo (sale de madrigueras en la orilla y nada sin problema)
            GameObject enemy = InstantiatePrefab("Assets/Prefabs/Enemies/Ssspencer.prefab", holes[0].EmergePoint, world.transform);
            enemy.name = "Ssspencer";
            EnemyAI ai = enemy.GetComponent<EnemyAI>();
            ai.player = player.transform;
            ai.holes = holes;
            ai.startHole = 0;
            ai.territoryCenter = holes[0].transform.position;
            ai.leashRange = 7f;
            ai.patrolSpeed = 1.6f;
            ai.chaseSpeed = 3.3f;
            ai.detectionRange = 5f;
            ai.burrowEveryMin = 7f; ai.burrowEveryMax = 11f;

            // --- Manzanas (5 en el pantano y 1 en el sauce hundido)
            GameObject applesRoot = new GameObject("Apples");
            applesRoot.transform.SetParent(world.transform, false);
            foreach (var a in L3Apples) CreateApple(applesRoot.transform, a);
            CreateApple(applesRoot.transform, L3DarkApple);

            // --- Cámara
            CameraFollow2D follow = cam.gameObject.AddComponent<CameraFollow2D>();
            follow.target = player.transform;
            follow.smoothTime = 0.16f;
            follow.offset = new Vector2(0f, 0.5f);
            follow.lookAhead = 1.4f;
            follow.pixelSnap = false;
            follow.useBounds = true;
            float halfH = 6f, halfW = 6f * 16f / 9f;
            follow.minX = L3WorldMin.x + halfW; follow.maxX = L3WorldMax.x - halfW;
            follow.minY = L3WorldMin.y + halfH; follow.maxY = L3WorldMax.y - halfH;

            // --- HUD
            Canvas canvas = CreateCanvas("LevelCanvas", 10);
            BuildLevelHud(canvas, out UIManager ui, out PauseManager pause);
            pause.gameObject.SetActive(true);
            var tint = canvas.GetComponent<DayTint>();
            if (tint != null)
            {
                tint.morning = new Color(0.62f, 0.46f, 0.78f, 0.18f);    // atardecer violeta
                tint.afternoon = new Color(0.34f, 0.24f, 0.56f, 0.3f);   // la niebla se espesa con cada manzana
            }
            var hintText = canvas.transform.Find("PauseHint");
            if (hintText != null)
                hintText.GetComponent<Text>().text = "WASD: moverse  ·  Espacio x2: doble brinco  ·  E: entrar  ·  Esc: pausa";
            var arrow = canvas.GetComponentInChildren<ObjectiveArrow>(true);
            if (arrow != null)
            {
                arrow.player = player.transform;
                arrow.refuge = home;
                arrow.refugeLabel = "Madriguera";
            }

            var areas = new GameObject("AreaManager").AddComponent<AreaManager>();
            areas.startArea = swamp;
            areas.player = pc;
            areas.cameraFollow = follow;
            areas.ui = ui;
            var glow = player.transform.Find("Brillo");
            if (glow != null) areas.playerGlow = glow.gameObject;

            GameObject lmGo = new GameObject("LevelManager");
            LevelManager lm = lmGo.AddComponent<LevelManager>();
            lm.levelNumber = 3;
            lm.levelDisplayName = "El pantano";
            lm.applesRequired = 6;
            lm.killY = -9999f;
            lm.nextLevelScene = "Level04_ElTerritorio";
            lm.enableDoubleJump = true;
            lm.homeName = "a la madriguera";
            lm.player = pc;
            lm.enemy = ai;
            lm.ui = ui;
            lm.spawnPoint = spawn.transform;
            lm.introLines = new[]
            {
                "Nico: Día 3. Las manzanas cercanas al refugio comienzan a escasear...",
                "Nico: Raranes necesita alimento con más urgencia. Tengo que ir más lejos: al pantano. Necesito 6 manzanas.",
                "Nico: No sé nadar. Solo puedo pisar nenúfares, islas y troncos... y el lodo me hará ir lento."
            };
            lm.winMessage = "¡Seis manzanas! Nico vuelve a la madriguera mientras la niebla cubre el pantano.";
            shelter.level = lm;

            SaveScene(scene, Level03Scene);
        }

        // ================================================================== suelo y agua

        static bool L3InRect(L2Rect r, Vector2 p, float m = 0f) =>
            p.x > r.Min.x - m && p.x < r.Max.x + m && p.y > r.Min.y - m && p.y < r.Max.y + m;

        static void BuildL3Tilemaps(Transform world)
        {
            var grid = new GameObject("Grid").AddComponent<Grid>();
            grid.transform.SetParent(world, false);
            Tilemap ground = NewTilemap(grid.transform, "Suelo del pantano", OrderGrass, Color.white);
            Tilemap water = NewTilemap(grid.transform, "Agua del pantano", L3OrderWater, Color.white);
            Color darkCol = new Color(0.48f, 0.46f, 0.56f);
            Tilemap darkFloor = NewTilemap(grid.transform, "Sauce hundido - suelo", OrderGrass, darkCol);
            Tilemap darkWalls = NewTilemap(grid.transform, "Sauce hundido - raíces", OrderGrass + 1, darkCol * 0.8f);
            darkWalls.gameObject.AddComponent<TilemapCollider2D>();

            Tile a = MakeTile("tile_swamp_a"), b = MakeTile("tile_swamp_b"), c = MakeTile("tile_swamp_c");
            Tile w = MakeTile("tile_water");
            for (int x = (int)L3WorldMin.x - 8; x < (int)L3WorldMax.x + 8; x++)
                for (int y = (int)L3WorldMin.y - 8; y < (int)L3WorldMax.y + 8; y++)
                {
                    var cell = new Vector3Int(x, y, 0);
                    Vector2 mid = new Vector2(x + 0.5f, y + 0.5f);
                    bool isWater = false;
                    foreach (var r in L3Water) if (L3InRect(r, mid)) isWater = true;
                    foreach (var r in L3Firm) if (r.vis == "island" && L3InRect(r, mid)) isWater = false;
                    if (isWater)
                    {
                        water.SetTile(cell, w);
                        water.SetTileFlags(cell, TileFlags.None);
                        water.SetColor(cell, Color.Lerp(Color.white, new Color(0.86f, 0.84f, 0.96f), Mathf.InverseLerp(-13f, 19f, y)));
                        continue;
                    }
                    double rnd = _rng.NextDouble();
                    ground.SetTile(cell, rnd < 0.62 ? a : (rnd < 0.85 ? b : c));
                    // verde musgo cerca de la madriguera; hacia el norte, violeta y más oscuro
                    float k = Mathf.InverseLerp(-22f, 32f, y);
                    ground.SetTileFlags(cell, TileFlags.None);
                    ground.SetColor(cell, Color.Lerp(new Color(1.04f, 1.04f, 0.98f), new Color(0.8f, 0.74f, 0.86f), k));
                }

            // El sauce hundido: suelo = unión de cuartos; raíces = borde alrededor
            var floorSet = new HashSet<Vector2Int>();
            foreach (var rc in L3DarkRooms)
                for (int x = rc.xMin; x < rc.xMax; x++)
                    for (int y = rc.yMin; y < rc.yMax; y++) floorSet.Add(new Vector2Int(x, y));
            Tile df = MakeTile("tile_burrow"), dw = MakeTile("tile_burrow_wall", true);
            for (int x = (int)L3DarkMin.x - 8; x <= (int)L3DarkMax.x + 8; x++)
                for (int y = (int)L3DarkMin.y - 8; y <= (int)L3DarkMax.y + 8; y++)
                {
                    var cell = new Vector3Int(x, y, 0);
                    if (floorSet.Contains(new Vector2Int(x, y))) darkFloor.SetTile(cell, df);
                    else darkWalls.SetTile(cell, dw);
                }
        }

        static Transform BuildL3Home(Transform world, out ShelterZone zone)
        {
            GameObject refuge = InstantiatePrefab("Assets/Prefabs/Environment/Refugio.prefab", L3Home, world);
            refuge.name = "Refugio";
            var sr = refuge.GetComponent<SpriteRenderer>();
            if (sr != null) sr.sortingOrder = YSort.OrderFor(L3Home.y);
            zone = refuge.GetComponentInChildren<ShelterZone>();
            var z = new GameObject("Zona: Madriguera de Nico").transform; z.SetParent(_objects, false);
            Prop("Flor", "prop_flower_blue", L3Home + new Vector2(-2.4f, -0.6f), 1f, false, z);
            Prop("Flor", "prop_flower_pink", L3Home + new Vector2(-2.1f, -1.0f), 1f, false, z);
            Prop("Hongos", "prop_mushroom_blue", L3Home + new Vector2(2.6f, -0.4f), 1f, false, z);
            Prop("Letrero: el pantano", "prop_sign", new Vector2(2.8f, -14.2f), 1f, false, z);
            return zone != null ? zone.transform : refuge.transform;
        }

        static void BuildL3Water(Transform world)
        {
            var z = new GameObject("Zona: Agua del pantano").transform; z.SetParent(world, false);
            foreach (var r in L3Water) L3WaterBand(r, z, true);
            foreach (var r in L3DarkWater) L3WaterBand(r, z, false);

            // Islas y troncos: suelo firme dentro del agua
            foreach (var f in L3Firm)
            {
                if (f.vis == "log")
                {
                    var shadow = Tiled(f.name + " (sombra)", "tile_bark", f.c + new Vector2(0.18f, -0.25f), f.size, RaranesBuilder.SortingMidground, OrderDeckShadow, z);
                    shadow.color = new Color(0f, 0f, 0f, 0.35f);
                    Tiled(f.name, "tile_bark", f.c, f.size, RaranesBuilder.SortingMidground, OrderDeck, z).color = new Color(0.78f, 0.76f, 0.72f);
                }
                else
                {
                    // orilla de lodo alrededor de la isla
                    var rim = Tiled(f.name + " (orilla)", "tile_mud", f.c, f.size + new Vector2(0.5f, 0.5f), RaranesBuilder.SortingBackground, L3OrderShore - 1, z);
                    rim.color = new Color(0.85f, 0.85f, 0.8f, 0.75f);
                    var top = Tiled(f.name, "tile_swamp_a", f.c, f.size, RaranesBuilder.SortingBackground, L3OrderShore, z);
                    top.color = new Color(0.98f, 1f, 0.94f);
                }
                var deck = Trigger<CanopyDeck>(f.name + " (seguro)", f.c, f.size, z);
                deck.safePoint = deck.transform;
            }

            foreach (var p in L3Pads) L3Pad(p, z);
            foreach (var p in L3DarkPads) L3Pad(p, z);
        }

        static void L3WaterBand(L2Rect r, Transform parent, bool shores)
        {
            var wz = Trigger<WaterZone>(r.name, r.c, r.size, parent);
            if (!shores)
            {
                // el estanque del sauce hundido: el agua va en un sprite (no hay tilemap de agua abajo)
                var pond = Tiled(r.name + " (agua)", "tile_water", r.c, r.size, RaranesBuilder.SortingBackground, L3OrderWater, parent);
                pond.color = new Color(0.62f, 0.6f, 0.75f);
                wz.fallMessages = new[] { "¡Splash! El estanque del sauce es muy hondo...", "¡Splash! Los nenúfares viejos se hunden si te quedas parado en ellos." };
                return;
            }
            // orillas: franja de lodo arriba y abajo del agua
            foreach (float sy in new[] { r.Min.y, r.Max.y })
            {
                var s = Tiled(r.name + " (orilla)", "tile_mud", new Vector2(r.c.x, sy), new Vector2(r.size.x, 0.5f), RaranesBuilder.SortingBackground, L3OrderShore, parent);
                s.color = new Color(0.82f, 0.82f, 0.78f, 0.8f);
            }
        }

        static void L3Pad(L2Rect p, Transform parent)
        {
            bool old = p.flag;
            var go = new GameObject(p.name);
            go.transform.SetParent(parent, false);
            go.transform.position = p.c;
            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true; col.radius = L3PadRadius;
            var deck = go.AddComponent<CanopyDeck>();
            deck.safePoint = go.transform;

            var leaf = new GameObject("Hoja");
            leaf.transform.SetParent(go.transform, false);
            leaf.transform.localRotation = Quaternion.Euler(0f, 0f, R(0f, 360f));
            float s = L3PadRadius * 2f / 1.6f;
            leaf.transform.localScale = new Vector3(s, s, 1f);
            var sr = leaf.AddComponent<SpriteRenderer>();
            sr.sprite = TDS(old ? "fx_lilypad_old" : "fx_lilypad");
            sr.sortingLayerName = RaranesBuilder.SortingBackground;
            sr.sortingOrder = L3OrderPad;
            if (old)
            {
                var sink = go.AddComponent<SinkingPad>();
                sink.spriteRenderer = sr;
            }
        }

        static void BuildL3Mud(Transform world)
        {
            var z = new GameObject("Zona: Lodo").transform; z.SetParent(world, false);
            foreach (var m in L3Mud)
            {
                var sr = Tiled(m.name, "tile_mud", m.c, m.size, RaranesBuilder.SortingBackground, L3OrderMud, z);
                sr.color = new Color(0.95f, 0.93f, 0.95f);
                Trigger<MudZone>(m.name + " (lento)", m.c, m.size, z).speedMultiplier = 0.5f;
                // burbujas de lodo (decoración)
                int n = Mathf.CeilToInt(m.size.x * m.size.y / 10f);
                for (int i = 0; i < n; i++)
                {
                    Vector2 p = m.c + new Vector2(R(-0.45f, 0.45f) * m.size.x, R(-0.45f, 0.45f) * m.size.y);
                    var d = Decal(z, "Burbuja de lodo", "fx_dust", p, R(0f, 360f), R(0.25f, 0.4f), 0.35f);
                    d.color = new Color(0.45f, 0.38f, 0.3f, 0.45f);
                    d.sortingOrder = L3OrderMud + 1;
                }
            }
        }

        static void BuildL3Reeds(Transform world)
        {
            var z = new GameObject("Zona: Pasillo de las plantas").transform; z.SetParent(world, false);
            foreach (var r in L3ReedWalls)
            {
                Wall(r.name, r.c, r.size, z);
                bool horizontal = r.size.x > r.size.y;
                float len = horizontal ? r.size.x : r.size.y;
                int n = Mathf.Max(1, Mathf.CeilToInt(len / 0.9f));
                for (int i = 0; i < n; i++)
                {
                    float t = (i + 0.5f) / n - 0.5f;
                    Vector2 pos = horizontal
                        ? new Vector2(r.c.x + t * len + R(-0.1f, 0.1f), r.Min.y - 0.05f)
                        : new Vector2(r.c.x + R(-0.08f, 0.08f), r.c.y + t * len - 0.3f);
                    Prop(r.name, "prop_reeds", pos, R(0.9f, 1.05f), _rng.NextDouble() < 0.5, z);
                }
            }
            // juncos sueltos por las orillas (sin tapar los cruces)
            foreach (var wr in L3Water)
                foreach (float sy in new[] { wr.Min.y - 0.35f, wr.Max.y + 0.15f })
                    for (float x = wr.Min.x + 1.2f; x < wr.Max.x - 1f; x += R(2.2f, 3.6f))
                    {
                        if (L3NearCrossing(x)) continue;
                        Prop("Juncos de la orilla", "prop_reeds", new Vector2(x, sy), R(0.75f, 0.95f), _rng.NextDouble() < 0.5, _objects);
                    }
        }

        static bool L3NearCrossing(float x)
        {
            foreach (var p in L3Pads) if (Mathf.Abs(x - p.c.x) < 2.2f) return true;
            foreach (var f in L3Firm) if (Mathf.Abs(x - f.c.x) < f.size.x * 0.5f + 2.2f) return true;
            return false;
        }

        static void BuildL3Plants(Transform world)
        {
            var z = new GameObject("Plantas carnívoras").transform; z.SetParent(world, false);
            for (int i = 0; i < L3Plants.Length; i++)
            {
                Vector3 v = L3Plants[i];
                var go = new GameObject("Planta carnívora " + (i + 1));
                go.transform.SetParent(z, false);
                go.transform.position = new Vector2(v.x, v.y);
                var body = go.AddComponent<BoxCollider2D>();
                body.size = new Vector2(0.5f, 0.3f);
                body.offset = new Vector2(0f, 0.15f);
                var sr = Prop("Planta", "prop_plant_closed", new Vector2(v.x, v.y), 1f, i % 2 == 1, go.transform);
                var plant = go.AddComponent<BitingPlant>();
                plant.spriteRenderer = sr;
                plant.closedSprite = TDS("prop_plant_closed");
                plant.openSprite = TDS("prop_plant_open");
                plant.phase = v.z;
            }
        }

        static void BuildL3Lows()
        {
            var z = new GameObject("Obstáculos para brincar").transform; z.SetParent(_objects, false);
            foreach (var r in L3Lows)
            {
                var sr = Prop(r.name == "prop_log" ? "Tronco" : "Piedra", r.name, r.c - new Vector2(0f, r.size.y * 0.5f), 1f, _rng.NextDouble() < 0.5, z);
                sr.color = L3TreeTint;
                Low(Footprint(sr, r.size.x, r.size.y));
            }
        }

        static SnakeHole[] BuildL3SnakeHoles(Transform world)
        {
            var z = new GameObject("Madrigueras de Ssspencer").transform; z.SetParent(world, false);
            var list = new List<SnakeHole>();
            for (int i = 0; i < L3SnakeHoles.Length; i++)
            {
                var sr = Prop("Madriguera de Ssspencer " + (i + 1), "prop_snakehole", L3SnakeHoles[i], 1f, i % 2 == 1, z);
                sr.color = new Color(0.86f, 0.84f, 0.9f);
                var hole = sr.gameObject.AddComponent<SnakeHole>();
                hole.spriteRenderer = sr;
                hole.dustSprite = TDS("fx_dust");
                hole.emergeOffset = new Vector2(0f, -0.3f);
                list.Add(hole);
            }
            return list.ToArray();
        }

        // ================================================================== el sauce hundido (zona oscura)

        static Transform BuildL3Willow(Transform world, LevelArea swamp, LevelArea willow, out Transform entranceHint)
        {
            var z = new GameObject("Zona: El sauce hundido").transform; z.SetParent(world, false);
            Material add = AssetFactory.GetAdditiveMaterial();

            // Tronco hueco en el pantano (entrada)
            var log = Prop("Tronco hueco", "prop_hollowlog", L3HollowLog, 1f, false, z);
            Footprint(log, 2.2f, 0.35f).offset += new Vector2(0f, 0.25f);
            for (int i = 0; i < 3; i++) Firefly(z, L3HollowLog + new Vector2(R(-1.2f, 1.2f), R(0.4f, 1.6f)), add, 1.7f, 0.4f);
            Transform arriveLog = Point("Llegada: tronco hueco", L3HollowLog + new Vector2(0f, -1.4f), z);
            Transform arriveInside = Point("Llegada: sauce hundido", L3DarkArrive, z);
            MakePortal("Portal: entrar al tronco hueco", L3HollowLog + new Vector2(0f, 0.15f), arriveInside, willow, "E: entrar al tronco hueco", z);
            entranceHint = arriveLog;

            // Salida (dentro)
            var up = Prop("Agujero (subir al tronco hueco)", "prop_hole", L3DarkExit, 1f, false, z);
            up.color = new Color(0.8f, 0.75f, 0.88f);
            MakePortal("Portal: subir (tronco hueco)", L3DarkExit + new Vector2(0f, 0.45f), arriveLog, swamp, "E: salir al pantano", z);

            // Corazón escondido en la cámara sur, al otro lado del estanque
            GameObject heart = new GameObject("Corazón extra");
            heart.transform.SetParent(z, false);
            heart.transform.position = L3DarkHeart;
            var hs = heart.AddComponent<SpriteRenderer>();
            hs.sprite = TDS("item_heart");
            hs.sortingLayerName = RaranesBuilder.SortingProps;
            hs.sortingOrder = 10;
            var hc = heart.AddComponent<CircleCollider2D>();
            hc.isTrigger = true; hc.radius = 0.5f;
            var hp = heart.AddComponent<HeartPickup>();
            hp.spriteRenderer = hs;
            hp.message = "¡Un corazón escondido bajo el sauce! Nico tiene una vida extra.";
            Firefly(z, L3DarkHeart + new Vector2(0f, 0.2f), add, 3.8f, 0.65f, 0.1f).color = new Color(1f, 0.55f, 0.6f, 0.5f);

            // Luciérnagas y raíces
            Vector2[] flies =
            {
                new Vector2(1.5f, -82.5f), new Vector2(4.5f, -79.5f), new Vector2(8f, -78.6f), new Vector2(12f, -78.4f),
                new Vector2(15.5f, -77f), new Vector2(19.5f, -76.4f), new Vector2(23f, -76.2f), new Vector2(17f, -81f),
                new Vector2(22.5f, -81f), new Vector2(16f, -84.6f), new Vector2(24f, -84.8f), new Vector2(19.5f, -87.5f)
            };
            foreach (var f in flies) Firefly(z, f, add, R(2.8f, 3.6f), 0.55f);
            foreach (var p in new[] { new Vector2(0.6f, -83.4f), new Vector2(25.2f, -76f), new Vector2(14.6f, -85.4f), new Vector2(25.4f, -85.5f) })
                Prop("Piedra", "prop_mossrock", p, 0.8f, _rng.NextDouble() < 0.5, z).color = new Color(0.55f, 0.55f, 0.66f);
            foreach (var p in new[] { new Vector2(5f, -83.2f), new Vector2(15f, -75.6f), new Vector2(24.8f, -77.2f) })
                Prop("Raíces del sauce", "prop_root_v", p, 0.7f, _rng.NextDouble() < 0.5, z).color = new Color(0.55f, 0.5f, 0.62f);

            Story("Aviso: estanque oscuro", new Vector2(12.6f, -78.5f), new Vector2(1.2f, 3f), z,
                "Nico: Un estanque oscuro... la manzana está del otro lado, por la orilla de arriba.",
                "Nico: Y abajo brilla algo rojo. Para llegar, tendré que brincar por los nenúfares.");
            return up.transform;
        }

        // ================================================================== final: huellas de Ssspencer

        static void BuildL3Tracks(Transform world)
        {
            var z = new GameObject("Zona: Huellas de Ssspencer").transform; z.SetParent(world, false);
            // huellas que salen del agua y se van al norte (hacia el territorio de Ssspencer)
            Vector2[] track =
            {
                new Vector2(4f, 19.6f), new Vector2(3f, 21.6f), new Vector2(1.6f, 23.6f), new Vector2(0.8f, 25.6f),
                new Vector2(0.4f, 27.6f), new Vector2(0f, 29.6f), new Vector2(-0.2f, 31.6f), new Vector2(0f, 33.2f)
            };
            for (int i = 0; i < track.Length; i++)
            {
                Vector2 dir = i + 1 < track.Length ? track[i + 1] - track[i] : track[i] - track[i - 1];
                float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
                var d = Decal(z, "Huellas de Ssspencer", "fx_snaketrack", track[i], ang, 0.85f, 0.75f);
                d.sortingOrder = L3OrderTrack;
            }
            Decal(z, "Muda de piel", "fx_shedskin", L3TracksSpot + new Vector2(1.6f, -0.4f), 25f, 0.75f, 0.85f).sortingOrder = L3OrderTrack + 1;
            Decal(z, "Muda de piel", "fx_shedskin", L3TracksSpot + new Vector2(-1.8f, 1.2f), -35f, 0.65f, 0.8f).sortingOrder = L3OrderTrack + 1;
            Decal(z, "Muda de piel", "fx_shedskin", new Vector2(6.5f, 21.8f), 60f, 0.55f, 0.7f).sortingOrder = L3OrderTrack + 1;
            var sign = Prop("Letrero: territorio de Ssspencer", "prop_sign", L3TracksSpot + new Vector2(2.6f, 1.4f), 1f, true, z);
            sign.color = new Color(0.85f, 0.76f, 0.8f);
            // matorrales espinosos: más allá empieza el territorio de Ssspencer (Día 4)
            for (float x = L3WorldMin.x + 1f; x <= L3WorldMax.x - 1f; x += 1.5f)
            {
                var b = Prop("Matorral espinoso", "prop_bramble", new Vector2(x + R(-0.2f, 0.2f), L3WorldMax.y - 1.4f + R(-0.15f, 0.15f)), R(0.9f, 1.1f), _rng.NextDouble() < 0.5, z);
                b.color = new Color(0.8f, 0.74f, 0.84f);
            }
        }

        // ================================================================== relleno y decoración

        static bool L3Reserved(Vector2 p, float margin = 0f)
        {
            // las copas crecen hacia arriba: un árbol al sur del agua la taparía (y los cruces)
            foreach (var r in L3Water) if (p.x > r.Min.x - 1.6f && p.x < r.Max.x + 1.6f && p.y > r.Min.y - 3.8f - margin && p.y < r.Max.y + 1.6f + margin) return true;
            foreach (var r in L3Mud) if (L3InRect(r, p, 1.0f + margin)) return true;
            if (L3InRect(L3Corridor, p, 1.4f + margin)) return true;
            if ((p - L3Home).magnitude < 5.5f) return true;
            if ((p - L3HollowLog).magnitude < 3f) return true;
            if ((p - L3TracksSpot).magnitude < 4f) return true;
            if (p.y > L3WorldMax.y - 3f) return true;                                     // matorrales del norte
            if (DistToPath(p) < 1.6f + margin) return true;
            foreach (var h in L3SnakeHoles) if ((p - h).magnitude < 2.8f) return true;
            foreach (var h in L3Hides) if ((p - h).magnitude < 1.6f) return true;
            foreach (var a in L3Apples) if ((p - a).magnitude < 1.8f) return true;
            foreach (var v in L3Plants) if ((p - new Vector2(v.x, v.y)).magnitude < 2.2f) return true;
            foreach (var r in L3Lows) if ((p - r.c).magnitude < 1.8f) return true;
            return false;
        }

        static void SwampTree(Vector2 pos, float scale, bool collider = true)
        {
            bool dead = _rng.NextDouble() < 0.3;
            var sr = Prop(dead ? "Árbol seco del pantano" : "Sauce del pantano", dead ? "prop_deadtree" : (_rng.NextDouble() < 0.5 ? "prop_tree_deep" : "prop_tree_deep_b"),
                pos, scale, _rng.NextDouble() < 0.5);
            sr.color = dead ? new Color(0.82f, 0.8f, 0.88f) : L3TreeTint;
            if (collider) Footprint(sr, 0.65f * scale, 0.42f * scale);
        }

        static void BuildL3Fill()
        {
            var z = new GameObject("Árboles del pantano").transform; z.SetParent(_objects, false);
            for (float x = L3WorldMin.x; x <= L3WorldMax.x; x += 1.7f)
                SwampTree(new Vector2(x + R(-0.3f, 0.3f), L3WorldMin.y - 0.9f + R(-0.2f, 0.2f)), R(1f, 1.2f));   // abajo del borde: no tapan a Nico
            for (float y = L3WorldMin.y + 2f; y < L3WorldMax.y - 3f; y += 1.7f)
            {
                bool water = false;
                foreach (var r in L3Water) if (y > r.Min.y - 1f && y < r.Max.y + 0.6f) water = true;
                if (water) continue;
                if (Mathf.Abs(y - L3HollowLog.y) > 2.5f)
                    SwampTree(new Vector2(L3WorldMin.x + 0.8f + R(-0.3f, 0.3f), y + R(-0.3f, 0.3f)), R(1f, 1.2f));
                SwampTree(new Vector2(L3WorldMax.x - 0.8f + R(-0.3f, 0.3f), y + R(-0.3f, 0.3f)), R(1f, 1.2f));
            }
            var placed = new List<Vector2>();
            int tries = 0;
            while (placed.Count < 42 && tries++ < 6000)
            {
                Vector2 p = new Vector2(R(L3WorldMin.x + 2.5f, L3WorldMax.x - 2.5f), R(L3WorldMin.y + 2.5f, L3WorldMax.y - 3f));
                if (L3Reserved(p)) continue;
                bool close = false;
                foreach (var q in placed) if ((p - q).sqrMagnitude < 2.6f * 2.6f) { close = true; break; }
                if (close) continue;
                placed.Add(p);
                SwampTree(p, R(0.85f, 1.15f));
            }
        }

        static void BuildL3Decoration(Transform world)
        {
            var z = new GameObject("Decoración").transform; z.SetParent(_objects, false);
            string[] deco = { "prop_fern", "prop_grass", "prop_grass", "prop_mushroom_blue", "prop_fern", "prop_reeds", "prop_flower_blue" };
            int n = 0, tries = 0;
            while (n < 120 && tries++ < 6000)
            {
                Vector2 p = new Vector2(R(L3WorldMin.x + 1f, L3WorldMax.x - 1f), R(L3WorldMin.y + 1f, L3WorldMax.y - 2.5f));
                if (DistToPath(p) < 0.9f) continue;
                bool bad = false;
                foreach (var r in L3Water) if (L3InRect(r, p, 0.5f)) bad = true;
                foreach (var r in L3Mud) if (L3InRect(r, p, 0.2f)) bad = true;
                if (L3InRect(L3Corridor, p, 0.2f)) bad = true;
                foreach (var v in L3Plants) if ((p - new Vector2(v.x, v.y)).magnitude < 1.2f) bad = true;
                if (bad) continue;
                var sr = Prop("Decoración", deco[_rng.Next(deco.Length)], p, R(0.75f, 1.05f), _rng.NextDouble() < 0.5, z);
                sr.color = new Color(0.9f, 0.92f, 0.95f);
                n++;
            }

            // Niebla baja sobre el agua y el pantano
            var fog = new GameObject("Niebla").transform; fog.SetParent(world, false);
            for (int i = 0; i < 34; i++)
            {
                Vector2 p = new Vector2(R(L3WorldMin.x + 1f, L3WorldMax.x - 1f), R(L3WorldMin.y + 3f, L3WorldMax.y - 1f));
                var m = Tiled("Niebla", "fx_mist", p, Vector2.one * 4f, RaranesBuilder.SortingForeground, -5, fog);
                m.drawMode = SpriteDrawMode.Simple;
                m.transform.localScale = new Vector3(R(1.6f, 2.8f), R(0.7f, 1.1f), 1f);
                m.color = new Color(0.9f, 0.84f, 1f, R(0.12f, 0.22f));
            }
            foreach (var r in L3Water)
                for (float x = r.Min.x + 2f; x < r.Max.x; x += 5f)
                {
                    var m = Tiled("Niebla sobre el agua", "fx_mist", new Vector2(x + R(-1f, 1f), r.c.y + R(-1.5f, 1.5f)), Vector2.one * 4f, RaranesBuilder.SortingMidground, 10, fog);
                    m.drawMode = SpriteDrawMode.Simple;
                    m.transform.localScale = new Vector3(R(1.8f, 2.6f), R(0.6f, 0.9f), 1f);
                    m.color = new Color(0.86f, 0.82f, 1f, R(0.25f, 0.4f));
                }

            // Luciérnagas
            Material add = AssetFactory.GetAdditiveMaterial();
            var flies = new GameObject("Luciérnagas").transform; flies.SetParent(world, false);
            Vector2[] spots =
            {
                new Vector2(-18f, -9f), new Vector2(-6f, -7.2f), new Vector2(16f, -9f), new Vector2(-22f, 4f),
                new Vector2(-11f, 3f), new Vector2(12f, 6f), new Vector2(-20f, 14.5f), new Vector2(2f, 16.4f),
                new Vector2(18f, 14.5f), new Vector2(-15.5f, 27f), new Vector2(16f, 28.4f), new Vector2(0f, 28f),
                new Vector2(24f, -2f), new Vector2(-25f, -18f), new Vector2(22f, -18f), new Vector2(8f, 23f)
            };
            foreach (var s in spots) Firefly(flies, s, add, R(2.4f, 3.2f), 0.45f);
        }

        static void BuildL3Story(Transform world)
        {
            var z = new GameObject("Historia").transform; z.SetParent(world, false);
            Story("Aviso: lodo de práctica", new Vector2(0f, -18.1f), new Vector2(6f, 1.2f), z,
                "Nico: Lodo... aquí camino muy lento.",
                "Si brincas, te despegas un poco y avanzas más rápido. ¡Cuidado si Ssspencer te persigue en el lodo!");
            Story("Aviso: planta carnívora", new Vector2(-4f, -14.2f), new Vector2(3f, 1.2f), z,
                "Nico: Esa planta... ¡se mueve! Tiembla y se pone rosa justo antes de morder.",
                "Nico: Si muerde cuando estoy cerca, pierdo una vida. Paso cuando está cerrada.");
            Story("Aviso: la laguna", new Vector2(0f, -14.2f), new Vector2(5f, 1.2f), z,
                "Nico: La laguna de los nenúfares. No sé nadar: si caigo al agua, pierdo una vida.",
                "Nico: Al oeste, nenúfares firmes. En medio, un islote (doble brinco). Al este, nenúfares viejos...");
            Story("Aviso: nenúfares viejos", new Vector2(16f, -13.9f), new Vector2(3.4f, 1f), z,
                "Nico: Estos nenúfares tienen manchas... están viejos. Si me quedo parado, se hunden.",
                "¡Brinca de uno a otro sin detenerte!");
            Story("Aviso: islote", new Vector2(-6f, -13.9f), new Vector2(3f, 1f), z,
                "Nico: Hay una manzana en ese islote. Está lejos: brinco y, en el aire, ¡otra vez Espacio!");
            Story("Aviso: pasillo de plantas", new Vector2(-2.6f, 3f), new Vector2(1.4f, 3f), z,
                "Nico: Un pasillo de juncos lleno de plantas carnívoras... y al fondo, ¡una manzana!",
                "Nico: Muerden por turnos. Observo el ritmo y paso cuando se cierran.");
            Story("Aviso: campo de lodo", new Vector2(4f, 2.5f), new Vector2(1.2f, 4f), z,
                "Nico: Un campo de lodo con una manzana en medio. Si Ssspencer me ve aquí, no podré correr...");
            Story("Aviso: tronco hueco", L3HollowLog + new Vector2(2.4f, -1.6f), new Vector2(3f, 2f), z,
                "Nico: Un tronco hueco... sale una luz de adentro. ¿Adónde llevará? (E para entrar)");
            Story("Aviso: el charco grande", new Vector2(0f, 9.6f), new Vector2(6f, 1.2f), z,
                "Nico: El charco grande. Más allá, en la orilla norte, están las mejores manzanas.",
                "Nico: Nenúfares al oeste (uno viejo), la isla de la planta en medio, y un tronco roto al este.");
            Story("Aviso: huellas", L3TracksSpot + new Vector2(0f, -1.6f), new Vector2(5f, 1.6f), z,
                "Nico: Huellas de víbora... y pieles mudadas. Son de Ssspencer.",
                "Nico: Van hacia el norte. Allá empieza su territorio... ahí están las mejores manzanas.");
            var back = Story("Aviso: de regreso", new Vector2(0f, 22f), new Vector2(10f, 1.4f), z,
                "Nico: ¡Ya tengo las seis! De regreso a la madriguera... con cuidado en el agua.");
            back.requireAllApples = true;
            back.once = true;
            var back2 = Story("Aviso: de regreso (sur)", new Vector2(0f, 7f), new Vector2(10f, 1.4f), z,
                "Nico: ¡Ya tengo las seis! A la madriguera, cruzando la laguna.");
            back2.requireAllApples = true;
            back2.once = true;
        }
    }
}
