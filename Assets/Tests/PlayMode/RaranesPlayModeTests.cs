using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Raranes.Tests
{
    /// <summary>
    /// Pruebas de ejecucion real en PlayMode: cargan las escenas y ejercitan el flujo del juego.
    /// No referencian Assembly-CSharp: usan reflexion para no acoplar el ensamblado de tests.
    /// </summary>
    public class RaranesPlayModeTests
    {
        static readonly string[] SceneNames =
        {
            "MainMenu",
            "Intro",
            "Instructions",
            "Level01_ElPequenoBosque",
            "Level02_ElBosqueProfundo",
            "Level03_ElPantano",
            "Level04_ElTerritorio",
            "Level05_LaGranManzana",
            "LevelComplete",
            "GameOver"
        };

        [UnityTest]
        public IEnumerator Escenas_Son_2D_Con_Camara_Ortografica()
        {
            foreach (string sceneName in SceneNames)
            {
                yield return Load(sceneName);

                Assert.AreEqual(sceneName, SceneManager.GetActiveScene().name, "No se cargo la escena esperada.");

                Camera cam = Camera.main;
                Assert.IsNotNull(cam, sceneName + ": falta la camara principal.");
                Assert.IsTrue(cam.orthographic, sceneName + ": la camara no es ortografica.");
                Assert.IsNull(Object.FindFirstObjectByType<Light>(), sceneName + ": contiene una luz 3D.");
                Assert.AreEqual(0, Object.FindObjectsByType<Rigidbody>(FindObjectsSortMode.None).Length,
                    sceneName + ": contiene Rigidbody 3D.");
                Assert.AreEqual(0, Object.FindObjectsByType<BoxCollider>(FindObjectsSortMode.None).Length,
                    sceneName + ": contiene BoxCollider 3D.");
                Assert.AreEqual(0, Object.FindObjectsByType<CharacterController>(FindObjectsSortMode.None).Length,
                    sceneName + ": contiene CharacterController 3D.");

                Canvas canvas = Object.FindFirstObjectByType<Canvas>();
                Assert.IsNotNull(canvas, sceneName + ": falta el Canvas de UI.");
                Assert.IsTrue(canvas.isActiveAndEnabled, sceneName + ": el Canvas esta desactivado.");
            }

            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator Flujo_Menu_Intro_Instrucciones_Nivel()
        {
            yield return Load("MainMenu");
            Click("PlayButton");

            yield return WaitForScene("Intro");
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.AreEqual("Intro", SceneManager.GetActiveScene().name);

            Click("SkipButton");
            yield return WaitForScene("Instructions");
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.AreEqual("Instructions", SceneManager.GetActiveScene().name);

            Click("StartButton");
            yield return WaitForScene("Level01_ElPequenoBosque");
            Assert.AreEqual("Level01_ElPequenoBosque", SceneManager.GetActiveScene().name);

            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator Nivel1_Contenido_Y_Encuadre()
        {
            yield return Load("Level01_ElPequenoBosque");

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            Assert.IsNotNull(player, "No existe el jugador con tag Player.");
            Assert.IsNotNull(player.GetComponent<Rigidbody2D>(), "Nico no tiene Rigidbody2D.");
            Assert.IsNotNull(player.GetComponent<Collider2D>(), "Nico no tiene Collider2D.");
            Assert.IsNotNull(player.GetComponentInChildren<SpriteRenderer>(), "Nico no tiene SpriteRenderer (en su objeto Visual).");

            GameObject enemy = GameObject.Find("Ssspencer");
            Assert.IsNotNull(enemy, "No existe Ssspencer.");
            Assert.IsNotNull(enemy.GetComponent<Rigidbody2D>(), "Ssspencer no tiene Rigidbody2D.");

            GameObject apples = GameObject.Find("Apples");
            Assert.IsNotNull(apples, "No existe el grupo de manzanas.");
            Assert.AreEqual(3, apples.transform.childCount, "Deben existir 3 manzanas.");

            Assert.IsNotNull(GameObject.Find("Refugio"), "No existe el refugio.");

            Camera cam = Camera.main;
            Vector3 viewport = cam.WorldToViewportPoint(player.transform.position);
            Assert.IsTrue(viewport.x > 0f && viewport.x < 1f && viewport.y > 0f && viewport.y < 1f,
                $"Nico no esta en el encuadre inicial: {viewport}");

            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator Captura_Descuenta_Vida_Y_Reaparece()
        {
            yield return Load("Level01_ElPequenoBosque");

            Component gm = FindGameManager();
            Assert.IsNotNull(gm, "No existe GameManager.");
            Assert.AreEqual(3, GetInt(gm, "Lives"));

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            Component pc = player.GetComponent("PlayerController");
            Assert.IsNotNull(pc, "No existe PlayerController.");

            pc.GetType().GetMethod("TryCapture").Invoke(pc, null);
            yield return new WaitForSecondsRealtime(1.9f);

            Assert.AreEqual(2, GetInt(gm, "Lives"), "La captura debe descontar una vida.");
            Assert.IsFalse((bool)pc.GetType().GetProperty("IsCaptured").GetValue(pc), "Nico debe reaparecer.");
            Assert.Less(player.transform.position.x, 8f, "Nico debe reaparecer cerca del refugio.");

            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator Victoria_Lleva_A_LevelComplete()
        {
            yield return Load("Level01_ElPequenoBosque");

            Component gm = FindGameManager();
            Assert.IsNotNull(gm, "No existe GameManager.");

            MethodInfo collect = gm.GetType().GetMethod("CollectApple");
            Assert.IsTrue((bool)collect.Invoke(gm, null));
            Assert.IsTrue((bool)collect.Invoke(gm, null));
            Assert.IsTrue((bool)collect.Invoke(gm, null));

            Component lm = GameObject.Find("LevelManager").GetComponent("LevelManager");
            Assert.IsNotNull(lm, "No existe LevelManager.");
            lm.GetType().GetMethod("OnShelterEntered").Invoke(lm, null);

            yield return WaitForScene("LevelComplete", 6f);
            Assert.AreEqual("LevelComplete", SceneManager.GetActiveScene().name);

            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator GameOver_Y_Reintento()
        {
            yield return Load("Level01_ElPequenoBosque");

            Component gm = FindGameManager();
            Assert.IsNotNull(gm, "No existe GameManager.");

            MethodInfo lose = gm.GetType().GetMethod("LoseLife");
            lose.Invoke(gm, null);
            lose.Invoke(gm, null);
            lose.Invoke(gm, null);
            Assert.AreEqual(0, GetInt(gm, "Lives"));

            gm.GetType().GetMethod("GoToGameOver").Invoke(gm, null);
            yield return WaitForScene("GameOver", 6f);
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.AreEqual("GameOver", SceneManager.GetActiveScene().name);

            Click("RestartButton");
            yield return WaitForScene("Level01_ElPequenoBosque", 6f);
            Assert.AreEqual("Level01_ElPequenoBosque", SceneManager.GetActiveScene().name);
            Assert.AreEqual(3, GetInt(FindGameManager(), "Lives"));

            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator Tres_Capturas_Conservan_Manzanas_Y_Llevan_A_GameOver()
        {
            yield return Load("Level01_ElPequenoBosque");

            Component gm = FindGameManager();
            Assert.IsNotNull(gm, "No existe GameManager.");
            gm.GetType().GetMethod("ResetRun").Invoke(gm, null);
            yield return Load("Level01_ElPequenoBosque");
            gm = FindGameManager();
            Assert.AreEqual(3, GetInt(gm, "Lives"), "El nivel debe empezar con 3 vidas.");

            Assert.IsTrue((bool)gm.GetType().GetMethod("CollectApple").Invoke(gm, null));

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            Component pc = player.GetComponent("PlayerController");
            MethodInfo capture = pc.GetType().GetMethod("TryCapture");

            // Captura 1 y 2: pierde vida, pero conserva la manzana
            for (int i = 1; i <= 2; i++)
            {
                capture.Invoke(pc, null);
                yield return new WaitForSecondsRealtime(2.8f); // reaparición + invulnerabilidad
                Assert.AreEqual(3 - i, GetInt(gm, "Lives"), $"La captura {i} debe descontar una vida.");
                Assert.AreEqual(1, GetInt(gm, "Apples"), "Las manzanas recogidas no deben perderse al ser atrapado.");
            }

            // Captura 3: se acaban las vidas
            capture.Invoke(pc, null);
            yield return WaitForScene("GameOver", 8f);
            Assert.AreEqual("GameOver", SceneManager.GetActiveScene().name);
            yield return new WaitForSecondsRealtime(0.5f);

            Click("RestartButton");
            yield return WaitForScene("Level01_ElPequenoBosque", 6f);
            gm = FindGameManager();
            Assert.AreEqual(3, GetInt(gm, "Lives"), "Al reintentar, las vidas vuelven a 3.");
            Assert.AreEqual(0, GetInt(gm, "Apples"), "Al reintentar, las manzanas vuelven a su lugar.");

            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator Nivel2_Cinco_Manzanas_Doble_Brinco_Y_Reinicio_Correcto()
        {
            yield return Load("Level02_ElBosqueProfundo");

            Component gm = FindGameManager();
            Assert.IsNotNull(gm, "No existe GameManager.");
            Assert.AreEqual(3, GetInt(gm, "Lives"), "El Día 2 empieza con 3 vidas.");
            Assert.AreEqual(2, GetInt(gm, "LevelNumber"));

            GameObject apples = GameObject.Find("Apples");
            Assert.IsNotNull(apples, "No existe el grupo de manzanas.");
            Assert.AreEqual(5, apples.transform.childCount, "El nivel 2 tiene 5 manzanas.");

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            Component pc = player.GetComponent("PlayerController");
            Assert.IsTrue((bool)pc.GetType().GetField("allowDoubleJump").GetValue(pc), "En el nivel 2 Nico tiene doble brinco.");

            // Perder todas las vidas en el nivel 2 debe reiniciar el nivel 2 (no el 1)
            MethodInfo lose = gm.GetType().GetMethod("LoseLife");
            lose.Invoke(gm, null); lose.Invoke(gm, null); lose.Invoke(gm, null);
            gm.GetType().GetMethod("GoToGameOver").Invoke(gm, null);
            yield return WaitForScene("GameOver", 6f);
            yield return new WaitForSecondsRealtime(0.5f);
            Click("RestartButton");
            yield return WaitForScene("Level02_ElBosqueProfundo", 6f);
            Assert.AreEqual("Level02_ElBosqueProfundo", SceneManager.GetActiveScene().name);
            Assert.AreEqual(3, GetInt(FindGameManager(), "Lives"));

            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator Nivel4_Ocho_Manzanas_Y_Ssspencer_Sigue_Su_Ciclo()
        {
            yield return Load("Level04_ElTerritorio");

            Component gm = FindGameManager();
            Assert.IsNotNull(gm, "No existe GameManager.");
            Assert.AreEqual(3, GetInt(gm, "Lives"), "El Día 4 empieza con 3 vidas.");
            Assert.AreEqual(4, GetInt(gm, "LevelNumber"));

            GameObject apples = GameObject.Find("Apples");
            Assert.IsNotNull(apples, "No existe el grupo de manzanas.");
            Assert.AreEqual(8, apples.transform.childCount, "El nivel 4 tiene 8 manzanas.");

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            Component pc = player.GetComponent("PlayerController");
            Assert.IsTrue((bool)pc.GetType().GetField("allowDoubleJump").GetValue(pc), "En el nivel 4 Nico tiene doble brinco.");

            // Ssspencer recorre sus madrigueras SIEMPRE en el mismo orden: 0 → 1 → 2
            GameObject snake = GameObject.Find("Ssspencer");
            Assert.IsNotNull(snake, "No existe Ssspencer.");
            Component ai = snake.GetComponent("EnemyAI");
            Type aiType = ai.GetType();
            aiType.GetField("blockTime").SetValue(ai, 0.4f); // acelera la prueba
            PropertyInfo holeIndex = aiType.GetProperty("CurrentHoleIndex");
            PropertyInfo blocking = aiType.GetProperty("IsBlocking");
            Assert.AreEqual(0, (int)holeIndex.GetValue(ai), "Ssspencer empieza en la madriguera del puente oeste.");
            Assert.IsTrue((bool)blocking.GetValue(ai), "Al empezar, Ssspencer va a bloquear el puente oeste.");

            var order = new System.Collections.Generic.List<int> { 0 };
            float t = 0f;
            while (order.Count < 3 && t < 30f)
            {
                int h = (int)holeIndex.GetValue(ai);
                if (h != order[order.Count - 1]) order.Add(h);
                t += Time.unscaledDeltaTime;
                yield return null;
            }
            CollectionAssert.AreEqual(new[] { 0, 1, 2 }, order, "Ssspencer debe seguir el ciclo puente oeste → paso oeste → paso este.");

            // La cueva de las mudas es un área oscura a la que se llega por un portal
            Type amType = Type.GetType("Raranes.AreaManager, Assembly-CSharp");
            Component am = (Component)Object.FindFirstObjectByType(amType);
            Type areaType = Type.GetType("Raranes.LevelArea, Assembly-CSharp");
            Component cave = null;
            foreach (Object a in Object.FindObjectsByType(areaType, FindObjectsSortMode.None))
                if ((bool)areaType.GetField("dark").GetValue(a)) cave = (Component)a;
            Assert.IsNotNull(cave, "No existe la cueva oscura.");
            amType.GetMethod("TravelTo").Invoke(am, new object[] { cave, new Vector3(0.5f, -80.6f, 0f) });
            yield return new WaitForSecondsRealtime(1.5f);
            Component current = (Component)amType.GetProperty("Current").GetValue(am);
            Assert.AreEqual(cave, current, "Nico debe estar dentro de la cueva.");

            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator Nivel3_El_Pantano_Agua_Lodo_Y_Nenufares()
        {
            yield return Load("Level03_ElPantano");

            Component gm = FindGameManager();
            Assert.IsNotNull(gm, "No existe GameManager.");
            Assert.AreEqual(3, GetInt(gm, "Lives"), "El Día 3 empieza con 3 vidas.");
            Assert.AreEqual(3, GetInt(gm, "LevelNumber"));
            Assert.AreEqual(6, GameObject.Find("Apples").transform.childCount, "El nivel 3 tiene 6 manzanas.");

            // Ssspencer fuera, para probar solo el pantano
            GameObject snake = GameObject.Find("Ssspencer");
            Assert.IsNotNull(snake, "No existe Ssspencer.");
            snake.SetActive(false);

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            Component pc = player.GetComponent("PlayerController");
            Type pcType = pc.GetType();
            MethodInfo respawn = pcType.GetMethod("Respawn");
            PropertyInfo speed = pcType.GetProperty("SpeedMultiplier");

            // El lodo hace lento a Nico
            respawn.Invoke(pc, new object[] { new Vector3(9f, -1f, 0f) });
            yield return new WaitForSecondsRealtime(0.3f);
            Assert.Less((float)speed.GetValue(pc), 0.99f, "En el lodo Nico camina más lento.");
            respawn.Invoke(pc, new object[] { new Vector3(0f, -14.1f, 0f) });
            yield return new WaitForSecondsRealtime(0.4f);
            Assert.AreEqual(1f, (float)speed.GetValue(pc), 0.001f, "Fuera del lodo, Nico recupera su velocidad.");

            // Caer al agua cuesta una vida y Nico vuelve a la orilla
            player.transform.position = new Vector3(1f, -9.5f, 0f);
            Physics2D.SyncTransforms();
            yield return new WaitForSecondsRealtime(2.2f);
            Assert.AreEqual(2, GetInt(gm, "Lives"), "Caer al agua del pantano descuenta una vida.");
            Assert.Less(player.transform.position.y, -13f, "Nico debe volver a la orilla sur de la laguna.");

            // Los nenúfares viejos se hunden (y dejan de ser suelo seguro)
            Type padType = Type.GetType("Raranes.SinkingPad, Assembly-CSharp");
            Object[] pads = Object.FindObjectsByType(padType, FindObjectsSortMode.None);
            Assert.GreaterOrEqual(pads.Length, 3, "Debe haber nenúfares viejos.");
            Component pad = (Component)pads[0];
            padType.GetMethod("SinkNow").Invoke(pad, null);
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.IsTrue((bool)padType.GetProperty("IsSunk").GetValue(pad), "El nenúfar viejo debe hundirse.");
            Assert.IsFalse(pad.GetComponent<Collider2D>().enabled, "Un nenúfar hundido no sostiene a Nico.");

            // Plantas carnívoras y el siguiente nivel
            Type plantType = Type.GetType("Raranes.BitingPlant, Assembly-CSharp");
            Assert.GreaterOrEqual(Object.FindObjectsByType(plantType, FindObjectsSortMode.None).Length, 8, "Debe haber plantas carnívoras.");
            Component lm = (Component)Object.FindFirstObjectByType(Type.GetType("Raranes.LevelManager, Assembly-CSharp"));
            Assert.AreEqual("Level04_ElTerritorio", (string)lm.GetType().GetField("nextLevelScene").GetValue(lm));

            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator Nivel2_Continua_Al_Siguiente_Nivel_Que_Exista()
        {
            yield return Load("Level02_ElBosqueProfundo");
            Component gm = FindGameManager();
            Assert.IsNotNull(gm);
            string next = (string)gm.GetType().GetProperty("ResolvedNextLevelScene").GetValue(gm);
            bool has3 = Application.CanStreamedLevelBeLoaded("Level03_ElPantano");
            Assert.AreEqual(has3 ? "Level03_ElPantano" : "Level04_ElTerritorio", next,
                "Si el Nivel 3 aún no existe, del Nivel 2 se continúa al Nivel 4.");

            yield return Load("Level04_ElTerritorio");
            gm = FindGameManager();
            bool has5 = Application.CanStreamedLevelBeLoaded("Level05_LaGranManzana");
            Assert.AreEqual(has5, (bool)gm.GetType().GetProperty("NextLevelAvailable").GetValue(gm));

            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator Nivel5_La_Gran_Manzana_Desata_El_Frenesi()
        {
            yield return Load("Level05_LaGranManzana");

            Component gm = FindGameManager();
            Assert.IsNotNull(gm, "No existe GameManager.");
            Assert.AreEqual(5, GetInt(gm, "LevelNumber"));
            Assert.IsFalse((bool)gm.GetType().GetProperty("NextLevelAvailable").GetValue(gm),
                "El nivel 5 es el último: después del final se vuelve al menú.");

            GameObject apples = GameObject.Find("Apples");
            Assert.IsNotNull(apples, "No existe el grupo de manzanas.");
            Assert.AreEqual(1, apples.transform.childCount, "El nivel 5 solo tiene la Gran Manzana.");

            GameObject snake = GameObject.Find("Ssspencer");
            Component ai = snake.GetComponent("EnemyAI");
            PropertyInfo inFrenzy = ai.GetType().GetProperty("InFrenzy");
            Assert.IsFalse((bool)inFrenzy.GetValue(ai), "En la fase 1 Ssspencer todavía no está en frenesí.");

            Type escType = Type.GetType("Raranes.GreatAppleEscape, Assembly-CSharp");
            Component esc = (Component)Object.FindFirstObjectByType(escType);
            Assert.IsNotNull(esc, "Falta el guion de la huida.");
            GameObject gate = (GameObject)escType.GetField("gate").GetValue(esc);
            Transform escapeStart = (Transform)escType.GetField("escapeStart").GetValue(esc);
            Assert.IsTrue(gate.activeSelf, "En la fase 1 la zarza cierra el camino.");

            // Nico toma la Gran Manzana
            bool got = (bool)gm.GetType().GetMethod("CollectApple").Invoke(gm, null);
            if (!got) escType.GetMethod("BeginEscape").Invoke(esc, null);
            float t = 0f;
            while (!(bool)inFrenzy.GetValue(ai) && t < 8f) { t += Time.unscaledDeltaTime; yield return null; }
            Assert.IsTrue((bool)inFrenzy.GetValue(ai), "Al tomar la Gran Manzana, Ssspencer entra en frenesí.");
            Assert.IsFalse(gate.activeSelf, "La zarza se abre para la huida.");

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            Assert.Less(Vector2.Distance(player.transform.position, escapeStart.position), 1.5f,
                "Nico cae al pie del árbol, al inicio del camino de las zarzas.");
            Component lm = (Component)Object.FindFirstObjectByType(Type.GetType("Raranes.LevelManager, Assembly-CSharp"));
            Assert.AreEqual(escapeStart, lm.GetType().GetField("spawnPoint").GetValue(lm),
                "Si Ssspencer lo atrapa, Nico reaparece al inicio de la huida.");

            // En frenesí Ssspencer sale tras Nico (después de un respiro de 1.2 s; aún no lo alcanza)
            Vector3 before = snake.transform.position;
            yield return new WaitForSecondsRealtime(1.7f);
            Assert.Greater(Vector3.Distance(before, snake.transform.position), 0.5f, "Ssspencer debe perseguir a Nico.");

            LogAssert.NoUnexpectedReceived();
        }

        // Un brinco del recorrido: desde dónde (parado), hacia dónde, si es doble (y cuándo el 2.º Espacio) y a qué rama llega
        struct Hop
        {
            public Vector2 from, dir; public bool twice; public float secondPress; public string target;
            public Hop(float x, float y, Vector2 d, string t, bool dbl = false, float second = 0.06f)
            { from = new Vector2(x, y); dir = d; target = t; twice = dbl; secondPress = second; }
        }

        [UnityTest]
        public IEnumerator Nivel5_Se_Puede_Subir_Brincando_Hasta_La_Gran_Manzana()
        {
            yield return Load("Level05_LaGranManzana");
            GameObject snake = GameObject.Find("Ssspencer");
            if (snake != null) snake.SetActive(false);
            Component gm = FindGameManager();

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            Component pc = player.GetComponent("PlayerController");
            Type pcType = pc.GetType();
            MethodInfo teleport = pcType.GetMethod("Teleport");
            FieldInfo testMove = pcType.GetField("TestMove");
            FieldInfo testJump = pcType.GetField("TestJumpPressed");
            Type deckType = Type.GetType("Raranes.CanopyDeck, Assembly-CSharp");

            // Todo el camino de arriba, con cada brinco desde parado a 0.3 u del borde
            // (los dobles, unos con "Espacio x2" rápido y otros en lo más alto)
            var route = new[]
            {
                new Hop(-18f, 17.1f, Vector2.up, "Rama W2", true, 0.25f),
                new Hop(-1.2f, 17.1f, Vector2.up, "Rama C2"),
                new Hop(-2.9f, 20.7f, Vector2.left, "Tronco dorado"),
                new Hop(6.4f, 17.0f, Vector2.up, "Rama del corazón", true, 0.06f),
                new Hop(-6.3f, 34.9f, Vector2.right, "Copa L"),
                new Hop(-3.1f, 35.9f, Vector2.up, "Copa M", true, 0.06f),
                new Hop(-2.1f, 40.1f, Vector2.right, "Copa N", true, 0.25f),
                new Hop(2.1f, 41.1f, Vector2.up, "Copa O", true, 0.06f),
                new Hop(2.1f, 46.3f, Vector2.up, "La rama de la Gran Manzana"),
            };
            try
            {
                foreach (var h in route)
                {
                    int lives = GetInt(gm, "Lives");
                    teleport.Invoke(pc, new object[] { (Vector3)h.from });
                    yield return new WaitForSecondsRealtime(0.25f);
                    testMove.SetValue(null, (Vector2?)h.dir);
                    testJump.SetValue(null, true);
                    float air = 0.5f;
                    if (h.twice)
                    {
                        yield return new WaitForSecondsRealtime(h.secondPress);
                        testJump.SetValue(null, true);
                        air = Mathf.Max(0.5f, h.secondPress + 0.4f);
                        if (h.secondPress < 0.25f) air = 0.65f;
                        air -= h.secondPress;
                    }
                    yield return new WaitForSecondsRealtime(air + 0.02f);
                    testMove.SetValue(null, (Vector2?)Vector2.zero);
                    yield return new WaitForSecondsRealtime(0.4f);

                    Assert.GreaterOrEqual(GetInt(gm, "Lives"), lives, $"Nico cayó al brincar hacia {h.target}.");
                    string on = "";
                    foreach (var c in Physics2D.OverlapPointAll(player.transform.position))
                        if (c.GetComponent(deckType) != null) on += c.name + " ";
                    StringAssert.Contains(h.target, on, $"Nico debe llegar a {h.target} (está sobre: {on}).");
                }
            }
            finally
            {
                testMove.SetValue(null, null);
                testJump.SetValue(null, false);
            }
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator Selector_De_Niveles_Lleva_Directo_Al_Nivel_5()
        {
            yield return Load("MainMenu");
            Click("LevelSelectButton");
            yield return null;

            GameObject lvl3 = GameObject.Find("Nivel3Button");
            Assert.IsNotNull(lvl3, "El selector debe mostrar los 5 días.");
            bool has3 = Application.CanStreamedLevelBeLoaded("Level03_ElPantano");
            Assert.AreEqual(has3, lvl3.GetComponent<Button>().interactable, "El Nivel 3 solo se puede elegir si ya existe.");
            Assert.IsTrue(GameObject.Find("Nivel4Button").GetComponent<Button>().interactable, "El Nivel 4 se puede elegir sin pasar el 2.");

            Click("Nivel5Button");
            yield return WaitForScene("Level05_LaGranManzana");
            Assert.AreEqual("Level05_LaGranManzana", SceneManager.GetActiveScene().name);
            yield return new WaitForSecondsRealtime(0.3f);
            Component gm = FindGameManager();
            Assert.AreEqual(3, GetInt(gm, "Lives"), "Al elegir un nivel se empieza con 3 vidas.");
            Assert.AreEqual(5, GetInt(gm, "LevelNumber"));

            LogAssert.NoUnexpectedReceived();
        }

        // ---------------------------------------------------------------- Helpers

        static IEnumerator Load(string sceneName)
        {
            SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
            yield return null;
            yield return WaitForScene(sceneName);
            yield return new WaitForSecondsRealtime(0.15f);
        }

        static IEnumerator WaitForScene(string sceneName, float timeout = 4f)
        {
            float elapsed = 0f;
            while (SceneManager.GetActiveScene().name != sceneName && elapsed < timeout)
            {
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            yield return null;
            yield return null;
        }

        static void Click(string buttonName)
        {
            GameObject go = GameObject.Find(buttonName);
            Assert.IsNotNull(go, "No existe el boton " + buttonName + ".");
            Button button = go.GetComponent<Button>();
            Assert.IsNotNull(button, buttonName + " no tiene componente Button.");
            button.onClick.Invoke();
        }

        static Component FindGameManager()
        {
            Type type = Type.GetType("Raranes.GameManager, Assembly-CSharp");
            if (type == null) return null;

            GameObject go = GameObject.Find("GameSystems");
            if (go == null) return null;
            return go.GetComponent(type);
        }

        static int GetInt(Component component, string property)
        {
            PropertyInfo info = component.GetType().GetProperty(property);
            return info != null ? (int)info.GetValue(component) : -1;
        }
    }
}
