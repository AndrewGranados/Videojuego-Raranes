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
            }
            catch (Exception e)
            {
                Debug.LogError("RARANES: error renderizando capturas: " + e);
            }

            Debug.Log($"RARANES: {ok} capturas renderizadas en {OutDir}.");
        }

        static bool RenderScene(string sceneName, string fileName, Vector3? cameraOverride)
        {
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
