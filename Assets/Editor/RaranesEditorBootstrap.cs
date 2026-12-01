using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Raranes.EditorTools
{
    /// <summary>
    /// Garantiza que el editor abra el juego real y no una escena "Untitled".
    /// - Al cargar el editor, si la escena activa está vacía, abre MainMenu.
    /// - Fuerza que Play arranque siempre desde MainMenu (se puede desactivar).
    /// </summary>
    [InitializeOnLoad]
    public static class RaranesEditorBootstrap
    {
        public const string MainMenuPath = "Assets/Scenes/MainMenu.unity";
        const string SessionKey = "Raranes.Bootstrap.MainMenuChecked";
        const string PrefDisablePlay = "Raranes.DisablePlayStartScene";

        static RaranesEditorBootstrap()
        {
            if (IsRunningTests()) return;
            EditorApplication.delayCall += OnEditorReady;
        }

        static bool IsRunningTests()
        {
            string[] args = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length; i++)
            {
                if (string.Equals(args[i], "-runTests", System.StringComparison.OrdinalIgnoreCase)) return true;
                if (string.Equals(args[i], "-testPlatform", System.StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }

        static void OnEditorReady()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;

            SceneAsset menu = AssetDatabase.LoadAssetAtPath<SceneAsset>(MainMenuPath);
            if (menu == null) return;

            if (!EditorPrefs.GetBool(PrefDisablePlay, false))
                EditorSceneManager.playModeStartScene = menu;

            if (SessionState.GetBool(SessionKey, false)) return;
            SessionState.SetBool(SessionKey, true);

            Scene active = EditorSceneManager.GetActiveScene();
            if (!string.IsNullOrEmpty(active.path)) return;

            // Una escena Untitled recién creada tiene como mucho cámara + luz.
            if (active.rootCount <= 2)
            {
                EditorSceneManager.OpenScene(MainMenuPath, OpenSceneMode.Single);
                Debug.Log("RARANES: se detectó una escena Untitled vacía; se abrió MainMenu automáticamente.");
            }
        }

        [MenuItem("Raranes/Abrir MainMenu", false, 40)]
        public static void OpenMainMenu()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(MainMenuPath, OpenSceneMode.Single);
        }

        [MenuItem("Raranes/Jugar desde MainMenu", false, 41)]
        public static void PlayMainMenu()
        {
            if (EditorApplication.isPlaying) return;

            EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(MainMenuPath);
            EditorSceneManager.OpenScene(MainMenuPath, OpenSceneMode.Single);
            EditorApplication.isPlaying = true;
        }

        [MenuItem("Raranes/Activar o desactivar inicio forzado en MainMenu", false, 42)]
        static void ToggleForcedStart()
        {
            bool disabled = EditorPrefs.GetBool(PrefDisablePlay, false);
            EditorPrefs.SetBool(PrefDisablePlay, !disabled);

            EditorSceneManager.playModeStartScene = disabled
                ? AssetDatabase.LoadAssetAtPath<SceneAsset>(MainMenuPath)
                : null;

            Debug.Log("RARANES: inicio forzado en MainMenu " + (disabled ? "activado" : "desactivado") + ".");
        }
    }
}
