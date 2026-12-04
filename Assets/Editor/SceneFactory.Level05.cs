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
    /// Nivel 5 — La gran manzana (Día 5, del atardecer a la noche). Vista superior, 1 manzana: la Gran Manzana.
    ///
    ///   COPAS DORADAS (y &gt; 32.6)       🍏 la rama de la Gran Manzana (arriba de todo)
    ///        ║ liana del tronco dorado
    ///   RAMAS DEL ÁRBOL DORADO (y &gt; 12.6)  tronco dorado · ❤ rama del corazón · puentes dorados
    ///        ║ liana oeste        ║ liana central
    ///   suelo: madrigueras de Ssspencer · troncos y piedras para brincar        │ ZARZAL │
    ///   ··· dos filas de agujeros (con pasos angostos) ···                      │ camino │ ← fase 2: la huida
    ///   MADRIGUERA DE NICO (inicio y meta)  ◄──── zarza que se abre ─────────────┘
    ///
    /// Fase 1: subir combinando todo lo aprendido (agujeros, brincos, lianas, doble brinco, esconderse).
    /// Fase 2 (GreatAppleEscape): al tomar la Gran Manzana la rama se rompe; Nico cae al camino de las
    /// zarzas y Ssspencer, en frenesí, lo persigue hasta la madriguera. Casi no hay espacio para escapar.
    /// El trazado vive en SceneFactory.Level05.Layout.cs, generado por tools/layout_level5.py.
    /// </summary>
    public static partial class SceneFactory
    {
        const string Level05Scene = "Level05_LaGranManzana";

        // Paleta: atardecer rojo y oro
        static readonly Color L5Sunset = new Color(1f, 0.9f, 0.84f);
        static readonly Color L5GoldLeaf = new Color(1f, 0.86f, 0.5f);
        static readonly Color L5GoldBark = new Color(1f, 0.88f, 0.66f);

        static void BuildLevel05()
        {
            TerritoryArt.GenerateFinal();
            _rng = new System.Random(55);
            _pathPts.Clear();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            AddGameSystems();
            AddMusicCue("Assets/Audio/Music/FinalMusic.wav");
            Camera cam = CreateCamera(new Color(0.24f, 0.16f, 0.18f), 6f, new Vector3(0f, L5Spawn.y + 1f, -10f));

            GameObject world = new GameObject("World");
            _objects = new GameObject("Objetos").transform;
            _objects.SetParent(world.transform, false);

            BuildL5Tilemaps(world.transform);

            LevelArea forest = new GameObject("Área: La gran manzana").AddComponent<LevelArea>();
            forest.transform.SetParent(world.transform, false);
            forest.displayName = "La gran manzana";
            forest.worldMin = L5WorldMin; forest.worldMax = L5WorldMax;
            forest.music = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Music/FinalMusic.wav");

            // --- Caminos (el de la huida también: guía a la madriguera)
            var paths = new GameObject("Caminos").transform; paths.SetParent(world.transform, false);
            foreach (var p in L5Paths) PathLine(paths, p);
            PathLine(paths, L5FrenzyPath);

            Transform home = BuildL5Home(world.transform, out ShelterZone shelter);
            BuildL5Pits(world.transform);
            BuildL5Lows();
            SnakeHole[] holes = BuildL5SnakeHoles(world.transform);
            var hides = new GameObject("HideSpots").transform; hides.SetParent(world.transform, false);
            foreach (var h in L5Hides)
            {
                PlaceHide(h, hides);
                var hs = hides.GetChild(hides.childCount - 1).GetComponent<SpriteRenderer>();
                if (hs != null) hs.color = L5Sunset;
            }

            Transform[] lianaPoints = BuildL5Canopy(world.transform);
            GameObject gate = BuildL5Escape(world.transform, out Transform escapeStart, out SnakeHole frenzyHole);

            BuildL5Fill();
            BuildL5Decoration(world.transform);
            BuildL5Story(world.transform);
            BuildBoundsRect(world.transform, L5WorldMin, L5WorldMax);

            // --- Jugador
            GameObject spawn = new GameObject("SpawnPoint");
            spawn.transform.SetParent(world.transform, false);
            spawn.transform.position = L5Spawn;
            GameObject player = InstantiatePrefab("Assets/Prefabs/Characters/Nico.prefab", spawn.transform.position, world.transform);
            player.name = "Nico";
            PlayerController pc = player.GetComponent<PlayerController>();
            pc.spawnPoint = spawn.transform;
            pc.allowDoubleJump = true;

            // --- Ssspencer (fase 1: sale de distintas madrigueras, como en el Nivel 2, pero más atento)
            GameObject enemy = InstantiatePrefab("Assets/Prefabs/Enemies/Ssspencer.prefab", holes[0].EmergePoint, world.transform);
            enemy.name = "Ssspencer";
            EnemyAI ai = enemy.GetComponent<EnemyAI>();
            ai.player = player.transform;
            ai.holes = holes;
            ai.startHole = 0;
            ai.territoryCenter = holes[0].transform.position;
            ai.leashRange = 7f;
            ai.patrolSpeed = 1.7f;
            ai.chaseSpeed = 3.6f;
            ai.detectionRange = 5.5f;
            ai.burrowEveryMin = 6f; ai.burrowEveryMax = 10f;
            // fase 2: frenesí por el camino de las zarzas
            ai.frenzyPath = (Vector2[])L5FrenzyPath.Clone();
            ai.frenzySpeed = 4.6f;
            ai.frenzyDelay = 1.2f;

            // --- La Gran Manzana
            GameObject applesRoot = new GameObject("Apples");
            applesRoot.transform.SetParent(world.transform, false);
            AppleCollectible great = CreateApple(applesRoot.transform, L5GreatApple);
            great.name = "La Gran Manzana";
            MakeGreatApple(great);

            // --- Cámara
            CameraFollow2D follow = cam.gameObject.AddComponent<CameraFollow2D>();
            follow.target = player.transform;
            follow.smoothTime = 0.16f;
            follow.offset = new Vector2(0f, 0.5f);
            follow.lookAhead = 1.4f;
            follow.pixelSnap = false;
            follow.useBounds = true;
            float halfH = 6f, halfW = 6f * 16f / 9f;
            follow.minX = L5WorldMin.x + halfW; follow.maxX = L5WorldMax.x - halfW;
            follow.minY = L5WorldMin.y + halfH; follow.maxY = L5WorldMax.y - halfH;

            // --- HUD
            Canvas canvas = CreateCanvas("LevelCanvas", 10);
            BuildLevelHud(canvas, out UIManager ui, out PauseManager pause);
            pause.gameObject.SetActive(true);
            ui.singleAppleName = "la Gran Manzana";
            var tint = canvas.GetComponent<DayTint>();
            if (tint != null)
            {
                tint.morning = new Color(0.95f, 0.36f, 0.24f, 0.18f);    // atardecer rojo
                tint.afternoon = new Color(0.12f, 0.14f, 0.4f, 0.36f);   // noche: con la Gran Manzana ya oscureció
            }
            var hintText = canvas.transform.Find("PauseHint");
            if (hintText != null)
                hintText.GetComponent<Text>().text = "WASD: moverse  ·  Espacio x2: doble brinco  ·  W/S: trepar  ·  E: esconderse  ·  Esc: pausa";
            var arrow = canvas.GetComponentInChildren<ObjectiveArrow>(true);
            if (arrow != null)
            {
                arrow.player = player.transform;
                arrow.refuge = home;
                arrow.refugeLabel = "Madriguera";
                arrow.floorSplitsY = new[] { L5Floor1Y, L5Floor2Y };
                arrow.links = lianaPoints;
                arrow.linkFloor = new int[L5Lianas.Length];
                for (int i = 0; i < L5Lianas.Length; i++) arrow.linkFloor[i] = L5Lianas[i].floor;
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
            lm.levelNumber = 5;
            lm.levelDisplayName = "La gran manzana";
            lm.applesRequired = 1;
            lm.killY = -9999f;
            lm.nextLevelScene = "";   // último nivel: después del final se vuelve al menú
            lm.enableDoubleJump = true;
            lm.homeName = "a la madriguera";
            lm.player = pc;
            lm.enemy = ai;
            lm.ui = ui;
            lm.spawnPoint = spawn.transform;
            lm.introLines = new[]
            {
                "Nico: Día 5. Raranes ya camina, pero sus fuerzas no vuelven del todo...",
                "Nico: Solo la Gran Manzana puede curarla. Está en lo más alto del árbol dorado.",
                "Nico: Tendré que usar todo lo que aprendí: brincar, trepar, esconderme... y no dejar que Ssspencer me vea."
            };
            lm.winMessage = "¡Lo logró! Nico llega a la madriguera con la Gran Manzana.";
            shelter.level = lm;

            // --- Fase 2: la huida
            var escape = new GameObject("La huida (fase 2)").AddComponent<GreatAppleEscape>();
            escape.player = pc;
            escape.enemy = ai;
            escape.level = lm;
            escape.ui = ui;
            escape.escapeStart = escapeStart;
            escape.frenzyHole = frenzyHole;
            escape.gate = gate;

            SaveScene(scene, Level05Scene);
        }

        // ================================================================== suelo

        static void BuildL5Tilemaps(Transform world)
        {
            var grid = new GameObject("Grid").AddComponent<Grid>();
            grid.transform.SetParent(world, false);
            Tilemap ground = NewTilemap(grid.transform, "Suelo del bosque", OrderGrass, Color.white);
            Tilemap low = NewTilemap(grid.transform, "Ramas del árbol dorado (hojas)", OrderCanopyFloor, L5GoldLeaf);
            Tilemap high = NewTilemap(grid.transform, "Copas doradas (hojas lejanas)", OrderCanopyFloor, new Color(0.95f, 0.8f, 0.55f));
            Tilemap hedge = NewTilemap(grid.transform, "Zarzal", OrderGrass + 1, Color.white);
            hedge.gameObject.AddComponent<TilemapCollider2D>();

            Tile a = MakeTile("tile_deep_a"), b = MakeTile("tile_deep_b"), c = MakeTile("tile_deep_c");
            Tile leaves = MakeTile("tile_canopy_deep"), far = MakeTile("tile_canopy_far");
            Tile thorns = MakeTile("tile_thorns", true);
            int y1 = Mathf.CeilToInt(L5Floor1Y), y2 = Mathf.CeilToInt(L5Floor2Y);
            for (int x = (int)L5WorldMin.x - 8; x < (int)L5WorldMax.x + 8; x++)
                for (int y = (int)L5WorldMin.y - 8; y < (int)L5WorldMax.y + 8; y++)
                {
                    var cell = new Vector3Int(x, y, 0);
                    if (y >= y2) { high.SetTile(cell, far); continue; }
                    if (y >= y1) { low.SetTile(cell, leaves); continue; }
                    double r = _rng.NextDouble();
                    ground.SetTile(cell, r < 0.68 ? a : (r < 0.86 ? b : c));
                    // atardecer: cálido cerca de la madriguera, más rojo y oscuro hacia el árbol dorado
                    float k = Mathf.InverseLerp(-20f, 12f, y);
                    ground.SetTileFlags(cell, TileFlags.None);
                    ground.SetColor(cell, Color.Lerp(new Color(1.08f, 0.98f, 0.9f), new Color(0.92f, 0.74f, 0.7f), k));
                }

            // Zarzal: toda la región este salvo el camino de la huida (llega hasta el borde de las ramas:
            // no queda ninguna franja para rodear la zarza que cierra el camino)
            for (int x = L5HedgeRegion.xMin; x < L5HedgeRegion.xMax + 8; x++)
                for (int y = L5HedgeRegion.yMin - 8; y < y1; y++)
                {
                    if (InL5Corridor(new Vector2(x + 0.5f, y + 0.5f))) continue;
                    hedge.SetTile(new Vector3Int(x, y, 0), thorns);
                }
        }

        static bool InL5Corridor(Vector2 p)
        {
            foreach (var r in L5Corridor)
                if (p.x >= r.xMin && p.x < r.xMax && p.y >= r.yMin && p.y < r.yMax) return true;
            return false;
        }

        static Transform BuildL5Home(Transform world, out ShelterZone zone)
        {
            GameObject refuge = InstantiatePrefab("Assets/Prefabs/Environment/Refugio.prefab", L5Home, world);
            refuge.name = "Refugio";
            var sr = refuge.GetComponent<SpriteRenderer>();
            if (sr != null) sr.sortingOrder = YSort.OrderFor(L5Home.y);
            zone = refuge.GetComponentInChildren<ShelterZone>();
            var z = new GameObject("Zona: Madriguera de Nico").transform; z.SetParent(_objects, false);
            Prop("Flor", "prop_flower_pink", L5Home + new Vector2(-2.4f, -0.6f), 1f, false, z).color = L5Sunset;
            Prop("Flor", "prop_flower_yellow", L5Home + new Vector2(-2.1f, -1.0f), 1f, false, z).color = L5Sunset;
            Prop("Hongos", "prop_mushroom_red", L5Home + new Vector2(-3.0f, -0.2f), 1f, false, z).color = L5Sunset;
            Prop("Letrero: el árbol dorado", "prop_sign", new Vector2(-2.8f, -14.6f), 1f, false, z).color = L5Sunset;
            return zone != null ? zone.transform : refuge.transform;
        }

        static void L5Pit(L2Rect r, Transform parent, string message)
        {
            var go = new GameObject(r.name);
            go.transform.SetParent(parent, false);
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
            pit.fallMessage = message;
        }

        static void BuildL5Pits(Transform world)
        {
            var z = new GameObject("Agujeros").transform; z.SetParent(world, false);
            foreach (var r in L5Pits) L5Pit(r, z, "¡Nico cayó en un agujero!");
        }

        static void BuildL5Lows()
        {
            var z = new GameObject("Obstáculos para brincar").transform; z.SetParent(_objects, false);
            foreach (var r in L5Lows)
            {
                bool rock = r.name == "prop_rock";
                var sr = Prop(rock ? "Piedra (brincar)" : "Tronco (brincar)", r.name, r.c - new Vector2(0f, r.size.y * 0.5f),
                    rock ? 0.9f : 1f, _rng.NextDouble() < 0.5, z);
                sr.color = L5Sunset;
                Low(Footprint(sr, r.size.x, r.size.y));
            }
        }

        static SnakeHole[] BuildL5SnakeHoles(Transform world)
        {
            var z = new GameObject("Madrigueras de Ssspencer").transform; z.SetParent(world, false);
            var list = new List<SnakeHole>();
            for (int i = 0; i < L5SnakeHoles.Length; i++)
            {
                var sr = Prop("Madriguera de Ssspencer " + (i + 1), "prop_snakehole", L5SnakeHoles[i], 1f, i % 2 == 1, z);
                sr.color = L5Sunset;
                var hole = sr.gameObject.AddComponent<SnakeHole>();
                hole.spriteRenderer = sr;
                hole.dustSprite = TDS("fx_dust");
                hole.emergeOffset = new Vector2(0f, -0.3f);
                list.Add(hole);
            }
            return list.ToArray();
        }

        // ================================================================== el árbol dorado (pisos 1 y 2)

        static Transform[] BuildL5Canopy(Transform world)
        {
            var z = new GameObject("Zona: El árbol dorado").transform; z.SetParent(world, false);
            float F1 = L5Floor1Y, F2 = L5Floor2Y, xMin = L5WorldMin.x, xMax = L5WorldMax.x;

            // Fila de troncos que sostienen las ramas (solo se sube por las lianas)
            for (float x = xMin; x <= xMax; x += 1.7f)
            {
                bool nearLiana = false;
                foreach (var l in L5Lianas) if (l.floor == 0 && Mathf.Abs(x - l.c.x) < 1.9f) nearLiana = true;
                if (nearLiana) continue;
                var t = Prop("Tronco del bosque", _rng.NextDouble() < 0.5 ? "prop_tree_deep" : "prop_tree_deep_b",
                    new Vector2(x + R(-0.2f, 0.2f), F1 - 0.3f), R(1.0f, 1.15f), _rng.NextDouble() < 0.5, z);
                Footprint(t, 0.7f, 0.45f);
                t.color = new Color(0.95f, 0.82f, 0.74f);
                t.sortingLayerName = RaranesBuilder.SortingMidground;
                t.sortingOrder = 30;
            }
            L5BandEdge("Borde de las ramas", F1 + 0.2f, 0, z);
            L5BandEdge("Borde de las copas doradas", F2 + 0.15f, 1, z);

            // Profundidad: copas doradas debajo de las ramas y brillo en lo alto
            for (int i = 0; i < 46; i++)
                CanopyCrown(z, new Vector2(R(xMin + 1f, xMax - 1f), R(F1 + 2f, F2 - 0.8f)), R(0.8f, 1.4f), new Color(0.85f, 0.66f, 0.42f), OrderCanopyFloor + 1);
            for (int i = 0; i < 40; i++)
                CanopyCrown(z, new Vector2(R(xMin + 1f, xMax - 1f), R(F2 + 1f, L5WorldMax.y - 0.5f)), R(0.5f, 0.9f), new Color(0.78f, 0.6f, 0.34f), OrderCanopyFloor + 1);
            for (float x = xMin; x <= xMax; x += 2.6f)
            {
                var m = Tiled("Bruma del borde", "fx_mist", new Vector2(x, F2 + 0.2f), Vector2.one * 4f, RaranesBuilder.SortingMidground, 25, z);
                m.drawMode = SpriteDrawMode.Simple;
                m.transform.localScale = new Vector3(1.6f, 0.6f, 1f);
                m.color = new Color(1f, 0.85f, 0.7f, 0.5f);
            }

            // El árbol dorado brilla: reflejos dorados sobre las copas (más fuertes cerca de la Gran Manzana)
            Material gold = AssetFactory.GetAdditiveMaterial();
            for (int i = 0; i < 34; i++)
            {
                Vector2 p = new Vector2(R(xMin + 2f, xMax - 2f), R(F1 + 1.5f, L5WorldMax.y - 1f));
                float near = Mathf.InverseLerp(30f, 4f, Vector2.Distance(p, L5GreatApple));
                var g = new GameObject("Reflejo dorado");
                g.transform.SetParent(z, false);
                g.transform.position = p;
                float sc = R(3.5f, 6f);
                g.transform.localScale = new Vector3(sc, sc, 1f);
                var gsr = g.AddComponent<SpriteRenderer>();
                gsr.sprite = TDS("fx_glow");
                gsr.sharedMaterial = gold;
                gsr.color = new Color(1f, 0.72f, 0.25f, Mathf.Lerp(0.16f, 0.32f, near));
                gsr.sortingLayerName = RaranesBuilder.SortingBackground;
                gsr.sortingOrder = OrderCanopyFloor + 30;
            }

            Trigger<CanopyZone>("Zona de caída (árbol dorado)", new Vector2(0f, (F1 + 0.4f + L5WorldMax.y) * 0.5f),
                new Vector2(xMax - xMin, L5WorldMax.y - F1 - 0.4f), z).fallMessages = new[]
            {
                "¡Uy! Nico cayó del árbol dorado. Usa el doble brinco en los huecos grandes.",
                "Las ramas del árbol dorado son altas... ¡con cuidado!",
                "Brinca y, en el aire, otra vez Espacio. ¡Tú puedes, Nico!"
            };

            foreach (var d in L5Decks) L5Deck(d, z);
            foreach (var b in L5Bridges)
            {
                VineBridge(b, z);
                var br = z.Find(b.name);
                if (br != null) br.GetComponent<SpriteRenderer>().color = new Color(1f, 0.86f, 0.55f);
            }

            var points = new Transform[L5Lianas.Length];
            for (int i = 0; i < L5Lianas.Length; i++)
            {
                var l = L5Lianas[i];
                Vector2 mn = l.Min, mx = l.Max;
                var vis = Prop(l.name, "prop_liana", new Vector2(l.c.x, mn.y - 0.2f), 1f, i % 2 == 1, z);
                vis.transform.localScale = new Vector3(1.3f, (mx.y - mn.y + 0.2f) / 3.45f, 1f);
                vis.sortingLayerName = RaranesBuilder.SortingMidground;
                vis.sortingOrder = OrderDeck - 2;
                vis.color = l.floor == 1 ? L5GoldLeaf : Color.white;
                var climb = Trigger<ClimbZone>(l.name + " (trepar)", l.c, new Vector2(1.3f, l.size.y), z);
                float top0 = l.floor == 0 ? F1 - 0.1f : mn.y;
                var deck = Trigger<CanopyDeck>(l.name + " (seguro)", new Vector2(l.c.x, (top0 + mx.y + 0.3f) * 0.5f), new Vector2(1.6f, mx.y + 0.3f - top0), z);
                deck.safePoint = Point(l.name + " (punto seguro)", new Vector2(l.c.x, mx.y + 0.6f), z);
                points[i] = climb.transform;
            }

            // Corazón en la rama del corazón
            Material add = AssetFactory.GetAdditiveMaterial();
            GameObject heart = new GameObject("Corazón extra");
            heart.transform.SetParent(z, false);
            heart.transform.position = L5Heart;
            var hs = heart.AddComponent<SpriteRenderer>();
            hs.sprite = TDS("item_heart");
            hs.sortingLayerName = RaranesBuilder.SortingProps;
            hs.sortingOrder = 10;
            var hc = heart.AddComponent<CircleCollider2D>();
            hc.isTrigger = true; hc.radius = 0.5f;
            var hp = heart.AddComponent<HeartPickup>();
            hp.spriteRenderer = hs;
            hp.message = "¡Un corazón en el árbol dorado! Nico tiene una vida extra.";
            Firefly(z, L5Heart + new Vector2(0f, 0.2f), add, 3.5f, 0.6f, 0.1f).color = new Color(1f, 0.55f, 0.6f, 0.5f);

            // Destellos dorados alrededor de la rama de la Gran Manzana
            for (int i = 0; i < 8; i++)
                Firefly(z, L5GreatApple + new Vector2(R(-3.2f, 3.2f), R(-2.4f, 2.6f)), add, R(1.6f, 2.4f), 0.5f, 0.4f).color = new Color(1f, 0.85f, 0.4f, 0.55f);
            return points;
        }

        static void L5BandEdge(string name, float y, int lowerFloor, Transform parent)
        {
            var gaps = new List<float>();
            foreach (var l in L5Lianas) if (l.floor == lowerFloor) gaps.Add(l.c.x);
            gaps.Sort();
            float x = L5WorldMin.x, g = 1.0f;
            int k = 0;
            foreach (float gx in gaps)
            {
                float x1 = gx - g;
                if (x1 > x) Wall($"{name} ({k++})", new Vector2((x + x1) * 0.5f, y), new Vector2(x1 - x, 0.6f), parent);
                x = gx + g;
            }
            if (L5WorldMax.x > x) Wall($"{name} ({k})", new Vector2((x + L5WorldMax.x) * 0.5f, y), new Vector2(L5WorldMax.x - x, 0.6f), parent);
        }

        static void L5Deck(L2Rect d, Transform parent)
        {
            bool high = d.floor >= 2;
            bool golden = high || d.name.StartsWith("Tronco dorado");
            Vector2 shadowOff = high ? new Vector2(0.45f, -0.75f) : new Vector2(0.25f, -0.4f);
            var shadow = Tiled(d.name + " (sombra)", "tile_bark", d.c + shadowOff, d.size, RaranesBuilder.SortingMidground, OrderDeckShadow, parent);
            shadow.color = new Color(0f, 0f, 0f, high ? 0.45f : 0.38f);
            Tiled(d.name, "tile_bark", d.c, d.size, RaranesBuilder.SortingMidground, OrderDeck, parent).color = golden ? L5GoldBark : Color.white;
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
                lsr.color = golden ? L5GoldLeaf : new Color(1f, 0.92f, 0.78f);
                lsr.sortingLayerName = RaranesBuilder.SortingMidground;
                lsr.sortingOrder = OrderDeckShadow - 1;
            }
            var deck = Trigger<CanopyDeck>(d.name + " (seguro)", d.c, d.size, parent);
            deck.safePoint = deck.transform;
        }

        static void MakeGreatApple(AppleCollectible apple)
        {
            var sr = apple.spriteRenderer != null ? apple.spriteRenderer : apple.GetComponent<SpriteRenderer>();
            if (sr != null) { sr.sprite = TDS("item_bigapple"); sr.sortingOrder = 6; }
            var col = apple.GetComponent<CircleCollider2D>();
            if (col != null) { col.radius = 0.8f; col.offset = new Vector2(0f, -0.2f); }
            var shadow = apple.transform.Find("Sombra");
            if (shadow != null) { shadow.localScale = new Vector3(1.1f, 1.1f, 1f); shadow.localPosition = new Vector3(0f, -0.8f, 0f); }
            apple.bobAmplitude = 0.12f;
            apple.bobSpeed = 1.6f;

            var halo = new GameObject("Brillo de la Gran Manzana");
            halo.transform.SetParent(apple.transform, false);
            halo.transform.localScale = new Vector3(3.2f, 3.2f, 1f);
            var hsr = halo.AddComponent<SpriteRenderer>();
            hsr.sprite = TDS("fx_glow");
            hsr.sharedMaterial = AssetFactory.GetAdditiveMaterial();
            hsr.color = new Color(1f, 0.82f, 0.35f, 0.6f);
            hsr.sortingLayerName = RaranesBuilder.SortingProps;
            hsr.sortingOrder = 4;
        }

        // ================================================================== fase 2: el camino de las zarzas

        static GameObject BuildL5Escape(Transform world, out Transform escapeStart, out SnakeHole frenzyHole)
        {
            var z = new GameObject("Zona: El camino de las zarzas (la huida)").transform; z.SetParent(world, false);

            escapeStart = Point("Inicio de la huida (pie del árbol dorado)", L5EscapeStart, z);

            // Madriguera de donde sale Ssspencer en frenesí
            var hsr = Prop("Madriguera del frenesí", "prop_snakehole", L5FrenzyHole, 1.15f, false, z);
            hsr.color = new Color(1f, 0.8f, 0.76f);
            frenzyHole = hsr.gameObject.AddComponent<SnakeHole>();
            frenzyHole.spriteRenderer = hsr;
            frenzyHole.dustSprite = TDS("fx_dust");
            frenzyHole.emergeOffset = new Vector2(0f, -0.3f);
            // la rama dorada rota, tirada al pie del árbol
            var branch = Prop("Rama dorada rota", "prop_log", L5EscapeStart + new Vector2(-2.2f, 1.4f), 0.9f, true, z);
            branch.color = L5GoldBark;

            foreach (var r in L5EscapePits) L5Pit(r, z, "¡Nico cayó en un agujero del camino!");
            foreach (var r in L5EscapeLows)
            {
                var sr = Prop("Raíz atravesada (brincar)", "prop_root_v", new Vector2(r.c.x - 0.09f, r.Min.y - 0.15f), 1f, false, z);
                sr.transform.localScale = new Vector3(0.75f, r.size.y / 5.2f * 1.15f, 1f);
                var box = sr.gameObject.AddComponent<BoxCollider2D>();
                box.size = new Vector2(r.size.x / 0.75f, r.size.y / sr.transform.localScale.y);
                box.offset = new Vector2(0.09f / 0.75f, (r.size.y * 0.5f + 0.15f) / sr.transform.localScale.y);
                Low(box);
            }

            // Matas de zarza sobre el borde del camino (relieve: el zarzal no es plano)
            int placed = 0, tries = 0;
            while (placed < 60 && tries++ < 4000)
            {
                Vector2 p = new Vector2(R(L5HedgeRegion.xMin + 0.4f, L5WorldMax.x - 0.4f), R(L5HedgeRegion.yMin + 0.4f, L5HedgeRegion.yMax - 0.6f));
                if (InL5Corridor(p) || InL5Corridor(p + Vector2.down * 0.7f) || InL5Corridor(p + Vector2.up * 0.4f)) continue;
                bool edge = InL5Corridor(p + new Vector2(1.2f, 0f)) || InL5Corridor(p + new Vector2(-1.2f, 0f)) || InL5Corridor(p + new Vector2(0f, -1.4f)) || InL5Corridor(p + new Vector2(0f, 1.2f));
                if (!edge && _rng.NextDouble() < 0.6) continue;
                Prop("Mata de zarza", "prop_bramble", p + Vector2.down * 0.5f, R(0.8f, 1.05f), _rng.NextDouble() < 0.5, z).color = new Color(0.92f, 0.86f, 0.86f);
                placed++;
            }

            // La zarza que cierra el camino durante la fase 1 (se abre al empezar la huida)
            var gate = new GameObject(L5Gate.name);
            gate.transform.SetParent(z, false);
            Wall("Zarza (pared)", L5Gate.c, L5Gate.size, gate.transform);
            for (int i = 0; i < 3; i++)
                Prop("Zarza (cierra el camino)", "prop_bramble", new Vector2(L5Gate.c.x + R(-0.1f, 0.1f), L5Gate.Min.y + 0.2f + i * 1.05f), R(0.8f, 0.95f), i % 2 == 1, gate.transform);

            // Luciérnagas: el camino se ve aunque ya es de noche
            Material add = AssetFactory.GetAdditiveMaterial();
            for (int i = 0; i < L5FrenzyPath.Length - 1; i++)
                Firefly(z, Vector2.Lerp(L5FrenzyPath[i], L5FrenzyPath[i + 1], 0.5f), add, R(2.2f, 2.8f), 0.45f, 0.3f);
            return gate;
        }

        // ================================================================== relleno y decoración

        static bool L5Reserved(Vector2 p, float margin = 0f)
        {
            if (p.x > L5HedgeRegion.xMin - 1.2f) return true;                         // el zarzal
            if (p.y > L5Floor1Y - 2.6f) return true;                                    // troncos y lianas
            if (p.y > -5.8f && p.y < 3f) return true;                                   // las dos filas de agujeros
            if ((p - L5Home).magnitude < 6f) return true;
            if (DistToPath(p) < 1.8f + margin) return true;
            foreach (var h in L5SnakeHoles) if ((p - h).magnitude < 3f) return true;
            foreach (var h in L5Hides) if ((p - h).magnitude < 1.6f) return true;
            foreach (var l in L5Lows) if ((p - l.c).magnitude < 2.2f) return true;
            return false;
        }

        static void BuildL5Fill()
        {
            var z = new GameObject("Árboles").transform; z.SetParent(_objects, false);
            for (float x = L5WorldMin.x; x <= L5HedgeRegion.xMin - 1f; x += 1.6f)
                if (Mathf.Abs(x - L5Home.x) > 2.5f)
                {
                    var t = Prop("Árbol", "prop_tree_deep", new Vector2(x + R(-0.3f, 0.3f), L5WorldMin.y - 0.9f + R(-0.2f, 0.2f)), R(0.85f, 1.0f), _rng.NextDouble() < 0.5, z);
                    t.color = new Color(0.95f, 0.84f, 0.78f);
                    Footprint(t, 0.7f, 0.45f);
                }
            for (float y = L5WorldMin.y + 2f; y < L5Floor1Y - 2f; y += 1.7f)
            {
                if (y > -6f && y < 3f) continue;
                var t = Prop("Árbol", "prop_tree_deep_b", new Vector2(L5WorldMin.x + 0.8f + R(-0.3f, 0.3f), y + R(-0.3f, 0.3f)), R(1f, 1.15f), _rng.NextDouble() < 0.5, z);
                t.color = new Color(0.95f, 0.84f, 0.78f);
                Footprint(t, 0.7f, 0.45f);
            }
            var placed = new List<Vector2>();
            int tries = 0;
            while (placed.Count < 22 && tries++ < 6000)
            {
                Vector2 p = new Vector2(R(L5WorldMin.x + 2.5f, L5HedgeRegion.xMin - 1.5f), R(L5WorldMin.y + 2.5f, L5Floor1Y - 2.8f));
                if (L5Reserved(p)) continue;
                bool close = false;
                foreach (var q in placed) if ((p - q).sqrMagnitude < 3.2f * 3.2f) { close = true; break; }
                if (close) continue;
                placed.Add(p);
                var t = Prop("Árbol", _rng.NextDouble() < 0.5 ? "prop_tree_deep" : "prop_tree_deep_b", p, R(0.9f, 1.1f), _rng.NextDouble() < 0.5, z);
                t.color = new Color(0.95f, 0.84f, 0.78f);
                Footprint(t, 0.7f, 0.45f);
            }
        }

        static void BuildL5Decoration(Transform world)
        {
            var z = new GameObject("Decoración").transform; z.SetParent(_objects, false);
            string[] deco = { "prop_grass", "prop_grass", "prop_fern", "prop_stone", "prop_mushroom_red", "prop_flower_yellow", "prop_grass" };
            int n = 0, tries = 0;
            while (n < 90 && tries++ < 5000)
            {
                Vector2 p = new Vector2(R(L5WorldMin.x + 1f, L5HedgeRegion.xMin - 0.8f), R(L5WorldMin.y + 1f, L5Floor1Y - 1.4f));
                if (DistToPath(p) < 1.0f) continue;
                bool inPit = false;
                foreach (var r in L5Pits) if (Mathf.Abs(p.x - r.c.x) < r.size.x * 0.5f + 0.6f && Mathf.Abs(p.y - r.c.y) < r.size.y * 0.5f + 0.8f) inPit = true;
                if (inPit) continue;
                string s = deco[_rng.Next(deco.Length)];
                Prop("Decoración", s, p, s == "prop_grass" || s == "prop_fern" ? R(0.8f, 1.05f) : R(0.5f, 0.8f), _rng.NextDouble() < 0.5, z).color = L5Sunset;
                n++;
            }
            // Luciérnagas: anochece
            Material add = AssetFactory.GetAdditiveMaterial();
            var flies = new GameObject("Luciérnagas").transform; flies.SetParent(world, false);
            Vector2[] spots =
            {
                new Vector2(-8f, -14f), new Vector2(-20f, -16f), new Vector2(-24f, 3f), new Vector2(-12f, 8f), new Vector2(0f, 10.5f),
                new Vector2(-18f, 10.5f), new Vector2(-6f, -8f), new Vector2(3f, -12f), new Vector2(-16f, -1f), new Vector2(-8f, 22f),
                new Vector2(0f, 40f), new Vector2(-8f, 36f)
            };
            foreach (var s in spots) Firefly(flies, s, add, R(2.4f, 3.2f), 0.45f);
        }

        static void BuildL5Story(Transform world)
        {
            var z = new GameObject("Historia").transform; z.SetParent(world, false);
            Story("Aviso: el árbol dorado", new Vector2(0f, -14.4f), new Vector2(6f, 1.6f), z,
                "Nico: Allá, al norte, brilla el árbol dorado. La Gran Manzana está en la rama más alta.",
                "Nico: Hoy necesito todo lo que aprendí: brincar troncos, esquivar agujeros, trepar lianas...");
            Story("Aviso: zarzal", new Vector2(4f, -11f), new Vector2(1.4f, 4f), z,
                "Nico: Un zarzal enorme... nadie puede pasar por ahí. Mejor sigo hacia el árbol.");
            Story("Aviso: agujeros", new Vector2(-10f, -7f), new Vector2(10f, 1.2f), z,
                "Nico: Dos filas de agujeros. Solo hay pasos angostos... y Ssspencer sale de cualquier madriguera.",
                "Si Ssspencer te ve, escóndete en un arbusto (E) o corre lejos de su territorio.");
            Story("Aviso: lianas", new Vector2(-9f, 9.6f), new Vector2(20f, 1.2f), z,
                "Nico: Las lianas suben al árbol dorado. ¡Arriba!");
            Story("Aviso: el tronco dorado", new Vector2(-8f, 25.4f), new Vector2(3f, 2f), z,
                "Nico: El tronco dorado... Esta liana llega hasta las copas. La Gran Manzana está cerca.");
            Story("Aviso: copas doradas", new Vector2(-8f, 35f), new Vector2(3.4f, 2.2f), z,
                "Nico: ¡Qué alto! Los huecos son grandes: doble brinco entre las copas.");
            Story("Aviso: el camino de las zarzas", new Vector2(19.5f, 4.6f), new Vector2(3f, 1f), z,
                "¡Agujeros y raíces en el camino! Brinca sin detenerte.");
            Story("Aviso: ya casi", new Vector2(14f, -15.5f), new Vector2(1f, 3f), z,
                "Nico: ¡Ya veo la madriguera! ¡Un poco más!");
        }
    }
}
