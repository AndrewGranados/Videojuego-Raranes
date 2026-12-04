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
    /// Nivel 4 — El territorio de Ssspencer (Día 4, anochecer). Vista superior, 8 manzanas.
    ///
    ///   LA GUARIDA (salientes de roca, y &gt; 16.6)   🍎 saliente oeste · 🍎 la cima (mirador: el gran árbol dorado)
    ///        ║ liana oeste                                  ║ liana este
    ///   franja de lianas  🍎 (entre los dos pasos)
    ///   ═══ MURALLA DE ROCAS ══ paso oeste ══════ paso este ══   ← Ssspencer los bloquea
    ///   territorio: 🍎 rincón oeste · 🍎 nido de mudas · madrigueras · salida de la cueva
    ///   ≈≈≈ LA GRIETA ≈≈ puente oeste ≈≈ paso angosto (doble brinco) ≈≈ puente este ≈≈  ← Ssspencer los bloquea
    ///   campo de huellas: 🍎 círculo de piedras · entrada de la cueva (🍎🍎 ❤ dentro, oscura)
    ///   MADRIGUERA DE NICO (inicio y meta)
    ///
    /// Ssspencer recorre siempre el mismo ciclo (puente oeste → paso oeste → paso este → puente este)
    /// y se enrosca un rato en cada uno: el jugador observa el patrón y cruza donde no está.
    /// El trazado vive en SceneFactory.Level04.Layout.cs, generado por tools/layout_level4.py.
    /// </summary>
    public static partial class SceneFactory
    {
        const string Level04Scene = "Level04_ElTerritorio";
        const int L4OrderRavine = 300, L4OrderStoneBridge = 320, L4OrderTrack = 280;
        const float L4CaveY = -80f;
        static readonly Vector2 L4CaveMin = new Vector2(-4f, -89f);
        static readonly Vector2 L4CaveMax = new Vector2(42f, -70f);
        static readonly Vector2[] L4CaveApples = { new Vector2(10.5f, -73.6f), new Vector2(22.5f, -75.4f) };
        static readonly Vector2 L4CaveHeart = new Vector2(10.5f, -85.4f);

        // Paleta del anochecer
        static readonly Color L4Dusk = new Color(0.86f, 0.78f, 0.8f);       // props del suelo
        static readonly Color L4RockTint = new Color(0.86f, 0.82f, 0.84f);
        static readonly Color L4BushTint = new Color(0.78f, 0.82f, 0.86f);

        static void BuildLevel04()
        {
            TerritoryArt.GenerateAll();
            _rng = new System.Random(44);
            _pathPts.Clear();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            AddGameSystems();
            AddMusicCue("Assets/Audio/Music/TerritoryMusic.wav");
            Camera cam = CreateCamera(new Color(0.2f, 0.18f, 0.22f), 6f, new Vector3(0f, L4Spawn.y + 1f, -10f));

            GameObject world = new GameObject("World");
            _objects = new GameObject("Objetos").transform;
            _objects.SetParent(world.transform, false);

            BuildL4Tilemaps(world.transform);

            // --- Áreas: el territorio y la cueva de las mudas (oscura)
            LevelArea territory = new GameObject("Área: Territorio de Ssspencer").AddComponent<LevelArea>();
            territory.transform.SetParent(world.transform, false);
            territory.displayName = "El territorio de Ssspencer";
            territory.worldMin = L4WorldMin; territory.worldMax = L4WorldMax;
            territory.music = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Music/TerritoryMusic.wav");

            LevelArea cave = new GameObject("Área: Cueva de las mudas").AddComponent<LevelArea>();
            cave.transform.SetParent(world.transform, false);
            cave.displayName = "La cueva de las mudas";
            cave.worldMin = L4CaveMin; cave.worldMax = L4CaveMax;
            cave.music = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Music/BurrowAmbience.wav");
            cave.dark = true;
            cave.playerTint = new Color(0.72f, 0.7f, 0.8f);
            cave.entranceLabel = "Cueva";
            cave.firstVisitMessage = "La cueva de las mudas... Huele a piel vieja de víbora. Las luciérnagas alumbran el camino.";

            // --- Caminos (con las huellas de Ssspencer)
            var paths = new GameObject("Caminos").transform; paths.SetParent(world.transform, false);
            foreach (var p in L4Paths) PathLine(paths, p);

            Transform home = BuildL4Home(world.transform, out ShelterZone shelter);
            BuildL4Walls(world.transform);
            BuildL4Ravine(world.transform);
            BuildL4Lows();
            SnakeHole[] holes = BuildL4SnakeHoles(world.transform);
            var hides = new GameObject("HideSpots").transform; hides.SetParent(world.transform, false);
            foreach (var h in L4Hides)
            {
                PlaceHide(h, hides);
                var hs = hides.GetChild(hides.childCount - 1).GetComponent<SpriteRenderer>();
                if (hs != null) hs.color = L4BushTint;
            }

            Transform[] lianaPoints = BuildL4Lair(world.transform);
            Transform caveExitHint = BuildL4Cave(world.transform, territory, cave, out Transform caveEntrance);
            cave.exitHint = caveExitHint;
            cave.entranceHint = caveEntrance;

            BuildL4Fill();
            BuildL4Decoration(world.transform);
            BuildL4Story(world.transform);
            BuildBoundsRect(world.transform, L4WorldMin, L4WorldMax);

            // --- Jugador
            GameObject spawn = new GameObject("SpawnPoint");
            spawn.transform.SetParent(world.transform, false);
            spawn.transform.position = L4Spawn;
            GameObject player = InstantiatePrefab("Assets/Prefabs/Characters/Nico.prefab", spawn.transform.position, world.transform);
            player.name = "Nico";
            PlayerController pc = player.GetComponent<PlayerController>();
            pc.spawnPoint = spawn.transform;
            pc.allowDoubleJump = true;

            // --- Ssspencer: más rápido, recorre sus madrigueras en orden y bloquea puentes y pasos
            GameObject enemy = InstantiatePrefab("Assets/Prefabs/Enemies/Ssspencer.prefab", holes[0].EmergePoint, world.transform);
            enemy.name = "Ssspencer";
            EnemyAI ai = enemy.GetComponent<EnemyAI>();
            ai.player = player.transform;
            ai.holes = holes;
            ai.startHole = 0;
            ai.sequentialHoles = true;
            ai.blockSpots = (Vector2[])L4BlockSpots.Clone();
            ai.blockTime = 7f;
            ai.blockDetectionRange = 3.2f;
            ai.territoryCenter = holes[0].transform.position;
            ai.leashRange = 7.5f;
            ai.patrolSpeed = 1.8f;
            ai.chaseSpeed = 3.4f;
            ai.detectionRange = 5f;
            ai.undergroundMin = 1.6f; ai.undergroundMax = 2.2f;
            ai.warnTime = 1.3f;
            ai.burrowEveryMin = 5f; ai.burrowEveryMax = 7f;

            // --- Manzanas (6 en el territorio y 2 en la cueva)
            GameObject applesRoot = new GameObject("Apples");
            applesRoot.transform.SetParent(world.transform, false);
            foreach (var a in L4Apples) CreateApple(applesRoot.transform, a);
            foreach (var a in L4CaveApples) CreateApple(applesRoot.transform, a);

            // --- Cámara
            CameraFollow2D follow = cam.gameObject.AddComponent<CameraFollow2D>();
            follow.target = player.transform;
            follow.smoothTime = 0.16f;
            follow.offset = new Vector2(0f, 0.5f);
            follow.lookAhead = 1.4f;
            follow.pixelSnap = false;
            follow.useBounds = true;
            float halfH = 6f, halfW = 6f * 16f / 9f;
            follow.minX = L4WorldMin.x + halfW; follow.maxX = L4WorldMax.x - halfW;
            follow.minY = L4WorldMin.y + halfH; follow.maxY = L4WorldMax.y - halfH;

            // --- HUD
            Canvas canvas = CreateCanvas("LevelCanvas", 10);
            BuildLevelHud(canvas, out UIManager ui, out PauseManager pause);
            pause.gameObject.SetActive(true);
            var tint = canvas.GetComponent<DayTint>();
            if (tint != null)
            {
                tint.morning = new Color(0.86f, 0.42f, 0.34f, 0.16f);    // anochecer naranja
                tint.afternoon = new Color(0.18f, 0.2f, 0.48f, 0.34f);   // noche azul: se oscurece con cada manzana
            }
            var hintText = canvas.transform.Find("PauseHint");
            if (hintText != null)
                hintText.GetComponent<Text>().text = "WASD: moverse  ·  Espacio x2: doble brinco  ·  W/S: trepar  ·  E: entrar  ·  Esc: pausa";
            var arrow = canvas.GetComponentInChildren<ObjectiveArrow>(true);
            if (arrow != null)
            {
                arrow.player = player.transform;
                arrow.refuge = home;
                arrow.refugeLabel = "Madriguera";
                arrow.floorSplitsY = new[] { L4Floor1Y };
                arrow.links = lianaPoints;
                arrow.linkFloor = new int[L4Lianas.Length];
                for (int i = 0; i < L4Lianas.Length; i++) arrow.linkFloor[i] = L4Lianas[i].floor;
            }

            var areas = new GameObject("AreaManager").AddComponent<AreaManager>();
            areas.startArea = territory;
            areas.player = pc;
            areas.cameraFollow = follow;
            areas.ui = ui;
            var glow = player.transform.Find("Brillo");
            if (glow != null) areas.playerGlow = glow.gameObject;

            GameObject lmGo = new GameObject("LevelManager");
            LevelManager lm = lmGo.AddComponent<LevelManager>();
            lm.levelNumber = 4;
            lm.levelDisplayName = "El territorio de Ssspencer";
            lm.applesRequired = 8;
            lm.killY = -9999f;
            lm.nextLevelScene = "Level05_LaGranManzana";
            lm.enableDoubleJump = true;
            lm.homeName = "a la madriguera";
            lm.player = pc;
            lm.enemy = ai;
            lm.ui = ui;
            lm.spawnPoint = spawn.transform;
            lm.introLines = new[]
            {
                "Nico: Día 4. Raranes ya se sienta sola, pero todavía está débil... Hoy necesito 8 manzanas.",
                "Nico: Las únicas que quedan están en el territorio de Ssspencer. Y ya está anocheciendo.",
                "Nico: Ssspencer es más rápido aquí y vigila los puentes. Antes de cruzar, tengo que observarlo."
            };
            lm.winMessage = "¡Ocho manzanas! Nico vuelve a la madriguera bajo las primeras estrellas.";
            shelter.level = lm;

            SaveScene(scene, Level04Scene);
        }

        // ================================================================== suelo

        static void BuildL4Tilemaps(Transform world)
        {
            var grid = new GameObject("Grid").AddComponent<Grid>();
            grid.transform.SetParent(world, false);
            Tilemap ground = NewTilemap(grid.transform, "Tierra del territorio", OrderGrass, Color.white);
            Tilemap below = NewTilemap(grid.transform, "Bosque allá abajo (guarida)", OrderCanopyFloor, new Color(0.42f, 0.46f, 0.6f));
            Color caveCol = new Color(0.5f, 0.47f, 0.52f);
            Tilemap caveFloor = NewTilemap(grid.transform, "Cueva - suelo", OrderGrass, caveCol);
            Tilemap caveWalls = NewTilemap(grid.transform, "Cueva - paredes", OrderGrass + 1, caveCol * 0.8f);
            caveWalls.gameObject.AddComponent<TilemapCollider2D>();

            Tile a = MakeTile("tile_earth_a"), b = MakeTile("tile_earth_b"), c = MakeTile("tile_earth_c");
            Tile far = MakeTile("tile_canopy_far");
            int y1 = Mathf.CeilToInt(L4Floor1Y);
            for (int x = (int)L4WorldMin.x - 8; x < (int)L4WorldMax.x + 8; x++)
                for (int y = (int)L4WorldMin.y - 8; y < (int)L4WorldMax.y + 8; y++)
                {
                    var cell = new Vector3Int(x, y, 0);
                    if (y >= y1) { below.SetTile(cell, far); continue; }
                    double r = _rng.NextDouble();
                    ground.SetTile(cell, r < 0.62 ? a : (r < 0.84 ? b : c));
                    // cerca de la madriguera de Nico todavía hay luz; hacia el norte, el territorio se oscurece
                    float k = Mathf.InverseLerp(-20f, 12f, y);
                    ground.SetTileFlags(cell, TileFlags.None);
                    ground.SetColor(cell, Color.Lerp(new Color(1.04f, 0.98f, 0.94f), new Color(0.78f, 0.76f, 0.82f), k));
                }

            // Cueva: suelo = unión de cuartos y túneles; paredes = borde alrededor
            var rooms = new[]
            {
                new RectInt(-2, -83, 5, 6),    // entrada (bajo el campo de huellas)
                new RectInt(3, -81, 16, 3),    // túnel 1 (con un pozo)
                new RectInt(8, -78, 5, 6),     // cámara norte: manzana
                new RectInt(9, -87, 3, 6),     // cámara sur: corazón escondido
                new RectInt(19, -85, 7, 11),   // la sala de las mudas: manzana
                new RectInt(26, -81, 9, 3),    // túnel 2 (pozo ancho: doble brinco)
                new RectInt(35, -83, 5, 7),    // salida (al norte de la grieta)
            };
            var floorSet = new HashSet<Vector2Int>();
            foreach (var rc in rooms)
                for (int x = rc.xMin; x < rc.xMax; x++)
                    for (int y = rc.yMin; y < rc.yMax; y++) floorSet.Add(new Vector2Int(x, y));
            Tile cf = MakeTile("tile_burrow"), cw = MakeTile("tile_burrow_wall", true);
            for (int x = (int)L4CaveMin.x - 8; x <= (int)L4CaveMax.x + 8; x++)
                for (int y = (int)L4CaveMin.y - 8; y <= (int)L4CaveMax.y + 8; y++)
                {
                    var cell = new Vector3Int(x, y, 0);
                    if (floorSet.Contains(new Vector2Int(x, y))) caveFloor.SetTile(cell, cf);
                    else caveWalls.SetTile(cell, cw);
                }
        }

        static Transform BuildL4Home(Transform world, out ShelterZone zone)
        {
            GameObject refuge = InstantiatePrefab("Assets/Prefabs/Environment/Refugio.prefab", L4Home, world);
            refuge.name = "Refugio";
            var sr = refuge.GetComponent<SpriteRenderer>();
            if (sr != null) sr.sortingOrder = YSort.OrderFor(L4Home.y);
            zone = refuge.GetComponentInChildren<ShelterZone>();
            var z = new GameObject("Zona: Madriguera de Nico").transform; z.SetParent(_objects, false);
            Prop("Flor", "prop_flower_blue", L4Home + new Vector2(-2.4f, -0.6f), 1f, false, z).color = L4Dusk;
            Prop("Hongos", "prop_mushroom_blue", L4Home + new Vector2(2.6f, -0.4f), 1f, false, z).color = L4Dusk;
            Prop("Letrero: territorio de Ssspencer", "prop_sign", new Vector2(2.6f, -15.6f), 1f, false, z).color = L4Dusk;
            return zone != null ? zone.transform : refuge.transform;
        }

        static void BuildL4Walls(Transform world)
        {
            var w = new GameObject("Paredes del suelo").transform; w.SetParent(world, false);
            foreach (var r in L4Walls)
            {
                Wall(r.name, r.c, r.size, w);
                Vector2 mn = r.Min, mx = r.Max;
                bool horizontal = r.size.x >= r.size.y;
                float len = horizontal ? r.size.x : r.size.y;
                float step = r.vis == "spires" ? 1.25f : 1.0f;
                int n = Mathf.Max(1, Mathf.RoundToInt(len / step));
                for (int i = 0; i <= n; i++)
                {
                    float t = n == 0 ? 0.5f : i / (float)n;
                    Vector2 p = horizontal ? new Vector2(Mathf.Lerp(mn.x + 0.4f, mx.x - 0.4f, t), r.c.y - 0.35f)
                                           : new Vector2(r.c.x, Mathf.Lerp(mn.y, mx.y - 0.4f, t) - 0.2f);
                    p += new Vector2(R(-0.12f, 0.12f), R(-0.1f, 0.1f));
                    SpriteRenderer s;
                    if (r.vis == "spires")
                        s = Prop(r.name, _rng.NextDouble() < 0.7 ? "prop_spire" : "prop_rock_big", p, R(0.85f, 1.1f), _rng.NextDouble() < 0.5, _objects);
                    else
                        s = Prop(r.name, _rng.NextDouble() < 0.55 ? "prop_rock_big" : "prop_rock", p, R(0.75f, 0.95f), _rng.NextDouble() < 0.5, _objects);
                    s.color = L4RockTint;
                }
            }
        }

        static void BuildL4Ravine(Transform world)
        {
            var z = new GameObject("La grieta").transform; z.SetParent(world, false);
            foreach (var r in L4Pits)
            {
                var go = new GameObject(r.name);
                go.transform.SetParent(z, false);
                go.transform.position = r.c;
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = TDS("fx_ravine");
                sr.drawMode = SpriteDrawMode.Tiled;
                sr.tileMode = SpriteTileMode.Continuous;
                sr.size = new Vector2(r.size.x, 5.2f);
                sr.sortingLayerName = RaranesBuilder.SortingBackground;
                sr.sortingOrder = L4OrderRavine;
                go.transform.localScale = new Vector3(1f, r.size.y / 5.2f, 1f);
                var box = go.AddComponent<BoxCollider2D>();
                box.isTrigger = true;
                box.size = new Vector2(r.size.x, 5.2f); // = r.size al aplicar la escala
                var pit = go.AddComponent<PitHole>();
                pit.costsLife = r.flag;
                pit.fallMessage = "¡Nico cayó a la grieta!";
            }
            // Rocas que tapan las esquinas donde la grieta cambia de ancho
            foreach (float x in new[] { -4f, 4f })
                foreach (float dy in new[] { -2.1f, 1.9f })
                    Prop("Roca del borde", "prop_rock_big", new Vector2(x, L4RavineY + dy), R(0.75f, 0.9f), _rng.NextDouble() < 0.5, z).color = L4RockTint;

            // Puentes de piedra (suelo firme sobre la grieta)
            foreach (var b in L4StoneBridges)
            {
                var shadow = Tiled(b.name + " (sombra)", "tile_stonebridge", b.c + new Vector2(0.18f, -0.05f), b.size - new Vector2(0f, 0.3f), RaranesBuilder.SortingBackground, L4OrderStoneBridge - 1, z);
                shadow.color = new Color(0f, 0f, 0f, 0.45f);
                Tiled(b.name, "tile_stonebridge", b.c, b.size, RaranesBuilder.SortingBackground, L4OrderStoneBridge, z);
                // piedras a los lados del puente (sin colisión)
                for (float y = b.Min.y + 0.3f; y <= b.Max.y - 0.2f; y += 1.1f)
                {
                    Prop("Piedra del puente", "prop_stone", new Vector2(b.Min.x - 0.05f, y), 0.45f, false, z).color = L4RockTint;
                    Prop("Piedra del puente", "prop_stone", new Vector2(b.Max.x + 0.05f, y), 0.45f, true, z).color = L4RockTint;
                }
            }
        }

        static void BuildL4Lows()
        {
            var z = new GameObject("Obstáculos para brincar").transform; z.SetParent(_objects, false);
            foreach (var r in L4Lows)
            {
                bool rock = r.name == "prop_rock";
                var sr = Prop(rock ? "Piedra (brincar)" : "Tronco seco (brincar)", r.name, r.c - new Vector2(0f, r.size.y * 0.5f),
                    rock ? 0.9f : 1f, _rng.NextDouble() < 0.5, z);
                sr.color = rock ? L4RockTint : L4Dusk;
                Low(Footprint(sr, r.size.x, r.size.y));
            }
        }

        static SnakeHole[] BuildL4SnakeHoles(Transform world)
        {
            var z = new GameObject("Madrigueras de Ssspencer").transform; z.SetParent(world, false);
            string[] names = { "puente oeste", "paso oeste", "paso este", "puente este" };
            var list = new List<SnakeHole>();
            for (int i = 0; i < L4SnakeHoles.Length; i++)
            {
                var sr = Prop($"Madriguera de Ssspencer {i + 1} ({names[i % names.Length]})", "prop_snakehole", L4SnakeHoles[i], 1f, i % 2 == 1, z);
                sr.color = L4Dusk;
                var hole = sr.gameObject.AddComponent<SnakeHole>();
                hole.spriteRenderer = sr;
                hole.dustSprite = TDS("fx_dust");
                hole.emergeOffset = new Vector2(0f, -0.3f);
                list.Add(hole);
                // Mudas de piel donde Ssspencer se enrosca: pista de que ese lugar es suyo
                Decal(z, "Muda de piel (aquí descansa Ssspencer)", "fx_shedskin", L4BlockSpots[i] + new Vector2(0.9f, 0.6f), R(-30f, 30f), 0.55f, 0.75f);
            }
            return list.ToArray();
        }

        // ================================================================== la guarida (piso 1)

        static Transform[] BuildL4Lair(Transform world)
        {
            var z = new GameObject("Zona: La guarida de Ssspencer").transform; z.SetParent(world, false);
            float F1 = L4Floor1Y, xMin = L4WorldMin.x, xMax = L4WorldMax.x;

            // Fila de pilares de roca: el borde de la guarida (solo se sube por las lianas)
            for (float x = xMin; x <= xMax; x += 1.4f)
            {
                bool nearLiana = false;
                foreach (var l in L4Lianas) if (Mathf.Abs(x - l.c.x) < 1.7f) nearLiana = true;
                if (nearLiana) continue;
                var s = Prop("Pilar de roca", _rng.NextDouble() < 0.75 ? "prop_spire" : "prop_rock_big",
                    new Vector2(x + R(-0.2f, 0.2f), F1 - 0.5f), R(1.0f, 1.25f), _rng.NextDouble() < 0.5, z);
                s.color = new Color(0.78f, 0.76f, 0.82f);
                s.sortingLayerName = RaranesBuilder.SortingMidground;
                s.sortingOrder = 30;
            }
            L4BandEdge("Borde de la guarida", F1 + 0.2f, 0, z);

            // Abajo de la guarida: copas del bosque lejano y bruma nocturna
            for (int i = 0; i < 40; i++)
            {
                Vector2 p = new Vector2(R(xMin + 1f, xMax - 1f), R(F1 + 1.5f, L4WorldMax.y - 0.5f));
                CanopyCrown(z, p, R(0.6f, 1.1f), new Color(0.32f, 0.36f, 0.48f), OrderCanopyFloor + 1);
            }
            for (int i = 0; i < 24; i++)
            {
                Vector2 p = new Vector2(R(xMin + 1f, xMax - 1f), R(F1 + 0.5f, L4WorldMax.y - 0.5f));
                var m = Tiled("Bruma", "fx_mist", p, Vector2.one * 4f, RaranesBuilder.SortingMidground, 20, z);
                m.drawMode = SpriteDrawMode.Simple;
                m.transform.localScale = new Vector3(R(1.2f, 2.2f), R(0.8f, 1.3f), 1f);
                m.color = new Color(0.75f, 0.78f, 0.95f, R(0.3f, 0.5f));
            }

            // El gran árbol dorado, a lo lejos (se ve desde la cima)
            Material add = AssetFactory.GetAdditiveMaterial();
            Vector2 goldPos = new Vector2(8.4f, 39.4f); // a la derecha de la cima: no queda detrás del HUD
            var halo = new GameObject("Brillo del árbol dorado");
            halo.transform.SetParent(z, false);
            halo.transform.position = goldPos + new Vector2(0f, 3.4f);
            halo.transform.localScale = new Vector3(5.5f, 5.5f, 1f);
            var hsr = halo.AddComponent<SpriteRenderer>();
            hsr.sprite = TDS("fx_glow");
            hsr.sharedMaterial = add;
            hsr.color = new Color(1f, 0.8f, 0.3f, 0.45f);
            hsr.sortingLayerName = RaranesBuilder.SortingBackground;
            hsr.sortingOrder = OrderCanopyFloor + 20;
            var gold = Prop("El gran árbol dorado (a lo lejos)", "prop_goldtree", goldPos, 0.9f, false, z);
            gold.sortingLayerName = RaranesBuilder.SortingBackground;
            gold.sortingOrder = OrderCanopyFloor + 21;
            gold.color = new Color(1f, 0.95f, 0.85f, 0.92f);
            var front = Tiled("Bruma (delante del árbol dorado)", "fx_mist", goldPos + new Vector2(0f, 0.6f), Vector2.one * 4f, RaranesBuilder.SortingBackground, OrderCanopyFloor + 22, z);
            front.drawMode = SpriteDrawMode.Simple;
            front.transform.localScale = new Vector3(2.6f, 0.9f, 1f);
            front.color = new Color(0.8f, 0.82f, 1f, 0.55f);

            // Zona de caída (toda la guarida)
            Trigger<CanopyZone>("Zona de caída (guarida)", new Vector2(0f, (F1 + 0.4f + L4WorldMax.y) * 0.5f),
                new Vector2(xMax - xMin, L4WorldMax.y - F1 - 0.4f), z).fallMessages = new[]
            {
                "¡Uy! Nico cayó de las rocas de la guarida. Usa el doble brinco en los huecos grandes.",
                "Las rocas de la guarida son traicioneras... ¡con cuidado!",
                "Fuera de las rocas solo hay vacío."
            };

            foreach (var d in L4Decks) LedgeDeck(d, z);
            foreach (var b in L4Bridges) VineBridge(b, z);

            var points = new Transform[L4Lianas.Length];
            for (int i = 0; i < L4Lianas.Length; i++)
            {
                var l = L4Lianas[i];
                Vector2 mn = l.Min, mx = l.Max;
                var vis = Prop(l.name, "prop_liana", new Vector2(l.c.x, mn.y - 0.2f), 1f, i % 2 == 1, z);
                vis.transform.localScale = new Vector3(1.3f, (mx.y - mn.y + 0.2f) / 3.45f, 1f);
                vis.sortingLayerName = RaranesBuilder.SortingMidground;
                vis.sortingOrder = OrderDeck - 2;
                vis.color = new Color(0.82f, 0.86f, 0.8f);
                var climb = Trigger<ClimbZone>(l.name + " (trepar)", l.c, new Vector2(1.3f, l.size.y), z);
                float top0 = F1 - 0.1f;
                var deck = Trigger<CanopyDeck>(l.name + " (seguro)", new Vector2(l.c.x, (top0 + mx.y + 0.3f) * 0.5f), new Vector2(1.6f, mx.y + 0.3f - top0), z);
                deck.safePoint = Point(l.name + " (punto seguro)", new Vector2(l.c.x, mx.y + 0.6f), z);
                points[i] = climb.transform;
            }
            return points;
        }

        static void L4BandEdge(string name, float y, int lowerFloor, Transform parent)
        {
            var gaps = new List<float>();
            foreach (var l in L4Lianas) if (l.floor == lowerFloor) gaps.Add(l.c.x);
            gaps.Sort();
            float x = L4WorldMin.x, g = 1.0f;
            int k = 0;
            foreach (float gx in gaps)
            {
                float x1 = gx - g;
                if (x1 > x) Wall($"{name} ({k++})", new Vector2((x + x1) * 0.5f, y), new Vector2(x1 - x, 0.6f), parent);
                x = gx + g;
            }
            if (L4WorldMax.x > x) Wall($"{name} ({k})", new Vector2((x + L4WorldMax.x) * 0.5f, y), new Vector2(L4WorldMax.x - x, 0.6f), parent);
        }

        static void LedgeDeck(L2Rect d, Transform parent)
        {
            var shadow = Tiled(d.name + " (sombra)", "tile_ledge", d.c + new Vector2(0.4f, -0.7f), d.size, RaranesBuilder.SortingMidground, OrderDeckShadow, parent);
            shadow.color = new Color(0f, 0f, 0f, 0.5f);
            Tiled(d.name, "tile_ledge", d.c, d.size, RaranesBuilder.SortingMidground, OrderDeck, parent).color = new Color(0.92f, 0.9f, 0.94f);
            // piedras sueltas en el borde (debajo de la losa), para que parezca un saliente de roca
            int n = Mathf.CeilToInt((d.size.x + d.size.y) * 0.9f);
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)n;
                Vector2 p = PerimeterPoint(d, t) + new Vector2(R(-0.1f, 0.1f), R(-0.25f, 0.05f));
                var s = Prop("Piedra del saliente", _rng.NextDouble() < 0.5 ? "prop_rock" : "prop_stone", p, R(0.45f, 0.7f), _rng.NextDouble() < 0.5, parent);
                s.sortingLayerName = RaranesBuilder.SortingMidground;
                s.sortingOrder = OrderDeckShadow - 1;
                s.color = new Color(0.8f, 0.78f, 0.84f);
            }
            var deck = Trigger<CanopyDeck>(d.name + " (seguro)", d.c, d.size, parent);
            deck.safePoint = deck.transform;
        }

        static Vector2 PerimeterPoint(L2Rect d, float t)
        {
            float w = d.size.x, h = d.size.y, per = 2f * (w + h), s = t * per;
            Vector2 mn = d.Min;
            if (s < w) return new Vector2(mn.x + s, mn.y);
            s -= w; if (s < h) return new Vector2(mn.x + w, mn.y + s);
            s -= h; if (s < w) return new Vector2(mn.x + w - s, mn.y + h);
            s -= w; return new Vector2(mn.x, mn.y + h - s);
        }

        // ================================================================== la cueva de las mudas

        static Transform BuildL4Cave(Transform world, LevelArea territory, LevelArea cave, out Transform entranceHint)
        {
            var z = new GameObject("Zona: Cueva de las mudas").transform; z.SetParent(world, false);
            Material add = AssetFactory.GetAdditiveMaterial();

            // Entradas en el territorio: al sur de la grieta y al norte (la cueva pasa por debajo)
            var inMouth = Prop("Cueva de las mudas (entrada)", "prop_cave", L4CaveIn, 1f, false, z);
            inMouth.color = L4RockTint;
            var outMouth = Prop("Cueva de las mudas (salida)", "prop_cave", L4CaveOut, 1f, true, z);
            outMouth.color = L4RockTint;
            Decal(z, "Muda de piel", "fx_shedskin", L4CaveIn + new Vector2(1.7f, -0.6f), 20f, 0.6f, 0.8f);
            Decal(z, "Huellas", "fx_snaketrack", L4CaveIn + new Vector2(-0.2f, -1.2f), -15f, 0.8f, 0.75f);
            for (int i = 0; i < 3; i++) Firefly(z, L4CaveIn + new Vector2(R(-1.4f, 1.4f), R(0.4f, 1.8f)), add, 1.8f, 0.4f);

            Transform arriveIn = Point("Llegada: entrada de la cueva", L4CaveIn + new Vector2(0f, -1.5f), z);
            Transform arriveOut = Point("Llegada: salida de la cueva", L4CaveOut + new Vector2(0f, -1.4f), z);
            Transform caveArriveEntry = Point("Llegada: cueva (entrada)", new Vector2(0.5f, -80.6f), z);
            Transform caveArriveExit = Point("Llegada: cueva (salida)", new Vector2(37.5f, -79.6f), z);
            MakePortal("Portal: entrar a la cueva (sur)", L4CaveIn + new Vector2(0f, 0.35f), caveArriveEntry, cave, "E: entrar a la cueva", z);
            MakePortal("Portal: entrar a la cueva (norte)", L4CaveOut + new Vector2(0f, 0.35f), caveArriveExit, cave, "E: entrar a la cueva", z);
            entranceHint = arriveIn;

            Vector2 upEntry = new Vector2(0.5f, -78.3f), upExit = new Vector2(37.5f, -77.4f);
            var h1 = Prop("Agujero (subir: campo de huellas)", "prop_hole", upEntry, 1f, false, z);
            var h2 = Prop("Agujero (subir: territorio, al norte de la grieta)", "prop_hole", upExit, 1f, false, z);
            h1.color = h2.color = new Color(0.8f, 0.75f, 0.85f);
            MakePortal("Portal: subir (campo de huellas)", upEntry + new Vector2(0f, 0.45f), arriveIn, territory, "E: subir (campo de huellas)", z);
            MakePortal("Portal: subir (territorio)", upExit + new Vector2(0f, 0.45f), arriveOut, territory, "E: subir (al otro lado de la grieta)", z);

            // Pozos dentro de la cueva
            var pits = new[]
            {
                new L2Rect("Pozo oscuro", 15.9f, -79.5f, 1.8f, 3.0f, 0, true),
                new L2Rect("Pozo ancho (doble brinco)", 30.5f, -79.5f, 3.0f, 3.0f, 0, true),
            };
            foreach (var r in pits)
            {
                var go = new GameObject(r.name);
                go.transform.SetParent(z, false);
                go.transform.position = r.c;
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = TDS("fx_pit");
                sr.sortingLayerName = RaranesBuilder.SortingBackground;
                sr.sortingOrder = L2OrderPit;
                sr.color = new Color(0.7f, 0.66f, 0.75f);
                go.transform.localScale = new Vector3(r.size.x / 2.3f, r.size.y / 1.15f, 1f);
                var box = go.AddComponent<BoxCollider2D>();
                box.isTrigger = true;
                box.size = new Vector2(2.3f, 1.15f);
                var pit = go.AddComponent<PitHole>();
                pit.costsLife = true;
                pit.fallMessage = "¡Nico cayó a un pozo de la cueva!";
            }
            // Obstáculo bajo en la sala de las mudas
            var rock = Prop("Piedra (brincar)", "prop_rock", new Vector2(22.5f, -80.6f), 0.9f, false, z);
            rock.color = new Color(0.62f, 0.58f, 0.68f);
            Low(Footprint(rock, 1.2f, 0.5f));

            // Corazón escondido en la cámara sur
            GameObject heart = new GameObject("Corazón extra");
            heart.transform.SetParent(z, false);
            heart.transform.position = L4CaveHeart;
            var hs = heart.AddComponent<SpriteRenderer>();
            hs.sprite = TDS("item_heart");
            hs.sortingLayerName = RaranesBuilder.SortingProps;
            hs.sortingOrder = 10;
            var hc = heart.AddComponent<CircleCollider2D>();
            hc.isTrigger = true; hc.radius = 0.5f;
            var hp = heart.AddComponent<HeartPickup>();
            hp.spriteRenderer = hs;
            hp.message = "¡Un corazón escondido entre las mudas! Nico tiene una vida extra.";
            Firefly(z, L4CaveHeart + new Vector2(0f, 0.2f), add, 3.8f, 0.65f, 0.1f).color = new Color(1f, 0.55f, 0.6f, 0.5f);

            // Mudas de piel por toda la cueva y luciérnagas para alumbrar
            Vector2[] skins =
            {
                new Vector2(1.5f, -82f), new Vector2(6f, -80.5f), new Vector2(11.5f, -76f), new Vector2(20f, -83.5f),
                new Vector2(24.5f, -78f), new Vector2(21f, -77f), new Vector2(28f, -80.2f), new Vector2(37f, -82f)
            };
            foreach (var s in skins) Decal(z, "Muda de piel", "fx_shedskin", s, R(-40f, 40f), R(0.55f, 0.8f), 0.7f);
            Vector2[] flies =
            {
                new Vector2(0f, -80f), new Vector2(5f, -79.5f), new Vector2(10.5f, -75f), new Vector2(13.5f, -79.6f),
                new Vector2(18f, -79.4f), new Vector2(20.5f, -76.5f), new Vector2(24.5f, -83f), new Vector2(22.5f, -79f),
                new Vector2(28f, -79.4f), new Vector2(33f, -79.6f), new Vector2(37.5f, -80.5f), new Vector2(10.5f, -83f)
            };
            foreach (var f in flies) Firefly(z, f, add, R(2.8f, 3.6f), 0.55f);
            foreach (var p in new[] { new Vector2(-1.4f, -82.4f), new Vector2(25.2f, -84.4f), new Vector2(19.6f, -75f), new Vector2(39.2f, -82.4f) })
                Prop("Piedra", "prop_rock", p, 0.8f, _rng.NextDouble() < 0.5, z).color = new Color(0.55f, 0.52f, 0.62f);

            Story("Aviso: pozo oscuro", new Vector2(13.6f, -79.5f), new Vector2(1.2f, 3f), z,
                "Nico: Un pozo... no se ve el fondo. ¡A brincar!");
            Story("Aviso: pozo ancho", new Vector2(27.8f, -79.5f), new Vector2(1.2f, 3f), z,
                "Nico: Este pozo es más ancho. Brinco y, en el aire, ¡otra vez Espacio!");
            return h2.transform;
        }

        // ================================================================== relleno y decoración

        /// <summary>Marca plana sobre el suelo (huellas, mudas): debajo de los personajes.</summary>
        static SpriteRenderer Decal(Transform parent, string name, string sprite, Vector2 pos, float angle, float scale, float alpha)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.rotation = Quaternion.Euler(0f, 0f, angle);
            go.transform.localScale = new Vector3(scale, scale, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = TDS(sprite);
            sr.color = new Color(1f, 1f, 1f, alpha);
            sr.sortingLayerName = RaranesBuilder.SortingBackground;
            sr.sortingOrder = L4OrderTrack;
            return sr;
        }

        static bool L4Reserved(Vector2 p, float margin = 0f)
        {
            if (p.y > 7.0f) return true;                                                // muralla, franja de lianas y guarida
            if (Mathf.Abs(p.y - L4RavineY) < 4.2f) return true;                         // la grieta
            if ((p - L4Home).magnitude < 6f) return true;
            if (DistToPath(p) < 1.8f + margin) return true;
            if (p.x > -15f && p.x < -5f && p.y > -19f && p.y < -9f) return true;       // círculo de piedras
            if ((p - L4CaveIn).magnitude < 3.6f || (p - L4CaveOut).magnitude < 3.6f) return true;
            foreach (var h in L4SnakeHoles) if ((p - h).magnitude < 3f) return true;
            foreach (var s in L4BlockSpots) if ((p - s).magnitude < 3f) return true;
            foreach (var h in L4Hides) if ((p - h).magnitude < 1.6f) return true;
            foreach (var a in L4Apples) if ((p - a).magnitude < 2.2f) return true;
            return false;
        }

        static void DeadTree(Vector2 pos, float scale, bool collider = true, Transform parent = null)
        {
            var sr = Prop("Árbol seco", "prop_deadtree", pos, scale, _rng.NextDouble() < 0.5, parent);
            sr.color = new Color(0.86f, 0.84f, 0.9f);
            if (collider) Footprint(sr, 0.6f * scale, 0.4f * scale);
        }

        static void BuildL4Fill()
        {
            var z = new GameObject("Árboles secos").transform; z.SetParent(_objects, false);
            // borde sur y bordes laterales (hasta la grieta y entre la grieta y la muralla)
            for (float x = L4WorldMin.x; x <= L4WorldMax.x; x += 1.6f)
                DeadTree(new Vector2(x + R(-0.3f, 0.3f), L4WorldMin.y - 0.9f + R(-0.2f, 0.2f)), R(0.85f, 1.0f), true, z); // casi fuera de cuadro: no tapan a Nico
            for (float y = L4WorldMin.y + 2f; y < 7f; y += 1.6f)
            {
                if (Mathf.Abs(y - L4RavineY) < 3.4f) continue;
                DeadTree(new Vector2(L4WorldMin.x + 0.8f + R(-0.3f, 0.3f), y + R(-0.3f, 0.3f)), R(1f, 1.2f), true, z);
                DeadTree(new Vector2(L4WorldMax.x - 0.8f + R(-0.3f, 0.3f), y + R(-0.3f, 0.3f)), R(1f, 1.2f), true, z);
            }
            var placed = new List<Vector2>();
            int tries = 0;
            while (placed.Count < 34 && tries++ < 6000)
            {
                Vector2 p = new Vector2(R(L4WorldMin.x + 2.5f, L4WorldMax.x - 2.5f), R(L4WorldMin.y + 2.5f, 6.5f));
                if (L4Reserved(p)) continue;
                bool close = false;
                foreach (var q in placed) if ((p - q).sqrMagnitude < 3.2f * 3.2f) { close = true; break; }
                if (close) continue;
                placed.Add(p);
                if (_rng.NextDouble() < 0.35)
                    Footprint(Prop("Roca grande", "prop_rock_big", p, R(0.9f, 1.15f), _rng.NextDouble() < 0.5, z), 1.5f, 0.55f).GetComponent<SpriteRenderer>().color = L4RockTint;
                else DeadTree(p, R(0.85f, 1.15f), true, z);
            }
            // franja de lianas: unos pocos árboles secos contra la muralla y los pilares
            foreach (float x in new[] { -27f, -23.5f, -9.5f, 9.5f, 23.5f, 27f })
                DeadTree(new Vector2(x + R(-0.4f, 0.4f), 14.4f + R(-0.3f, 0.3f)), R(0.9f, 1.05f), true, z);
        }

        static void BuildL4Decoration(Transform world)
        {
            var z = new GameObject("Decoración").transform; z.SetParent(_objects, false);
            string[] deco = { "prop_grass", "prop_grass", "prop_stone", "prop_rock", "prop_mushroom_blue", "prop_grass" };
            int n = 0, tries = 0;
            while (n < 110 && tries++ < 5000)
            {
                Vector2 p = new Vector2(R(L4WorldMin.x + 1f, L4WorldMax.x - 1f), R(L4WorldMin.y + 1f, L4Floor1Y - 1.4f));
                if (DistToPath(p) < 1.0f) continue;
                if (Mathf.Abs(p.y - L4RavineY) < 3.4f) continue;
                if (Mathf.Abs(p.y - 9f) < 1.2f) continue;
                string s = deco[_rng.Next(deco.Length)];
                var sr = Prop("Decoración", s, p, s == "prop_grass" ? R(0.8f, 1.05f) : R(0.5f, 0.8f), _rng.NextDouble() < 0.5, z);
                sr.color = s == "prop_grass" ? new Color(0.92f, 0.86f, 0.62f) : L4RockTint;
                n++;
            }
            // Huellas de Ssspencer por todo el camino ("aparecen por todo el camino")
            var tracks = new GameObject("Huellas de Ssspencer").transform; tracks.SetParent(world, false);
            foreach (var path in L4Paths)
                for (int i = 0; i < path.Length - 1; i++)
                {
                    Vector2 a = path[i], b = path[i + 1];
                    float len = Vector2.Distance(a, b);
                    Vector2 dir = (b - a).normalized, side = new Vector2(-dir.y, dir.x);
                    float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                    for (float s = 1.2f; s < len - 0.6f; s += 3.1f)
                        Decal(tracks, "Huellas", "fx_snaketrack", a + dir * s + side * R(-0.5f, 0.5f), ang + R(-12f, 12f), R(0.7f, 0.9f), 0.8f);
                }
            for (int i = 0; i < 26; i++)
            {
                Vector2 p = new Vector2(R(-27f, 27f), R(-1.5f, 15f));
                if (Mathf.Abs(p.y - 9f) < 1f) continue;
                Decal(tracks, "Huellas", "fx_snaketrack", p, R(0f, 360f), R(0.7f, 0.95f), 0.7f);
            }
            // Nido de mudas (este): pieles viejas por todos lados
            var nest = new GameObject("Zona: Nido de mudas").transform; nest.SetParent(world, false);
            for (int i = 0; i < 9; i++)
                Decal(nest, "Muda de piel", "fx_shedskin", new Vector2(20f, 5.6f) + new Vector2(R(-3.2f, 3.2f), R(-2.2f, 2.2f)), R(0f, 360f), R(0.55f, 0.85f), 0.8f);
            for (int i = 0; i < 7; i++)
                Decal(nest, "Muda de piel", "fx_shedskin", new Vector2(R(-26f, 26f), R(-22f, 14f)), R(0f, 360f), R(0.5f, 0.75f), 0.7f);
            // Luciérnagas: ya es de noche
            Material add = AssetFactory.GetAdditiveMaterial();
            var flies = new GameObject("Luciérnagas").transform; flies.SetParent(world, false);
            Vector2[] spots =
            {
                new Vector2(-10f, -14f), new Vector2(-20f, -16f), new Vector2(18f, -14f), new Vector2(-24f, 3f), new Vector2(20f, 5.6f),
                new Vector2(0f, 12.8f), new Vector2(-14f, 11.5f), new Vector2(14f, 11.5f), new Vector2(0f, 2f), new Vector2(-8f, -1f),
                new Vector2(8f, -1f), new Vector2(0f, -12f), new Vector2(-26f, 12f), new Vector2(26f, 12f)
            };
            foreach (var s in spots) Firefly(flies, s, add, R(2.4f, 3.2f), 0.45f);
        }

        static void BuildL4Story(Transform world)
        {
            var z = new GameObject("Historia").transform; z.SetParent(world, false);
            Story("Aviso: huellas", new Vector2(0f, -15.4f), new Vector2(6f, 1.6f), z,
                "Nico: Huellas de Ssspencer... por todo el camino.",
                "Nico: Estoy entrando en su territorio. Pero aquí están las manzanas que necesito.");
            Story("Aviso: círculo de piedras", new Vector2(-10f, -9.6f), new Vector2(3f, 1.2f), z,
                "Nico: Una manzana dentro del círculo de piedras. Ese tronco se puede brincar.");
            Story("Aviso: la grieta", new Vector2(0f, -8.4f), new Vector2(5f, 1.2f), z,
                "Nico: Una grieta enorme... Aquí es angosta: con doble brinco tal vez alcance.",
                "Nico: Más allá hay dos puentes de piedra, uno al oeste y otro al este.");
            Story("Aviso: puente oeste", new Vector2(-15f, -9.4f), new Vector2(4f, 1.6f), z,
                "Nico: ¡Ssspencer se enrosca en los puentes y en los pasos! Pero no se queda para siempre...",
                "Observa: Ssspencer recorre siempre los mismos lugares, en el mismo orden. Cruza cuando se vaya.");
            Story("Aviso: puente este", new Vector2(15f, -9.4f), new Vector2(4f, 1.6f), z,
                "Nico: ¡Ssspencer se enrosca en los puentes y en los pasos! Pero no se queda para siempre...",
                "Observa: Ssspencer recorre siempre los mismos lugares, en el mismo orden. Cruza cuando se vaya.");
            Story("Aviso: cueva", L4CaveIn + new Vector2(0f, -2.8f), new Vector2(4f, 1.4f), z,
                "Nico: Una cueva... Tal vez pase por debajo de la grieta. Está muy oscura.",
                "Para entrar, párate en la entrada y presiona E.");
            Story("Aviso: muralla", new Vector2(0f, 6.8f), new Vector2(12f, 1.2f), z,
                "Nico: Una muralla de rocas. Solo hay dos pasos estrechos...",
                "Nico: ...y Ssspencer también los vigila. Primero lo observo, después cruzo.");
            Story("Aviso: nido de mudas", new Vector2(20f, 1.8f), new Vector2(5f, 1.2f), z,
                "Nico: Pieles viejas de Ssspencer... aquí cambia de piel. ¡Puaj! Pero ahí hay una manzana.");
            Story("Aviso: liana oeste", new Vector2(-18f, 12f), new Vector2(4f, 1.6f), z,
                "Nico: Una liana. Allá arriba están las rocas de la guarida de Ssspencer.");
            Story("Aviso: liana este", new Vector2(18f, 12f), new Vector2(4f, 1.6f), z,
                "Nico: Una liana. Allá arriba están las rocas de la guarida de Ssspencer.");
            Story("Aviso: la guarida", new Vector2(18f, 20f), new Vector2(3.2f, 2.4f), z,
                "Nico: La guarida... Ssspencer no sube hasta aquí, pero los huecos son grandes.",
                "Brinca y, en el aire, otra vez Espacio. ¡Doble brinco entre las rocas!");
            Story("Mirador: la cima de la guarida", new Vector2(0f, 39f), new Vector2(4f, 3f), z,
                "Nico: Desde lo alto de la guarida se ve todo el bosque...",
                "Nico: ¡Allá! Un árbol enorme que brilla como el oro... ¡La Gran Manzana!",
                "Nico: Tengo que contárselo a Raranes.");
            var back = Story("Aviso: de regreso", new Vector2(0f, 1.0f), new Vector2(40f, 1.2f), z,
                "Nico: ¡Ya tengo las ocho! De regreso a la madriguera... sin que Ssspencer me vea.");
            back.requireAllApples = true;
            back.once = true;
        }
    }
}
