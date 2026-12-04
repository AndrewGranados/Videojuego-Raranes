using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Raranes.EditorTools
{
    /// <summary>
    /// Renderiza capturas reales de las escenas a docs/capturas usando la cámara del
    /// propio juego. Sirve como evidencia visual sin depender de la ventana Game.
    /// </summary>
    public static class RaranesPreviewRenderer
    {
        const int W = 1280;
        const int H = 720;
        const string OutDir = "docs/capturas";

        struct CanvasState
        {
            public Canvas Canvas;
            public RenderMode Mode;
            public Camera WorldCamera;
            public float PlaneDistance;
            public int SortingLayerID;
            public int SortingOrder;
        }

        [MenuItem("Raranes/Renderizar capturas de escenas", false, 60)]
        public static void RenderAll()
        {
            Directory.CreateDirectory(OutDir);

            int ok = 0;
            try
            {
                if (RenderScene("MainMenu", "01_MainMenu", null)) ok++;
                if (RenderScene("Intro", "02_Intro", null)) ok++;
                if (RenderScene("Instructions", "03_Instructions", null)) ok++;
                if (RenderScene("Level01_ElPequenoBosque", "04_Level01_inicio", null)) ok++;
                if (RenderScene("Level01_ElPequenoBosque", "05_Level01_centro", new Vector3(24f, 5f, -10f))) ok++;
                if (RenderScene("LevelComplete", "06_LevelComplete", null)) ok++;
                if (RenderScene("GameOver", "07_GameOver", null)) ok++;
                if (RenderScene("Level02_ElBosqueProfundo", "08_Level02_inicio", null)) ok++;
                if (RenderScene("Level04_ElTerritorio", "09_Level04_inicio", null)) ok++;
                if (RenderScene("Level04_ElTerritorio", "10_Level04_grieta_puente_oeste", new Vector3(-12f, -4f, -10f))) ok++;
                if (RenderScene("Level04_ElTerritorio", "11_Level04_muralla_y_pasos", new Vector3(0f, 7.5f, -10f))) ok++;
                if (RenderScene("Level04_ElTerritorio", "12_Level04_nido_de_mudas", new Vector3(18f, 3f, -10f))) ok++;
                if (RenderScene("Level04_ElTerritorio", "13_Level04_guarida_y_arbol_dorado", new Vector3(1.5f, 39.5f, -10f))) ok++;
                if (RenderScene("Level04_ElTerritorio", "14_Level04_cueva", new Vector3(19.5f, -79.5f, -10f))) ok++;
                if (RenderScene("Level05_LaGranManzana", "15_Level05_inicio", null)) ok++;
                if (RenderScene("Level05_LaGranManzana", "16_Level05_agujeros_y_madrigueras", new Vector3(-9f, -2f, -10f))) ok++;
                if (RenderScene("Level05_LaGranManzana", "17_Level05_ramas_del_arbol_dorado", new Vector3(-4f, 20f, -10f))) ok++;
                if (RenderScene("Level05_LaGranManzana", "18_Level05_la_gran_manzana", new Vector3(-0.5f, 42f, -10f))) ok++;
                if (RenderScene("Level05_LaGranManzana", "19_Level05_camino_de_las_zarzas", new Vector3(16f, -3f, -10f))) ok++;
                if (RenderScene("Level05_LaGranManzana", "20_Level05_huida_hacia_la_madriguera", new Vector3(10f, -14f, -10f))) ok++;
                if (RenderScene("LevelComplete", "21_LevelComplete_final", null)) ok++;
                if (RenderScene("MainMenu", "22_MainMenu_elegir_nivel", null)) ok++;
                if (RenderScene("Level03_ElPantano", "23_Level03_inicio", null)) ok++;
                if (RenderScene("Level03_ElPantano", "24_Level03_laguna_de_los_nenufares", new Vector3(0f, -9.5f, -10f))) ok++;
                if (RenderScene("Level03_ElPantano", "25_Level03_pasillo_de_plantas_y_lodo", new Vector3(-4f, 3f, -10f))) ok++;
                if (RenderScene("Level03_ElPantano", "26_Level03_charco_grande", new Vector3(0f, 14.5f, -10f))) ok++;
                if (RenderScene("Level03_ElPantano", "27_Level03_huellas_de_ssspencer", new Vector3(0f, 27.5f, -10f))) ok++;
                if (RenderScene("Level03_ElPantano", "28_Level03_sauce_hundido", new Vector3(14f, -81f, -10f))) ok++;
            }
            catch (Exception e)
            {
                Debug.LogError("RARANES: error renderizando capturas: " + e);
            }

            Debug.Log($"RARANES: {ok} capturas renderizadas en {OutDir}.");
        }

        static bool _finalEnding;
        static bool _levelSelect;

        static bool RenderScene(string sceneName, string fileName, Vector3? cameraOverride)
        {
            _finalEnding = fileName.Contains("final");
            _levelSelect = fileName.Contains("elegir_nivel");
            string scenePath = RaranesBuilder.ScenePath(sceneName);
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath) == null)
            {
                Debug.LogWarning($"RARANES: no existe la escena {scenePath}.");
                return false;
            }

            EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

            Camera cam = FindGameCamera();
            if (cam == null)
            {
                Debug.LogWarning($"RARANES: {sceneName} no tiene cámara.");
                return false;
            }

            PopulatePreviewText(sceneName);

            Vector3 originalPosition = cam.transform.position;
            RenderTexture originalTarget = cam.targetTexture;
            bool originalEnabled = cam.enabled;
            Canvas[] canvases = UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None);
            CanvasState[] states = new CanvasState[canvases.Length];

            for (int i = 0; i < canvases.Length; i++)
            {
                states[i] = new CanvasState
                {
                    Canvas = canvases[i],
                    Mode = canvases[i].renderMode,
                    WorldCamera = canvases[i].worldCamera,
                    PlaneDistance = canvases[i].planeDistance,
                    SortingLayerID = canvases[i].sortingLayerID,
                    SortingOrder = canvases[i].sortingOrder
                };
            }

            RenderTexture rt = new RenderTexture(W, H, 24, RenderTextureFormat.ARGB32);
            Texture2D tex = new Texture2D(W, H, TextureFormat.RGB24, false);

            try
            {
                if (cameraOverride.HasValue) cam.transform.position = cameraOverride.Value;

                cam.targetTexture = rt;
                cam.aspect = (float)W / H;
                cam.rect = new Rect(0f, 0f, 1f, 1f);
                cam.enabled = true;

                for (int i = 0; i < canvases.Length; i++)
                {
                    Canvas canvas = canvases[i];
                    if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
                    {
                        canvas.renderMode = RenderMode.ScreenSpaceCamera;
                        canvas.worldCamera = cam;
                        canvas.planeDistance = 1f;
                        canvas.sortingLayerName = RaranesBuilder.SortingForeground;
                        canvas.sortingOrder = 100 + canvas.sortingOrder;
                    }
                }

                Canvas.ForceUpdateCanvases();
                cam.Render();

                RenderTexture.active = rt;
                tex.ReadPixels(new Rect(0f, 0f, W, H), 0, 0);
                tex.Apply();

                string outPath = Path.Combine(OutDir, fileName + ".png");
                File.WriteAllBytes(outPath, tex.EncodeToPNG());
                Debug.Log($"RARANES: captura {outPath} ({(cam.orthographic ? "ortográfica" : "perspectiva")}).");
                return true;
            }
            finally
            {
                cam.targetTexture = originalTarget;
                cam.transform.position = originalPosition;
                cam.enabled = originalEnabled;

                for (int i = 0; i < states.Length; i++)
                {
                    if (states[i].Canvas == null) continue;
                    states[i].Canvas.renderMode = states[i].Mode;
                    states[i].Canvas.worldCamera = states[i].WorldCamera;
                    states[i].Canvas.planeDistance = states[i].PlaneDistance;
                    states[i].Canvas.sortingLayerID = states[i].SortingLayerID;
                    states[i].Canvas.sortingOrder = states[i].SortingOrder;
                }

                RenderTexture.active = null;
                UnityEngine.Object.DestroyImmediate(rt);
                UnityEngine.Object.DestroyImmediate(tex);
            }
        }

        static void PopulatePreviewText(string sceneName)
        {
            // HUD de los niveles: el nombre y las manzanas se llenan al jugar; en la captura se ponen aquí
            Raranes.LevelManager lm = UnityEngine.Object.FindFirstObjectByType<Raranes.LevelManager>();
            Raranes.UIManager hud = UnityEngine.Object.FindFirstObjectByType<Raranes.UIManager>();
            if (lm != null && hud != null)
            {
                hud.homeName = lm.homeName;
                hud.SetLevelInfo(lm.levelNumber, lm.levelDisplayName, lm.applesRequired);
            }

            if (sceneName == "MainMenu" && _levelSelect)
            {
                Raranes.MainMenuUI menu = UnityEngine.Object.FindFirstObjectByType<Raranes.MainMenuUI>();
                if (menu != null && menu.levelSelectPanel != null && menu.levelButtons != null)
                {
                    menu.levelSelectPanel.SetActive(true);
                    for (int i = 0; i < menu.levelButtons.Length; i++)
                    {
                        var label = menu.levelButtons[i].GetComponentInChildren<UnityEngine.UI.Text>();
                        bool exists = i != 2; // el Nivel 3 todavía no existe
                        menu.levelButtons[i].interactable = exists;
                        if (label != null)
                            label.text = $"Día {i + 1}\n<size=20>{menu.levelNames[i]}{(exists ? "" : " · próximamente")}</size>";
                    }
                }
            }

            if (sceneName == "Intro")
            {
                Raranes.IntroSequence intro = UnityEngine.Object.FindFirstObjectByType<Raranes.IntroSequence>();
                if (intro != null && intro.lines != null && intro.lines.Length > 0)
                {
                    Raranes.IntroSequence.Line line = intro.lines[0];
                    if (intro.speakerText != null) intro.speakerText.text = line.speaker;
                    if (intro.dialogueText != null) intro.dialogueText.text = line.text;
                    if (intro.portraitImage != null)
                    {
                        intro.portraitImage.sprite = line.portrait;
                        intro.portraitImage.enabled = line.portrait != null;
                    }
                }
            }
            else if (sceneName == "LevelComplete" && _finalEnding)
            {
                // Captura del final del juego (Nivel 5)
                Raranes.LevelCompleteUI ui = UnityEngine.Object.FindFirstObjectByType<Raranes.LevelCompleteUI>();
                if (ui != null && ui.endings != null)
                    foreach (var e in ui.endings)
                        if (e != null && e.level == 5)
                        {
                            if (ui.titleText != null && !string.IsNullOrEmpty(e.title)) ui.titleText.text = e.title;
                            if (ui.infoText != null) ui.infoText.text = "Día 5 superado — Nivel 5: La gran manzana";
                            if (ui.dialogueText != null) ui.dialogueText.text = e.dialogue[e.dialogue.Length - 1];
                            if (ui.speakerText != null) ui.speakerText.text = "";
                            if (ui.portrait != null) ui.portrait.enabled = false;
                            if (ui.nextButtonLabel != null) ui.nextButtonLabel.text = e.lastButton;
                            if (ui.levelNodes != null)
                                foreach (var n in ui.levelNodes) if (n != null) n.color = new Color(0.55f, 0.85f, 0.45f);
                        }
            }
            else if (sceneName == "LevelComplete")
            {
                Raranes.LevelCompleteUI ui = UnityEngine.Object.FindFirstObjectByType<Raranes.LevelCompleteUI>();
                if (ui != null)
                {
                    if (ui.infoText != null)
                        ui.infoText.text = "Nivel 1 completado — El pequeño bosque\nNiveles 2 a 5 en preparación.";
                    if (ui.dialogueText != null && ui.dialogue != null && ui.dialogue.Length > 0)
                        ui.dialogueText.text = ui.dialogue[0];
                }
            }
            else if (sceneName == "GameOver")
            {
                Raranes.GameOverUI ui = UnityEngine.Object.FindFirstObjectByType<Raranes.GameOverUI>();
                if (ui != null && ui.infoText != null)
                    ui.infoText.text = "Ssspencer atrapó a Nico.\nEl bosque sigue esperando su último bocado...";
            }
        }

        static Camera FindGameCamera()
        {
            Camera[] cameras = UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None);
            foreach (Camera cam in cameras)
            {
                if (cam.CompareTag("MainCamera")) return cam;
            }
            return cameras.Length > 0 ? cameras[0] : null;
        }
    }
}
