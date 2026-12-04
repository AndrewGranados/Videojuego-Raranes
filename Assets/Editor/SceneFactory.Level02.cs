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
    /// Nivel 2 — El bosque profundo (Día 2, tarde nublada). Vista superior, tres pisos:
    ///
    ///   RAMAS ALTAS (y &gt; 26.6)   huecos grandes: doble brinco · 🍎 la copa más alta · ❤ escondido
    ///        ║ liana del tronco central
    ///   RAMAS BAJAS (8.6 – 26.6)  ramas y puentes de lianas · 🍎 oeste · 🍎 este
    ///        ║ liana oeste                       ║ liana este
    ///   SUELO                     pasillo de agujeros 🍎 · laberinto de raíces 🍎 · madrigueras de Ssspencer
    ///        ═══ zanja de práctica (doble brinco) ═══
    ///   MADRIGUERA DE NICO (inicio y meta)
    ///
    /// El trazado (posiciones y tamaños) vive en SceneFactory.Level02.Layout.cs, generado y
    /// revisado (distancias de brinco) por layout_level2.py.
    /// </summary>
    public static partial class SceneFactory
    {
        const string Level02Scene = "Level02_ElBosqueProfundo";
        const int L2OrderPit = 300;

        static void BuildLevel02()
        {
            _rng = new System.Random(22);
            _pathPts.Clear();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            AddGameSystems();
            AddMusicCue("Assets/Audio/Music/DeepForestMusic.wav");
            Camera cam = CreateCamera(new Color(0.16f, 0.3f, 0.2f), 6f, new Vector3(0f, L2Spawn.y + 1f, -10f));

            GameObject world = new GameObject("World");
            _objects = new GameObject("Objetos").transform;
            _objects.SetParent(world.transform, false);

            // --- Suelo y fondos de los pisos
            BuildL2Tilemaps(world.transform);

            LevelArea forest = new GameObject("Área: Bosque profundo").AddComponent<LevelArea>();
            forest.transform.SetParent(world.transform, false);
            forest.displayName = "El bosque profundo";
            forest.worldMin = L2WorldMin; forest.worldMax = L2WorldMax;
            forest.music = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Music/DeepForestMusic.wav");

            // --- Caminos
            var paths = new GameObject("Caminos").transform; paths.SetParent(world.transform, false);
            foreach (var p in L2Paths) PathLine(paths, p);

            // --- Suelo: madriguera de Nico, zanja, pasillo de agujeros, laberinto, madrigueras de Ssspencer
            Transform home = BuildL2Home(world.transform, out ShelterZone shelter);
            BuildL2Walls(world.transform);
            BuildL2Pits(world.transform);
            BuildL2Lows();
            SnakeHole[] holes = BuildL2SnakeHoles(world.transform);
            var hides = new GameObject("HideSpots").transform; hides.SetParent(world.transform, false);
            foreach (var h in L2Hides) PlaceHide(h, hides);

            // --- Las ramas: lianas, ramas bajas y ramas altas
            Transform[] lianaPoints = BuildL2Canopy(world.transform);

            BuildL2ForestFill();
            BuildL2Decoration(world.transform);
            BuildL2Story(world.transform);
            BuildBoundsRect(world.transform, L2WorldMin, L2WorldMax);

            // --- Jugador
            GameObject spawn = new GameObject("SpawnPoint");
            spawn.transform.SetParent(world.transform, false);
            spawn.transform.position = L2Spawn;
            GameObject player = InstantiatePrefab("Assets/Prefabs/Characters/Nico.prefab", spawn.transform.position, world.transform);
            player.name = "Nico";
            PlayerController pc = player.GetComponent<PlayerController>();
            pc.spawnPoint = spawn.transform;
            pc.allowDoubleJump = true;

            // --- Ssspencer: más rápido y sale de distintas madrigueras
            GameObject enemy = InstantiatePrefab("Assets/Prefabs/Enemies/Ssspencer.prefab", holes[0].EmergePoint, world.transform);
            enemy.name = "Ssspencer";
            EnemyAI ai = enemy.GetComponent<EnemyAI>();
            ai.player = player.transform;
            ai.holes = holes;
            ai.startHole = 0;
            ai.territoryCenter = holes[0].transform.position;
            ai.leashRange = 7f;
            ai.patrolSpeed = 1.5f;
            ai.chaseSpeed = 3.1f;
            ai.detectionRange = 5.5f;
            ai.burrowEveryMin = 8f; ai.burrowEveryMax = 13f;

            // --- Manzanas
            GameObject applesRoot = new GameObject("Apples");
            applesRoot.transform.SetParent(world.transform, false);
            foreach (var a in L2Apples) CreateApple(applesRoot.transform, a);

            // --- Cámara
            CameraFollow2D follow = cam.gameObject.AddComponent<CameraFollow2D>();
            follow.target = player.transform;
            follow.smoothTime = 0.16f;
            follow.offset = new Vector2(0f, 0.5f);
            follow.lookAhead = 1.4f;
            follow.pixelSnap = false;
            follow.useBounds = true;
            float halfH = 6f, halfW = 6f * 16f / 9f;
            follow.minX = L2WorldMin.x + halfW; follow.maxX = L2WorldMax.x - halfW;
            follow.minY = L2WorldMin.y + halfH; follow.maxY = L2WorldMax.y - halfH;

            // --- HUD
            Canvas canvas = CreateCanvas("LevelCanvas", 10);
            BuildLevelHud(canvas, out UIManager ui, out PauseManager pause);
            pause.gameObject.SetActive(true);
            var tint = canvas.GetComponent<DayTint>();
            if (tint != null)
            {
                tint.morning = new Color(0.62f, 0.76f, 0.92f, 0.12f);    // tarde nublada
                tint.afternoon = new Color(0.46f, 0.36f, 0.66f, 0.24f);  // atardecer violeta
            }
            var hintText = canvas.transform.Find("PauseHint");
            if (hintText != null)
                hintText.GetComponent<Text>().text = "WASD: moverse  ·  Espacio x2: doble brinco  ·  W/S: trepar  ·  Esc: pausa";
            var arrow = canvas.GetComponentInChildren<ObjectiveArrow>(true);
            if (arrow != null)
            {
                arrow.player = player.transform;
                arrow.refuge = home;
                arrow.refugeLabel = "Madriguera";
                arrow.floorSplitsY = new[] { L2Floor1Y, L2Floor2Y };
                arrow.links = lianaPoints;
                arrow.linkFloor = new int[L2Lianas.Length];
                for (int i = 0; i < L2Lianas.Length; i++) arrow.linkFloor[i] = L2Lianas[i].floor;
            }

            var areas = new GameObject("AreaManager").AddComponent<AreaManager>();
            areas.startArea = forest;
            areas.player = pc;
            areas.cameraFollow = follow;
            areas.ui = ui;
            var glow = player.transform.Find("Brillo");
            if (glow != null) areas.playerGlow = glow.gameObject;

            GameObject lmGo = new GameObject("LevelManager");
            LevelManager lm = lmGo.AddComponent<LevelManager>();
            lm.levelNumber = 2;
            lm.levelDisplayName = "El bosque profundo";
            lm.applesRequired = 5;
            lm.killY = -9999f;
            lm.nextLevelScene = "Level03_ElPantano";
            lm.enableDoubleJump = true;
            lm.homeName = "a la madriguera";
            lm.player = pc;
            lm.enemy = ai;
            lm.ui = ui;
            lm.spawnPoint = spawn.transform;
            lm.introLines = new[]
            {
                "Nico: Día 2. Raranes comió, pero sigue débil... Hoy necesito 5 manzanas.",
                "Nico: Las mejores están en el bosque profundo, arriba, en las ramas de los árboles gigantes.",
                "Nico: Primero, esa zanja. Brinco y, en el aire, otra vez Espacio: ¡doble brinco!"
            };
            lm.winMessage = "¡Cinco manzanas! Nico vuelve a la madriguera con Raranes.";
            shelter.level = lm;

            SaveScene(scene, Level02Scene);
        }

        // ================================================================== suelo

        static void BuildL2Tilemaps(Transform world)
        {
            var grid = new GameObject("Grid").AddComponent<Grid>();
            grid.transform.SetParent(world, false);
            Tilemap ground = NewTilemap(grid.transform, "Suelo del bosque profundo", OrderGrass, Color.white);
            Tilemap low = NewTilemap(grid.transform, "Ramas bajas (hojas)", OrderCanopyFloor, Color.white);
            Tilemap high = NewTilemap(grid.transform, "Ramas altas (hojas lejanas)", OrderCanopyFloor, Color.white);

            Tile a = MakeTile("tile_deep_a"), b = MakeTile("tile_deep_b"), c = MakeTile("tile_deep_c");
            Tile leaves = MakeTile("tile_canopy_deep"), far = MakeTile("tile_canopy_far");
            int y1 = Mathf.CeilToInt(L2Floor1Y), y2 = Mathf.CeilToInt(L2Floor2Y);
            for (int x = (int)L2WorldMin.x - 8; x < (int)L2WorldMax.x + 8; x++)
                for (int y = (int)L2WorldMin.y - 8; y < (int)L2WorldMax.y + 8; y++)
                {
                    var cell = new Vector3Int(x, y, 0);
                    if (y >= y2) { high.SetTile(cell, far); continue; }
                    if (y >= y1) { low.SetTile(cell, leaves); continue; }
                    double r = _rng.NextDouble();
                    ground.SetTile(cell, r < 0.7 ? a : (r < 0.88 ? b : c));
                    // Cerca de la madriguera hay más luz; hacia el norte, el bosque se oscurece
                    float k = Mathf.InverseLerp(-16f, 6f, y);
                    ground.SetTileFlags(cell, TileFlags.None);
                    ground.SetColor(cell, Color.Lerp(new Color(1.08f, 1.08f, 1f), new Color(0.8f, 0.86f, 0.84f), k));
                }
        }

        static Transform BuildL2Home(Transform world, out ShelterZone zone)
        {
            GameObject refuge = InstantiatePrefab("Assets/Prefabs/Environment/Refugio.prefab", L2Home, world);
            refuge.name = "Refugio";
            var sr = refuge.GetComponent<SpriteRenderer>();
            if (sr != null) sr.sortingOrder = YSort.OrderFor(L2Home.y);
            zone = refuge.GetComponentInChildren<ShelterZone>();
            var z = new GameObject("Zona: Madriguera de Nico").transform; z.SetParent(_objects, false);
            Prop("Flor", "prop_flower_pink", L2Home + new Vector2(-2.4f, -0.6f), 1f, false, z);
            Prop("Flor", "prop_flower_yellow", L2Home + new Vector2(-2.1f, -1.0f), 1f, false, z);
            Prop("Flor", "prop_flower_blue", L2Home + new Vector2(2.3f, -0.7f), 1f, false, z);
            Prop("Hongos", "prop_mushroom_red", L2Home + new Vector2(2.9f, -0.2f), 1f, false, z);
            Prop("Letrero: bosque profundo", "prop_sign", new Vector2(2.9f, -13.9f), 1f, false, z);
            return zone != null ? zone.transform : refuge.transform;
        }

        static void BuildL2Walls(Transform world)
        {
            var w = new GameObject("Paredes del suelo").transform; w.SetParent(world, false);
            foreach (var r in L2Walls)
            {
                Wall(r.name, r.c, r.size, w);
                Vector2 mn = r.Min, mx = r.Max;
                switch (r.vis)
                {
                    case "root_h":
                    {
                        float len = r.size.x; int n = Mathf.Max(1, Mathf.CeilToInt(len / 4.6f)); float seg = len / n;
                        for (int i = 0; i < n; i++)
                        {
                            float sx = seg / 4.6f;
                            var root = Prop(r.name, "prop_root", new Vector2(mn.x + (i + 0.5f) * seg, r.c.y - 0.66f), 1f, _rng.NextDouble() < 0.5, _objects);
                            root.transform.localScale = new Vector3(sx * 1.08f, 1f, 1f);
                        }
                        break;
                    }
                    case "root_v":
                    {
                        float len = r.size.y; int n = Mathf.Max(1, Mathf.CeilToInt(len / 2.6f)); float seg = len / n;
                        for (int i = 0; i < n; i++)
                        {
                            float sy = seg / 5.2f;
                            var root = Prop(r.name, "prop_root_v", new Vector2(r.c.x - 0.09f, mn.y + i * seg - 0.1f), 1f, false, _objects);
                            root.transform.localScale = new Vector3(1f, sy * 1.1f, 1f);
                        }
                        break;
                    }
                    case "trees":
                    {
                        for (float x = mn.x + 0.8f; x <= mx.x - 0.6f; x += 1.7f)
                        {
                            DeepTree(new Vector2(x + R(-0.25f, 0.25f), r.c.y - 0.3f + R(-0.15f, 0.15f)), R(0.95f, 1.15f), false);
                            if (_rng.NextDouble() < 0.5)
                                Prop("Arbusto", "prop_bush", new Vector2(x + R(0.4f, 1.2f), r.c.y - 0.75f), R(0.8f, 1f), _rng.NextDouble() < 0.5);
                        }
                        break;
                    }
                }
            }
        }

        static void BuildL2Pits(Transform world)
        {
            var z = new GameObject("Agujeros").transform; z.SetParent(world, false);
            foreach (var r in L2Pits)
            {
                var go = new GameObject(r.name);
                go.transform.SetParent(z, false);
                go.transform.position = r.c;
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = TDS("fx_pit");
                sr.sortingLayerName = RaranesBuilder.SortingBackground;
                sr.sortingOrder = L2OrderPit;
                go.transform.localScale = new Vector3(r.size.x / 2.3f, r.size.y / 1.15f, 1f);
                var box = go.AddComponent<BoxCollider2D>();
                box.isTrigger = true;
                box.size = new Vector2(2.3f, 1.15f); // = r.size al aplicar la escala
                var pit = go.AddComponent<PitHole>();
                pit.costsLife = r.flag;
                pit.fallMessage = r.flag ? "¡Nico cayó en un agujero!" : "¡Uy! Casi... Nico salió de la zanja.";
            }
        }

        static void BuildL2Lows()
        {
            var z = new GameObject("Obstáculos para brincar").transform; z.SetParent(_objects, false);
            foreach (var r in L2Lows)
            {
                SpriteRenderer sr;
                if (r.name == "prop_root")
                {
                    // raíz atravesada en un pasillo vertical del laberinto
                    sr = Prop("Raíz atravesada", "prop_root_v", new Vector2(r.c.x - 0.09f, r.Min.y - 0.15f), 1f, false, z);
                    sr.transform.localScale = new Vector3(0.75f, r.size.y / 5.2f * 1.15f, 1f);
                    var box = sr.gameObject.AddComponent<BoxCollider2D>();
                    box.size = new Vector2(r.size.x / 0.75f, r.size.y / sr.transform.localScale.y);
                    box.offset = new Vector2(0.09f / 0.75f, (r.size.y * 0.5f + 0.15f) / sr.transform.localScale.y);
                    Low(box);
                }
                else
                {
                    sr = Prop("Tronco", r.name, r.c - new Vector2(0f, r.size.y * 0.5f), 1f, _rng.NextDouble() < 0.5, z);
                    Low(Footprint(sr, r.size.x, r.size.y));
                }
            }
        }

        static SnakeHole[] BuildL2SnakeHoles(Transform world)
        {
            var z = new GameObject("Madrigueras de Ssspencer").transform; z.SetParent(world, false);
            var list = new List<SnakeHole>();
            for (int i = 0; i < L2SnakeHoles.Length; i++)
            {
                var sr = Prop("Madriguera de Ssspencer " + (i + 1), "prop_snakehole", L2SnakeHoles[i], 1f, i % 2 == 1, z);
                var hole = sr.gameObject.AddComponent<SnakeHole>();
                hole.spriteRenderer = sr;
                hole.dustSprite = TDS("fx_dust");
                hole.emergeOffset = new Vector2(0f, -0.3f);
                list.Add(hole);
            }
            return list.ToArray();
        }

        // ================================================================== ramas

        static Transform[] BuildL2Canopy(Transform world)
        {
            var z = new GameObject("Zona: Ramas de los árboles gigantes").transform; z.SetParent(world, false);
            float F1 = L2Floor1Y, F2 = L2Floor2Y;
            float xMin = L2WorldMin.x, xMax = L2WorldMax.x;

            // Fila de troncos que sostienen las ramas bajas (como el borde de las copas del Nivel 1)
            for (float x = xMin; x <= xMax; x += 1.7f)
            {
                bool nearLiana = false;
                foreach (var l in L2Lianas) if (l.floor == 0 && Mathf.Abs(x - l.c.x) < 1.9f) nearLiana = true;
                if (nearLiana) continue;
                var t = Prop("Tronco gigante", _rng.NextDouble() < 0.5 ? "prop_tree_deep" : "prop_tree_deep_b",
                    new Vector2(x + R(-0.2f, 0.2f), F1 - 0.3f), R(1.0f, 1.15f), _rng.NextDouble() < 0.5, z);
                Footprint(t, 0.7f, 0.45f);
                t.sortingLayerName = RaranesBuilder.SortingMidground;
                t.sortingOrder = 30;
            }

            // Bordes con collider entre pisos: solo se pasa por las lianas
            BandEdge("Borde ramas bajas", F1 + 0.2f, 0, z);
            BandEdge("Borde ramas altas", F2 + 0.15f, 1, z);
            // Copas oscuras debajo de las ramas (profundidad) y niebla en las ramas altas
            for (int i = 0; i < 46; i++)
            {
                Vector2 p = new Vector2(R(xMin + 1f, xMax - 1f), R(F1 + 2f, F2 - 0.8f));
                CanopyCrown(z, p, R(0.8f, 1.4f), new Color(0.6f, 0.7f, 0.62f), OrderCanopyFloor + 1);
            }
            for (int i = 0; i < 40; i++)
            {
                Vector2 p = new Vector2(R(xMin + 1f, xMax - 1f), R(F2 + 1f, L2WorldMax.y - 0.5f));
                CanopyCrown(z, p, R(0.5f, 0.9f), new Color(0.42f, 0.52f, 0.5f), OrderCanopyFloor + 1);
            }
            for (int i = 0; i < 22; i++)
            {
                Vector2 p = new Vector2(R(xMin + 1f, xMax - 1f), R(F2 + 0.5f, L2WorldMax.y - 0.5f));
                var m = Tiled("Niebla", "fx_mist", p, Vector2.one * 4f, RaranesBuilder.SortingMidground, 20, z);
                m.drawMode = SpriteDrawMode.Simple;
                m.transform.localScale = new Vector3(R(1.2f, 2.2f), R(0.8f, 1.3f), 1f);
                m.color = new Color(1f, 1f, 1f, R(0.35f, 0.6f));
            }
            // Bruma en el borde entre pisos: se ve que las ramas altas están más arriba
            for (float x = xMin; x <= xMax; x += 2.6f)
            {
                var m = Tiled("Bruma del borde", "fx_mist", new Vector2(x, F2 + 0.2f), Vector2.one * 4f, RaranesBuilder.SortingMidground, 25, z);
                m.drawMode = SpriteDrawMode.Simple;
                m.transform.localScale = new Vector3(1.6f, 0.6f, 1f);
                m.color = new Color(1f, 1f, 1f, 0.55f);
            }

            // Zona de caída (las ramas bajas y las altas)
            Trigger<CanopyZone>("Zona de caída (ramas)", new Vector2(0f, (F1 + 0.4f + L2WorldMax.y) * 0.5f),
                new Vector2(xMax - xMin, L2WorldMax.y - F1 - 0.4f), z);

            // Ramas y puentes de lianas
            foreach (var d in L2Decks) BarkDeck(d, z);
            foreach (var b in L2Bridges) VineBridge(b, z);

            // Lianas para trepar
            var points = new Transform[L2Lianas.Length];
            for (int i = 0; i < L2Lianas.Length; i++)
            {
                var l = L2Lianas[i];
                Vector2 mn = l.Min, mx = l.Max;
                var vis = Prop(l.name, "prop_liana", new Vector2(l.c.x, mn.y - 0.2f), 1f, i % 2 == 1, z);
                float hgt = mx.y - mn.y + 0.2f;
                vis.transform.localScale = new Vector3(1.3f, hgt / 3.45f, 1f);
                vis.sortingLayerName = RaranesBuilder.SortingMidground;
                vis.sortingOrder = OrderDeck - 2;
                var climb = Trigger<ClimbZone>(l.name + " (trepar)", l.c, new Vector2(1.3f, l.size.y), z);
                // la parte alta de la liana es segura (no se cae de las ramas mientras trepa)
                float top0 = l.floor == 0 ? F1 - 0.1f : mn.y;
                var deck = Trigger<CanopyDeck>(l.name + " (seguro)", new Vector2(l.c.x, (top0 + mx.y + 0.3f) * 0.5f), new Vector2(1.6f, mx.y + 0.3f - top0), z);
                deck.safePoint = Point(l.name + " (punto seguro)", new Vector2(l.c.x, mx.y + 0.6f), z);
                points[i] = climb.transform;
            }

            // Corazón escondido en las ramas altas
            Material add = AssetFactory.GetAdditiveMaterial();
            GameObject heart = new GameObject("Corazón extra");
            heart.transform.SetParent(z, false);
            heart.transform.position = L2Heart;
            var hs = heart.AddComponent<SpriteRenderer>();
            hs.sprite = TDS("item_heart");
            hs.sortingLayerName = RaranesBuilder.SortingProps;
            hs.sortingOrder = 10;
            var hc = heart.AddComponent<CircleCollider2D>();
            hc.isTrigger = true; hc.radius = 0.5f;
            var hp = heart.AddComponent<HeartPickup>();
            hp.spriteRenderer = hs;
            hp.message = "¡Un corazón escondido entre las hojas! Nico tiene una vida extra.";
            Firefly(z, L2Heart + new Vector2(0f, 0.2f), add, 3.5f, 0.6f, 0.1f).color = new Color(1f, 0.55f, 0.6f, 0.5f);
            return points;
        }

        static void BandEdge(string name, float y, int lowerFloor, Transform parent)
        {
            var gaps = new List<float>();
            foreach (var l in L2Lianas) if (l.floor == lowerFloor) gaps.Add(l.c.x);
            gaps.Sort();
            float x = L2WorldMin.x, g = 1.0f;
            int k = 0;
            foreach (float gx in gaps)
            {
                float x1 = gx - g;
                if (x1 > x) Wall($"{name} ({k++})", new Vector2((x + x1) * 0.5f, y), new Vector2(x1 - x, 0.6f), parent);
                x = gx + g;
            }
            if (L2WorldMax.x > x) Wall($"{name} ({k})", new Vector2((x + L2WorldMax.x) * 0.5f, y), new Vector2(L2WorldMax.x - x, 0.6f), parent);
        }

        static void CanopyCrown(Transform parent, Vector2 p, float scale, Color tint, int order)
        {
            var crown = new GameObject("Copa (fondo)");
            crown.transform.SetParent(parent, false);
            crown.transform.position = p;
            crown.transform.localScale = new Vector3(scale, scale, 1f);
            crown.transform.rotation = Quaternion.Euler(0f, 0f, R(0f, 360f));
            var csr = crown.AddComponent<SpriteRenderer>();
            csr.sprite = TDS(_rng.NextDouble() < 0.5 ? "fx_crown_a" : "fx_crown_b");
            csr.color = tint;
            csr.sortingLayerName = RaranesBuilder.SortingBackground;
            csr.sortingOrder = order + (int)(scale * 10f);
        }

        static void BarkDeck(L2Rect d, Transform parent)
        {
            bool high = d.floor >= 2;
            Vector2 shadowOff = high ? new Vector2(0.45f, -0.75f) : new Vector2(0.25f, -0.4f);
            var shadow = Tiled(d.name + " (sombra)", "tile_bark", d.c + shadowOff, d.size, RaranesBuilder.SortingMidground, OrderDeckShadow, parent);
            shadow.color = new Color(0f, 0f, 0f, high ? 0.45f : 0.38f);
            Tiled(d.name, "tile_bark", d.c, d.size, RaranesBuilder.SortingMidground, OrderDeck, parent);
            // hojas alrededor de la rama (debajo), para que parezca parte de un árbol
            int n = Mathf.CeilToInt((d.size.x + d.size.y) * 0.8f);
            for (int i = 0; i < n; i++)
            {
                Vector2 p = d.c + new Vector2(R(-0.5f, 0.5f) * (d.size.x + 0.6f), R(-0.5f, 0.5f) * (d.size.y + 0.6f));
                var leaf = new GameObject("Hojas");
                leaf.transform.SetParent(parent, false);
                leaf.transform.position = p;
                float s = R(0.32f, 0.5f);
                leaf.transform.localScale = new Vector3(s, s, 1f);
                leaf.transform.rotation = Quaternion.Euler(0f, 0f, R(0f, 360f));
                var lsr = leaf.AddComponent<SpriteRenderer>();
                lsr.sprite = TDS(_rng.NextDouble() < 0.5 ? "fx_crown_a" : "fx_crown_b");
                lsr.color = high ? new Color(0.75f, 0.85f, 0.78f) : Color.white;
                lsr.sortingLayerName = RaranesBuilder.SortingMidground;
                lsr.sortingOrder = OrderDeckShadow - 1;
            }
            var deck = Trigger<CanopyDeck>(d.name + " (seguro)", d.c, d.size, parent);
            deck.safePoint = deck.transform;
        }

        static void VineBridge(L2Rect b, Transform parent)
        {
            bool horizontal = b.flag;
            string sprite = horizontal ? "tile_bridge_h" : "tile_bridge_v";
            var shadow = Tiled(b.name + " (sombra)", sprite, b.c + new Vector2(0.2f, -0.35f), b.size, RaranesBuilder.SortingMidground, OrderDeckShadow, parent);
            shadow.color = new Color(0f, 0f, 0f, 0.32f);
            var br = Tiled(b.name, sprite, b.c, b.size, RaranesBuilder.SortingMidground, OrderBridge, parent);
            br.color = new Color(0.82f, 0.88f, 0.7f); // tablas atadas con lianas
            var deck = Trigger<CanopyDeck>(b.name + " (seguro)", b.c, b.size * 0.9f, parent);
            deck.safePoint = deck.transform;
        }

        // ================================================================== relleno y decoración

        static void DeepTree(Vector2 pos, float scale, bool collider = true)
        {
            var sr = Prop("Árbol del bosque profundo", _rng.NextDouble() < 0.5 ? "prop_tree_deep" : "prop_tree_deep_b", pos, scale, _rng.NextDouble() < 0.5);
            if (collider) Footprint(sr, 0.7f * scale, 0.45f * scale);
        }

        static bool L2Reserved(Vector2 p, float margin = 0f)
        {
            if (p.y > L2Floor1Y - 5.2f) return true;                                   // borde de las ramas
            if (Mathf.Abs(p.y + 12.2f) < 1.6f) return true;                            // fila de la zanja
            if ((p - L2Home).magnitude < 6.5f) return true;
            if (DistToPath(p) < 1.8f + margin) return true;
            if (p.x > -23f && p.x < -15f && p.y > -10.8f && p.y < 7.8f) return true;   // pasillo de agujeros
            if (p.x > 11.2f && p.x < 28.2f && p.y > -9.4f && p.y < 5.8f) return true;  // laberinto
            if ((p - new Vector2(0f, -4.5f)).magnitude < 5.5f) return true;            // claro central
            foreach (var h in L2SnakeHoles) if ((p - h).magnitude < 3.2f) return true;
            foreach (var h in L2Hides) if ((p - h).magnitude < 1.6f) return true;
            foreach (var r in L2Pits) if (Mathf.Abs(p.x - r.c.x) < r.size.x * 0.5f + 1.5f && Mathf.Abs(p.y - r.c.y) < r.size.y * 0.5f + 1.5f) return true;
            return false;
        }

        static void BuildL2ForestFill()
        {
            var z = new GameObject("Bosque profundo").transform; z.SetParent(_objects, false);
            float yTop = L2Floor1Y - 1.2f;
            for (float x = L2WorldMin.x; x <= L2WorldMax.x; x += 1.7f)
                DeepTree(new Vector2(x + R(-0.3f, 0.3f), L2WorldMin.y + 0.5f + R(-0.3f, 0.3f)), R(1f, 1.2f));
            for (float y = L2WorldMin.y + 2f; y < yTop - 4f; y += 1.7f)
            {
                DeepTree(new Vector2(L2WorldMin.x + 0.8f + R(-0.3f, 0.3f), y + R(-0.3f, 0.3f)), R(1f, 1.2f));
                DeepTree(new Vector2(L2WorldMax.x - 0.8f + R(-0.3f, 0.3f), y + R(-0.3f, 0.3f)), R(1f, 1.2f));
            }
            var placed = new List<Vector2>();
            int tries = 0;
            while (placed.Count < 55 && tries++ < 6000)
            {
                Vector2 p = new Vector2(R(L2WorldMin.x + 2.5f, L2WorldMax.x - 2.5f), R(L2WorldMin.y + 2.5f, yTop));
                if (L2Reserved(p)) continue;
                bool close = false;
                foreach (var q in placed) if ((p - q).sqrMagnitude < 2.4f * 2.4f) { close = true; break; }
                if (close) continue;
                placed.Add(p);
                DeepTree(p, R(0.85f, 1.2f));
            }
        }

        static void BuildL2Decoration(Transform world)
        {
            var z = new GameObject("Decoración").transform; z.SetParent(_objects, false);
            string[] deco = { "prop_fern", "prop_fern", "prop_grass", "prop_mushroom_red", "prop_mushroom_blue", "prop_fern", "prop_grass" };
            int n = 0, tries = 0;
            while (n < 130 && tries++ < 5000)
            {
                Vector2 p = new Vector2(R(L2WorldMin.x + 1f, L2WorldMax.x - 1f), R(L2WorldMin.y + 1f, L2Floor1Y - 1.2f));
                if (DistToPath(p) < 1.0f) continue;
                bool inPit = false;
                foreach (var r in L2Pits) if (Mathf.Abs(p.x - r.c.x) < r.size.x * 0.5f + 0.8f && Mathf.Abs(p.y - r.c.y) < r.size.y * 0.5f + 0.8f) inPit = true;
                if (inPit) continue;
                Prop("Decoración", deco[_rng.Next(deco.Length)], p, R(0.8f, 1.1f), _rng.NextDouble() < 0.5, z);
                n++;
            }
            // Piedras con musgo (obstáculo bajo)
            for (int i = 0; i < 10; i++)
            {
                Vector2 p = new Vector2(R(-27f, 27f), R(-20f, 2f));
                if (L2Reserved(p, 0.5f)) continue;
                Low(Footprint(Prop("Piedra con musgo", "prop_mossrock", p, R(0.85f, 1f), _rng.NextDouble() < 0.5, z), 1.2f, 0.5f));
            }
            // Luciérnagas en los rincones oscuros
            Material add = AssetFactory.GetAdditiveMaterial();
            var flies = new GameObject("Luciérnagas").transform; flies.SetParent(world, false);
            Vector2[] spots =
            {
                new Vector2(-19f, 0.4f), new Vector2(-24f, -2f), new Vector2(21f, -0.3f), new Vector2(16f, -6.3f), new Vector2(24f, 2.7f),
                new Vector2(-8f, 4f), new Vector2(8f, 4f), new Vector2(-26f, -12f), new Vector2(26f, -15f), new Vector2(0f, -7.5f)
            };
            foreach (var s in spots) Firefly(flies, s, add, R(2.4f, 3.2f), 0.4f);
        }

        static void BuildL2Story(Transform world)
        {
            var z = new GameObject("Historia").transform; z.SetParent(world, false);
            Story("Aviso: zanja", new Vector2(0f, -13.6f), new Vector2(6f, 1.4f), z,
                "Nico: Una zanja enorme... Con un brinco no alcanzo.",
                "Brinca y, en lo más alto, presiona Espacio otra vez: ¡doble brinco! (Esta zanja no quita vidas.)");
            Story("Aviso: bosque profundo", new Vector2(0f, -8.2f), new Vector2(6f, 1.6f), z,
                "Nico: El bosque profundo... los árboles aquí son gigantes. Las manzanas están en sus ramas.");
            Story("Aviso: madrigueras", new Vector2(0f, -3.8f), new Vector2(8f, 2.5f), z,
                "Nico: Esos agujeros huelen a víbora... ¡Ssspencer puede salir de cualquiera!",
                "Nico: Si la tierra tiembla y sale polvo, va a salir. Mejor me alejo... o me escondo en un arbusto.");
            Story("Aviso: pasillo de agujeros", new Vector2(-19f, -9.6f), new Vector2(3.4f, 1.4f), z,
                "Nico: Agujeros en el camino... si caigo, pierdo una vida. ¡A brincar!");
            Story("Aviso: laberinto", new Vector2(12.2f, -6.3f), new Vector2(1.6f, 2.4f), z,
                "Nico: Raíces gigantes... estos pasillos son muy estrechos.");
            Story("Aviso: lianas", new Vector2(-12f, 4.2f), new Vector2(4f, 1.6f), z,
                "Nico: ¡Una liana! Por aquí se trepa a las ramas.");
            Story("Aviso: lianas (este)", new Vector2(12f, 4.2f), new Vector2(4f, 1.6f), z,
                "Nico: ¡Una liana! Por aquí se trepa a las ramas.");
            Story("Aviso: ramas bajas", new Vector2(-12f, 12f), new Vector2(3.6f, 2.8f), z,
                "Nico: Las ramas bajas. Ssspencer no sube hasta aquí... pero una caída cuesta una vida.");
            Story("Aviso: ramas bajas (este)", new Vector2(12f, 12f), new Vector2(3.6f, 2.8f), z,
                "Nico: Las ramas bajas. Ssspencer no sube hasta aquí... pero una caída cuesta una vida.");
            Story("Aviso: ramas altas", new Vector2(0f, 28.4f), new Vector2(4f, 3f), z,
                "Nico: ¡Qué alto! Estos huecos son más grandes...",
                "Brinca y, en el aire, otra vez Espacio. ¡Doble brinco entre las ramas altas!");
            Story("Mirador: la copa más alta", new Vector2(0f, 42.4f), new Vector2(4f, 3f), z,
                "Nico: Desde aquí se ve todo el bosque... A lo lejos, entre la niebla, brilla un pantano.",
                "Nico: En la orilla hay manzanos. Se lo contaré a Raranes.");
            var back = Story("Aviso: de regreso", new Vector2(0f, -8.2f), new Vector2(6f, 1.6f), z,
                "Nico: ¡Ya tengo las cinco! A la madriguera... otro doble brinco sobre la zanja.");
            back.requireAllApples = true;
            back.once = true;
        }

        static void BuildBoundsRect(Transform world, Vector2 min, Vector2 max)
        {
            var w = new GameObject("Límites").transform; w.SetParent(world, false);
            float W = max.x - min.x, H = max.y - min.y;
            Vector2 mid = (min + max) * 0.5f;
            Wall("Norte", new Vector2(mid.x, max.y + 0.5f), new Vector2(W + 2f, 1f), w);
            Wall("Sur", new Vector2(mid.x, min.y + 0.5f), new Vector2(W + 2f, 1f), w);
            Wall("Oeste", new Vector2(min.x + 0.5f, mid.y), new Vector2(1f, H + 2f), w);
            Wall("Este", new Vector2(max.x - 0.5f, mid.y), new Vector2(1f, H + 2f), w);
        }
    }
}
