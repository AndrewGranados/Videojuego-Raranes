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
            Assert.IsNotNull(player.GetComponent<SpriteRenderer>(), "Nico no tiene SpriteRenderer.");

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
