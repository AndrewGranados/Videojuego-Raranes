using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Raranes.EditorTools
{
    /// <summary>
    /// Punto de entrada de la generacion automatica del proyecto.
    /// Crea arte, audio, prefabs, escenas, Build Settings y validacion.
    /// </summary>
    public static class RaranesBuilder
    {
        public const int GroundLayer = 6;
        public const int PlayerLayer = 7;
        public const int EnemyLayer = 8;
        public const int GroundMask = 1 << GroundLayer;

        public const string SortingBackground = "Background";
        public const string SortingMidground = "Midground";
        public const string SortingWorld = "World";
        public const string SortingProps = "Props";
        public const string SortingCharacters = "Characters";
        public const string SortingPlatforms = "Platforms";
        public const string SortingForeground = "Foreground";

        static readonly string[] ExtraSortingLayers =
        {
            SortingBackground,
            SortingMidground,
            SortingWorld,
            SortingProps,
            SortingCharacters,
            SortingPlatforms,
            SortingForeground
        };


        public static readonly string[] SceneNames =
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

        public static string ScenePath(string sceneName) => $"Assets/Scenes/{sceneName}.unity";

        [MenuItem("Raranes/Construir proyecto completo", false, 0)]
        public static void BuildAll()
        {
            Debug.Log("RARANES: inicio de la construccion completa.");

            ConfigureProject();
            PixelArt.GenerateAll();
            SoundFactory.GenerateAll();
            AssetFactory.BuildPrefabs();
            SceneFactory.BuildScenes();
            ConfigureBuildSettings();
            ValidationRunner.Run();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("RARANES: construccion completa finalizada.");
        }

        [MenuItem("Raranes/Configurar proyecto", false, 20)]
        public static void ConfigureProject()
        {
            ConfigureLayersAndSorting();

            PlayerSettings.companyName = "UTTT";
            PlayerSettings.productName = "Raranes: El ultimo bocado";
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.runInBackground = true;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;

            AssetDatabase.SaveAssets();
            Debug.Log("RARANES: proyecto configurado (capas, resolucion, producto).");
        }

        static void ConfigureLayersAndSorting()
        {
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
            if (assets == null || assets.Length == 0)
            {
                Debug.LogWarning("RARANES: no se encontro TagManager.asset.");
                return;
            }

            SerializedObject tagManager = new SerializedObject(assets[0]);
            SerializedProperty layers = tagManager.FindProperty("layers");
            if (layers != null)
            {
                SetLayer(layers, GroundLayer, "Ground");
                SetLayer(layers, PlayerLayer, "Player");
                SetLayer(layers, EnemyLayer, "Enemy");
            }
            else
            {
                Debug.LogWarning("RARANES: TagManager sin propiedad 'layers'.");
            }

            ConfigureSortingLayers(tagManager);
            tagManager.ApplyModifiedPropertiesWithoutUndo();
        }

        static void SetLayer(SerializedProperty layers, int index, string name)
        {
            if (index < 0 || index >= layers.arraySize) return;
            SerializedProperty slot = layers.GetArrayElementAtIndex(index);
            if (slot.stringValue != name) slot.stringValue = name;
        }

        static void ConfigureSortingLayers(SerializedObject tagManager)
        {
            SerializedProperty sortingLayers = tagManager.FindProperty("m_SortingLayers");
            if (sortingLayers == null)
            {
                Debug.LogWarning("RARANES: TagManager sin propiedad 'm_SortingLayers'.");
                return;
            }

            int nextId = 1000;
            for (int i = 0; i < sortingLayers.arraySize; i++)
            {
                SerializedProperty id = sortingLayers.GetArrayElementAtIndex(i).FindPropertyRelative("uniqueID");
                if (id != null) nextId = Mathf.Max(nextId, id.intValue + 1);
            }

            foreach (string layerName in ExtraSortingLayers)
            {
                if (HasSortingLayer(sortingLayers, layerName)) continue;

                int index = sortingLayers.arraySize;
                sortingLayers.InsertArrayElementAtIndex(index);
                SerializedProperty element = sortingLayers.GetArrayElementAtIndex(index);
                element.FindPropertyRelative("name").stringValue = layerName;
                element.FindPropertyRelative("uniqueID").intValue = nextId++;
                element.FindPropertyRelative("locked").boolValue = false;
            }

            int desiredIndex = IndexOfSortingLayer(sortingLayers, "Default") + 1;
            foreach (string layerName in ExtraSortingLayers)
            {
                int current = IndexOfSortingLayer(sortingLayers, layerName);
                if (current >= 0 && current != desiredIndex)
                    sortingLayers.MoveArrayElement(current, desiredIndex);
                desiredIndex++;
            }
        }

        static int IndexOfSortingLayer(SerializedProperty sortingLayers, string layerName)
        {
            for (int i = 0; i < sortingLayers.arraySize; i++)
            {
                SerializedProperty name = sortingLayers.GetArrayElementAtIndex(i).FindPropertyRelative("name");
                if (name != null && name.stringValue == layerName) return i;
            }
            return -1;
        }

        static bool HasSortingLayer(SerializedProperty sortingLayers, string layerName)
        {
            for (int i = 0; i < sortingLayers.arraySize; i++)
            {
                SerializedProperty name = sortingLayers.GetArrayElementAtIndex(i).FindPropertyRelative("name");
                if (name != null && name.stringValue == layerName) return true;
            }
            return false;
        }

        [MenuItem("Raranes/Generar build Windows", false, 30)]
        public static void BuildWindows()
        {
            string dir = "Builds/Windows";
            Directory.CreateDirectory(dir);
            string exe = Path.Combine(dir, "Raranes.exe");

            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64))
            {
                Debug.LogError("RARANES: el modulo StandaloneWindows64 no esta instalado.");
                return;
            }

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = System.Array.ConvertAll(SceneNames, ScenePath),
                locationPathName = exe,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result == BuildResult.Succeeded)
                Debug.Log($"RARANES: build Windows OK -> {exe} ({report.summary.totalSize} bytes).");
            else
                Debug.LogError($"RARANES: build Windows fallo: {report.summary.result}.");
        }

        [MenuItem("Raranes/Configurar Build Settings", false, 21)]
        public static void ConfigureBuildSettings()
        {
            EditorBuildSettingsScene[] scenes = new EditorBuildSettingsScene[SceneNames.Length];
            for (int i = 0; i < SceneNames.Length; i++)
                scenes[i] = new EditorBuildSettingsScene(ScenePath(SceneNames[i]), true);

            EditorBuildSettings.scenes = scenes;
            Debug.Log($"RARANES: Build Settings con {scenes.Length} escenas.");
        }
    }
}
