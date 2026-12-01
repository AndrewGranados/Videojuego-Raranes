using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Raranes;

namespace Raranes.EditorTools
{
    /// <summary>
    /// Construye las seis escenas del juego con su UI, camara, nivel y conexiones.
    /// Toda la UI usa uGUI legacy y la fuente integrada del editor.
    /// </summary>
    public static class SceneFactory
    {
        const string ScenesDir = "Assets/Scenes";

        static readonly Color Cream = PixelArt.Hex("#f4e4c1");
        static readonly Color CreamBright = PixelArt.Hex("#fff4d8");
        static readonly Color Gold = PixelArt.Hex("#e0b878");
        static readonly Color Danger = PixelArt.Hex("#e06868");

        public static void BuildScenes()
        {
            Directory.CreateDirectory(ScenesDir);
            AssetDatabase.Refresh();

            BuildMainMenu();
            BuildIntro();
            BuildInstructions();
            BuildLevel01();
            BuildLevelComplete();
            BuildGameOver();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("RARANES: escenas creadas.");
        }

        // ---------------------------------------------------------------- Main Menu

        static void BuildMainMenu()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            AddGameSystems();
            CreateCamera(new Color(0.36f, 0.55f, 0.7f), 5.5f, new Vector3(0f, 0f, -10f));
            AddMusicCue("Assets/Audio/Music/MenuMusic.wav");

            Canvas canvas = CreateCanvas("MenuCanvas", 10);
            AddFullscreenImage(canvas.transform, "Sky", S("Assets/Art/Backgrounds/Sky.png"), Color.white);
            AddBottomStrip(canvas.transform, "ForestFar", S("Assets/Art/Backgrounds/ForestFar.png"), 220f);
            AddBottomStrip(canvas.transform, "ForestMid", S("Assets/Art/Backgrounds/ForestMid.png"), 200f);

            AddSpriteImage(canvas.transform, "Nico", Sheet("Assets/Art/Characters/Nico.png", "Idle0"),
                new Vector2(0f, 0f), new Vector2(0.5f, 0f), new Vector2(170f, 30f), new Vector2(112f, 134f));
            AddSpriteImage(canvas.transform, "Raranes", Sheet("Assets/Art/Characters/Raranes.png", "Idle0"),
                new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(-170f, 26f), new Vector2(96f, 96f));

            Text title = AddText(canvas.transform, "Title", "Raranes", 104, TextAnchor.MiddleCenter, CreamBright);
            Box(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -64f), new Vector2(900f, 120f));
            title.fontStyle = FontStyle.Bold;
            AddOutline(title);

            Text subtitle = AddText(canvas.transform, "Subtitle", "El último bocado", 40, TextAnchor.MiddleCenter, Gold);
            Box(subtitle.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -172f), new Vector2(900f, 56f));
            AddOutline(subtitle);

            Button play = AddButton(canvas.transform, "PlayButton", "Jugar", Center, Center, new Vector2(0f, 20f), new Vector2(380f, 66f), 32);
            Button instructions = AddButton(canvas.transform, "InstructionsButton", "Instrucciones", Center, Center, new Vector2(0f, -58f), new Vector2(380f, 66f), 30);
            Button options = AddButton(canvas.transform, "OptionsButton", "Opciones", Center, Center, new Vector2(0f, -136f), new Vector2(380f, 66f), 30);
            Button credits = AddButton(canvas.transform, "CreditsButton", "Créditos", Center, Center, new Vector2(0f, -214f), new Vector2(380f, 66f), 30);
            Button quit = AddButton(canvas.transform, "QuitButton", "Salir", Center, Center, new Vector2(0f, -292f), new Vector2(380f, 66f), 30);

            // ---- Instructions panel
            GameObject instrRoot = CreatePanelRoot(canvas.transform, "InstructionsPanel");
            Image instrBox = AddPanelBox(instrRoot.transform, new Vector2(840f, 540f));
            AddPanelTitle(instrBox.transform, "Cómo jugar", 205f);
            Text instrBody = AddText(instrBox.transform, "Body",
                "Muévete: A / D o flechas izquierda y derecha\n" +
                "Salta: W, flecha arriba o Espacio\n" +
                "Pausa: Esc\n\n" +
                "Consigue 3 manzanas y vuelve al refugio.\n" +
                "Si Ssspencer te ve, perseguirá a Nico.\n" +
                "Escóndete dentro de los arbustos oscuros para pasar desapercibido.",
                26, TextAnchor.UpperLeft, Cream);
            Box(instrBody.rectTransform, Center, Center, new Vector2(0f, 30f), new Vector2(720f, 300f));
            Button closeInstr = AddButton(instrBox.transform, "Close", "Cerrar", Center, Center, new Vector2(0f, -205f), new Vector2(280f, 60f), 28);

            // ---- Options panel
            GameObject optsRoot = CreatePanelRoot(canvas.transform, "OptionsPanel");
            Image optsBox = AddPanelBox(optsRoot.transform, new Vector2(900f, 560f));
            AddPanelTitle(optsBox.transform, "Opciones", 215f);
            AddOptionRow(optsBox.transform, "Volumen general", 105f, out Slider masterSlider, out Text masterValue);
            AddOptionRow(optsBox.transform, "Música", 0f, out Slider musicSlider, out Text musicValue);
            AddOptionRow(optsBox.transform, "Efectos", -105f, out Slider sfxSlider, out Text sfxValue);
            Button closeOpts = AddButton(optsBox.transform, "Close", "Cerrar", Center, Center, new Vector2(0f, -215f), new Vector2(280f, 60f), 28);

            // ---- Credits panel
            GameObject credRoot = CreatePanelRoot(canvas.transform, "CreditsPanel");
            Image credBox = AddPanelBox(credRoot.transform, new Vector2(840f, 520f));
            AddPanelTitle(credBox.transform, "Créditos", 195f);
            Text credBody = AddText(credBox.transform, "Body",
                "Raranes: El último bocado\n\n" +
                "Concepto original: proyecto académico UTTT\n" +
                "Programación, arte pixel y audio: generados para este proyecto\n" +
                "Motor: Unity 2D\n\n" +
                "Niveles 2 a 5: en preparación",
                26, TextAnchor.UpperCenter, Cream);
            Box(credBody.rectTransform, Center, Center, new Vector2(0f, 20f), new Vector2(720f, 290f));
            Button closeCred = AddButton(credBox.transform, "Close", "Cerrar", Center, Center, new Vector2(0f, -195f), new Vector2(280f, 60f), 28);

            instrRoot.SetActive(false);
            optsRoot.SetActive(false);
            credRoot.SetActive(false);

            MainMenuUI ui = canvas.gameObject.AddComponent<MainMenuUI>();
            ui.playButton = play;
            ui.instructionsButton = instructions;
            ui.optionsButton = options;
            ui.creditsButton = credits;
            ui.quitButton = quit;
            ui.instructionsPanel = instrRoot;
            ui.optionsPanel = optsRoot;
            ui.creditsPanel = credRoot;
            ui.closeInstructionsButton = closeInstr;
            ui.closeOptionsButton = closeOpts;
            ui.closeCreditsButton = closeCred;
            ui.masterSlider = masterSlider;
            ui.musicSlider = musicSlider;
            ui.sfxSlider = sfxSlider;
            ui.masterValueText = masterValue;
            ui.musicValueText = musicValue;
            ui.sfxValueText = sfxValue;

            SaveScene(scene, "MainMenu");
        }

        // ---------------------------------------------------------------- Intro

        static void BuildIntro()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            AddGameSystems();
            CreateCamera(new Color(0.36f, 0.55f, 0.7f), 5.5f, new Vector3(0f, 0f, -10f));
            AddMusicCue("Assets/Audio/Music/MenuMusic.wav");

            Canvas canvas = CreateCanvas("IntroCanvas", 10);
            AddFullscreenImage(canvas.transform, "Sky", S("Assets/Art/Backgrounds/Sky.png"), Color.white);
            AddBottomStrip(canvas.transform, "ForestFar", S("Assets/Art/Backgrounds/ForestFar.png"), 240f);
            AddBottomStrip(canvas.transform, "ForestMid", S("Assets/Art/Backgrounds/ForestMid.png"), 220f);

            Text title = AddText(canvas.transform, "Title", "Raranes: El último bocado", 38, TextAnchor.MiddleLeft, CreamBright);
            Box(title.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(28f, -24f), new Vector2(820f, 50f));
            AddOutline(title);

            Sprite nico = Sheet("Assets/Art/Characters/Nico.png", "Idle0");
            Sprite raranes = Sheet("Assets/Art/Characters/Raranes.png", "Idle0");
            Sprite snake = Sheet("Assets/Art/Characters/Ssspencer.png", "Patrol0");

            Image panel = AddImage(canvas.transform, "DialoguePanel", S("Assets/Art/UI/Panel.png"), Color.white);
            Box(panel.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 36f), new Vector2(1160f, 252f));
            panel.type = Image.Type.Sliced;

            Image portrait = AddSpriteImage(panel.transform, "Portrait", raranes,
                new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(28f, 0f), new Vector2(160f, 160f));

            Text speaker = AddText(panel.transform, "Speaker", "Raranes", 32, TextAnchor.MiddleLeft, Gold);
            Box(speaker.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(208f, -18f), new Vector2(620f, 42f));

            Text dialogue = AddText(panel.transform, "Dialogue", "", 28, TextAnchor.UpperLeft, Cream);
            Box(dialogue.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(208f, -68f), new Vector2(910f, 150f));

            Button next = AddButton(panel.transform, "NextButton", "Siguiente", new Vector2(1f, 0f), new Vector2(1f, 0f),
                new Vector2(-24f, 18f), new Vector2(220f, 56f), 28);
            Button skip = AddButton(canvas.transform, "SkipButton", "Saltar intro", new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-30f, -24f), new Vector2(210f, 50f), 24);

            IntroSequence seq = canvas.gameObject.AddComponent<IntroSequence>();
            seq.speakerText = speaker;
            seq.dialogueText = dialogue;
            seq.portraitImage = portrait;
            seq.nextButton = next;
            seq.skipButton = skip;
            seq.typeSpeed = 42f;
            seq.lines = new[]
            {
                new IntroSequence.Line { speaker = "Raranes", text = "Nico... ya no me siento bien.", portrait = raranes },
                new IntroSequence.Line { speaker = "Nico", text = "No te preocupes. Voy a conseguir comida.", portrait = nico },
                new IntroSequence.Line { speaker = "Raranes", text = "Pero... es peligroso salir.", portrait = raranes },
                new IntroSequence.Line { speaker = "Nico", text = "Volveré antes de que anochezca.", portrait = nico },
                new IntroSequence.Line { speaker = "Ssspencer", text = "Ssss... un pequeño conejo. Qué bocado tan fácil.", portrait = snake },
                new IntroSequence.Line { speaker = "Nico", text = "No pienso quedarme quieto. ¡Voy por las manzanas!", portrait = nico }
            };

            SaveScene(scene, "Intro");
        }

        // ---------------------------------------------------------------- Instructions

        static void BuildInstructions()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            AddGameSystems();
            CreateCamera(new Color(0.36f, 0.55f, 0.7f), 5.5f, new Vector3(0f, 0f, -10f));
            AddMusicCue("Assets/Audio/Music/MenuMusic.wav");

            Canvas canvas = CreateCanvas("InstructionsCanvas", 10);
            AddFullscreenImage(canvas.transform, "Sky", S("Assets/Art/Backgrounds/Sky.png"), Color.white);
            AddBottomStrip(canvas.transform, "ForestFar", S("Assets/Art/Backgrounds/ForestFar.png"), 220f);
            AddBottomStrip(canvas.transform, "ForestMid", S("Assets/Art/Backgrounds/ForestMid.png"), 200f);

            Image panel = AddImage(canvas.transform, "Panel", S("Assets/Art/UI/Panel.png"), Color.white);
            Box(panel.rectTransform, Center, Center, Vector2.zero, new Vector2(920f, 580f));
            panel.type = Image.Type.Sliced;

            AddPanelTitle(panel.transform, "Cómo jugar", 215f);

            Text body = AddText(panel.transform, "Body",
                "Muévete: A / D o flechas izquierda y derecha\n" +
                "Salta: W, flecha arriba o Espacio\n" +
                "Pausa: Esc\n\n" +
                "Objetivo: consigue 3 manzanas y vuelve al refugio.\n\n" +
                "Ssspencer patrulla el bosque. Si te ve, te perseguirá.\n" +
                "Escóndete en los arbustos oscuros para que pierda tu rastro.\n" +
                "Si te atrapa, perderás una vida y las manzanas se dispersarán.",
                27, TextAnchor.UpperLeft, Cream);
            Box(body.rectTransform, Center, Center, new Vector2(0f, 35f), new Vector2(780f, 330f));

            Text context = AddText(panel.transform, "Context", "", 24, TextAnchor.MiddleCenter, Gold);
            Box(context.rectTransform, Center, Center, new Vector2(0f, -145f), new Vector2(780f, 40f));

            Button start = AddButton(panel.transform, "StartButton", "Comenzar aventura", Center, Center,
                new Vector2(-200f, -215f), new Vector2(340f, 64f), 28);
            Button back = AddButton(panel.transform, "BackButton", "Volver al menú", Center, Center,
                new Vector2(200f, -215f), new Vector2(340f, 64f), 28);

            InstructionsUI ui = canvas.gameObject.AddComponent<InstructionsUI>();
            ui.startButton = start;
            ui.backButton = back;
            ui.contextText = context;

            SaveScene(scene, "Instructions");
        }

        // ---------------------------------------------------------------- Level 01

        static void BuildLevel01()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            AddGameSystems();
            AddMusicCue("Assets/Audio/Music/ForestMusic.wav");
            Camera cam = CreateCamera(new Color(0.28f, 0.45f, 0.58f), 5.5f, new Vector3(9.78f, 4.2f, -10f));

            GameObject world = new GameObject("World");

            CreateParallax(world.transform, "Sky", "Assets/Art/Backgrounds/SkyLevel.png",
                new Vector3(24f, 4.5f, 10f), RaranesBuilder.SortingBackground, -100, 0.15f, 0.05f, new Vector3(1.1f, 1f, 1f));
            CreateParallax(world.transform, "ForestFar", "Assets/Art/Backgrounds/ForestFar.png",
                new Vector3(24f, 2.7f, 9f), RaranesBuilder.SortingBackground, -90, 0.35f, 0.12f, new Vector3(2.2f, 1.4f, 1f));
            CreateParallax(world.transform, "ForestMid", "Assets/Art/Backgrounds/ForestMid.png",
                new Vector3(24f, 2.1f, 8f), RaranesBuilder.SortingMidground, -80, 0.6f, 0.2f, new Vector3(1.8f, 1.4f, 1f));

            // Suelo continuo por segmentos (top y = 0).
            CreateGround(world.transform, 7f, 0f, 14f, 6f, "GroundA");
            CreateGround(world.transform, 23f, 0f, 14f, 6f, "GroundB");
            CreateGround(world.transform, 40.5f, 0f, 15f, 6f, "GroundC");
            CreateGround(world.transform, 54f, 0f, 12f, 6f, "GroundD");

            // Profundidad visible en las dos grietas del nivel.
            CreateDecor(world.transform, "RavineA", "Assets/Art/Environment/Ravine.png", new Vector3(15f, 0f, 0f), RaranesBuilder.SortingWorld, -5, 1f);
            CreateDecor(world.transform, "RavineB", "Assets/Art/Environment/Ravine.png", new Vector3(31.5f, 0f, 0f), RaranesBuilder.SortingWorld, -5, 1f);

            CreatePlatform(world.transform, 24f, 2f, 5f, "Platform1");
            CreatePlatform(world.transform, 37f, 1.5f, 4f, "Platform2");
            CreatePlatform(world.transform, 41f, 3f, 4f, "Platform3");
            CreatePlatform(world.transform, 45f, 1.5f, 4f, "Platform4");

            CreateWall(world.transform, -0.5f, 4f, 1f, 24f);
            CreateWall(world.transform, 60.5f, 4f, 1f, 24f);

            // Decoracion (sin colision, detras de personajes).
            CreateDecor(world.transform, "Tree1", "Assets/Art/Environment/Tree.png", new Vector3(0.6f, 0f, 0f), RaranesBuilder.SortingWorld, -20, 0.95f);
            CreateDecor(world.transform, "Tree2", "Assets/Art/Environment/Tree.png", new Vector3(13.4f, 0f, 0f), RaranesBuilder.SortingWorld, -20, 0.85f);
            CreateDecor(world.transform, "Tree3", "Assets/Art/Environment/Tree.png", new Vector3(34.8f, 0f, 0f), RaranesBuilder.SortingWorld, -20, 0.95f);
            CreateDecor(world.transform, "Tree4", "Assets/Art/Environment/Tree.png", new Vector3(49.4f, 0f, 0f), RaranesBuilder.SortingWorld, -20, 0.85f);
            CreateDecor(world.transform, "Tree5", "Assets/Art/Environment/Tree.png", new Vector3(59.2f, 0f, 0f), RaranesBuilder.SortingWorld, -20, 0.95f);
            CreateDecor(world.transform, "Bush1", "Assets/Art/Environment/Bush.png", new Vector3(11f, 0f, 0f), RaranesBuilder.SortingProps, 3, 1f);
            CreateDecor(world.transform, "Bush2", "Assets/Art/Environment/Bush.png", new Vector3(38.8f, 0f, 0f), RaranesBuilder.SortingProps, 3, 0.9f);
            CreateDecor(world.transform, "Rock1", "Assets/Art/Environment/Rock.png", new Vector3(7f, 0f, 0f), RaranesBuilder.SortingProps, 3, 1f);
            CreateDecor(world.transform, "Rock2", "Assets/Art/Environment/Rock.png", new Vector3(52f, 0f, 0f), RaranesBuilder.SortingProps, 3, 1.1f);
            CreateDecor(world.transform, "Log1", "Assets/Art/Environment/Log.png", new Vector3(27f, 0f, 0f), RaranesBuilder.SortingProps, 3, 1f);
            CreateDecor(world.transform, "Log2", "Assets/Art/Environment/Log.png", new Vector3(46f, 0f, 0f), RaranesBuilder.SortingProps, 3, 1f);

            // Refugio (inicio y meta).
            GameObject shelter = InstantiatePrefab("Assets/Prefabs/Environment/Refugio.prefab", new Vector3(2f, 0f, 0f), world.transform);
            ShelterZone shelterZone = shelter.GetComponent<ShelterZone>();

            // Punto de aparicion y jugador.
            GameObject spawn = new GameObject("SpawnPoint");
            spawn.transform.SetParent(world.transform, false);
            spawn.transform.position = new Vector3(4f, 0.1f, 0f);

            GameObject player = InstantiatePrefab("Assets/Prefabs/Characters/Nico.prefab", new Vector3(4f, 0.1f, 0f), world.transform);
            PlayerController pc = player.GetComponent<PlayerController>();
            pc.spawnPoint = spawn.transform;

            // Enemigo.
            GameObject enemy = InstantiatePrefab("Assets/Prefabs/Enemies/Ssspencer.prefab", new Vector3(23f, 0.1f, 0f), world.transform);
            EnemyAI ai = enemy.GetComponent<EnemyAI>();
            ai.player = player.transform;

            // Manzanas.
            GameObject applesRoot = new GameObject("Apples");
            applesRoot.transform.SetParent(world.transform, false);
            CreateApple(applesRoot.transform, new Vector3(9f, 0.65f, 0f));
            CreateApple(applesRoot.transform, new Vector3(24f, 2.65f, 0f));
            CreateApple(applesRoot.transform, new Vector3(41f, 3.65f, 0f));

            // Escondites.
            GameObject hidesRoot = new GameObject("HideSpots");
            hidesRoot.transform.SetParent(world.transform, false);
            InstantiatePrefab("Assets/Prefabs/Environment/Escondite.prefab", new Vector3(19.5f, 0f, 0f), hidesRoot.transform);
            InstantiatePrefab("Assets/Prefabs/Environment/Escondite.prefab", new Vector3(44.5f, 0f, 0f), hidesRoot.transform);

            // Camara que sigue a Nico.
            CameraFollow2D follow = cam.gameObject.AddComponent<CameraFollow2D>();
            follow.target = player.transform;
            follow.smoothTime = 0.16f;
            follow.offset = new Vector2(0f, 1.8f);
            follow.useBounds = true;
            follow.minX = 9.78f;
            follow.maxX = 50.22f;
            follow.minY = 4.2f;
            follow.maxY = 5.0f;
            follow.pixelSnap = true;
            follow.pixelsPerUnit = PixelArt.HD;

            // HUD, pausa y nivel.
            Canvas canvas = CreateCanvas("LevelCanvas", 10);
            BuildLevelHud(canvas, out UIManager ui, out PauseManager pause);
            pause.gameObject.SetActive(true);

            GameObject lmGo = new GameObject("LevelManager");
            LevelManager lm = lmGo.AddComponent<LevelManager>();
            lm.levelNumber = 1;
            lm.levelDisplayName = "El pequeño bosque";
            lm.applesRequired = 3;
            lm.killY = -12f;
            lm.player = pc;
            lm.enemy = ai;
            lm.ui = ui;
            lm.spawnPoint = spawn.transform;
            shelterZone.level = lm;

            SaveScene(scene, "Level01_ElPequenoBosque");
        }

        static void BuildLevelHud(Canvas canvas, out UIManager ui, out PauseManager pause)
        {
            Transform root = canvas.transform;

            Text levelText = AddText(root, "LevelText", "Nivel 1 — El pequeño bosque", 28, TextAnchor.MiddleLeft, CreamBright);
            Box(levelText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -18f), new Vector2(820f, 38f));

            Text applesText = AddText(root, "ApplesText", "Manzanas: 0/3", 26, TextAnchor.MiddleLeft, Gold);
            Box(applesText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -58f), new Vector2(420f, 34f));

            Text objectiveText = AddText(root, "ObjectiveText", "Objetivo: consigue 3 manzanas y vuelve al refugio", 22, TextAnchor.MiddleLeft, Cream);
            Box(objectiveText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -94f), new Vector2(860f, 32f));

            Sprite heartSprite = S("Assets/Art/Items/Heart.png");
            Image[] hearts = new Image[3];
            for (int i = 0; i < hearts.Length; i++)
            {
                Image heart = AddImage(root, "Heart" + i, heartSprite, Color.white);
                Box(heart.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f),
                    new Vector2(-24f - i * 46f, -20f), new Vector2(36f, 32f));
                heart.preserveAspect = true;
                heart.raycastTarget = false;
                hearts[i] = heart;
            }

            RectTransform msgRoot = NewRect("MessageGroup", root);
            Box(msgRoot, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 120f), new Vector2(920f, 76f));
            CanvasGroup cg = msgRoot.gameObject.AddComponent<CanvasGroup>();
            cg.alpha = 0f;
            cg.interactable = false;
            cg.blocksRaycasts = false;

            Image msgBg = AddImage(msgRoot, "Background", S("Assets/Art/UI/White.png"), new Color(0.08f, 0.06f, 0.04f, 0.78f));
            Stretch(msgBg.rectTransform, 0f, 0f, 0f, 0f);
            msgBg.raycastTarget = false;

            Text msgText = AddText(msgRoot, "Text", "", 26, TextAnchor.MiddleCenter, CreamBright);
            Stretch(msgText.rectTransform, 20f, 8f, 20f, 8f);

            Text hint = AddText(root, "PauseHint", "Esc: pausa", 20, TextAnchor.MiddleRight, Cream);
            Box(hint.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-24f, 18f), new Vector2(240f, 30f));

            AddOutline(levelText);
            AddOutline(applesText);
            AddOutline(objectiveText);
            AddOutline(hint);

            GameObject pauseRoot = CreatePanelRoot(root, "PausePanel");
            Image pauseBox = AddPanelBox(pauseRoot.transform, new Vector2(620f, 460f));
            AddPanelTitle(pauseBox.transform, "Pausa", 160f);
            Button resume = AddButton(pauseBox.transform, "ResumeButton", "Continuar", Center, Center, new Vector2(0f, 50f), new Vector2(360f, 62f), 28);
            Button restart = AddButton(pauseBox.transform, "RestartButton", "Reiniciar nivel", Center, Center, new Vector2(0f, -30f), new Vector2(360f, 62f), 28);
            Button menu = AddButton(pauseBox.transform, "MenuButton", "Menú principal", Center, Center, new Vector2(0f, -110f), new Vector2(360f, 62f), 28);
            pauseRoot.SetActive(false);

            ui = canvas.gameObject.AddComponent<UIManager>();
            ui.levelText = levelText;
            ui.applesText = applesText;
            ui.objectiveText = objectiveText;
            ui.messageText = msgText;
            ui.hearts = hearts;
            ui.messageGroup = cg;

            pause = canvas.gameObject.AddComponent<PauseManager>();
            pause.pausePanel = pauseRoot;
            pause.resumeButton = resume;
            pause.restartButton = restart;
            pause.menuButton = menu;
        }

        // ---------------------------------------------------------------- Level Complete

        static void BuildLevelComplete()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            AddGameSystems();
            CreateCamera(new Color(0.42f, 0.6f, 0.72f), 5.5f, new Vector3(0f, 0f, -10f));
            AddMusicCue("Assets/Audio/Music/VictoryMusic.wav");

            Canvas canvas = CreateCanvas("CompleteCanvas", 10);
            AddFullscreenImage(canvas.transform, "Sky", S("Assets/Art/Backgrounds/Sky.png"), Color.white);
            AddBottomStrip(canvas.transform, "ForestFar", S("Assets/Art/Backgrounds/ForestFar.png"), 240f);
            AddBottomStrip(canvas.transform, "ForestMid", S("Assets/Art/Backgrounds/ForestMid.png"), 220f);

            AddSpriteImage(canvas.transform, "Raranes", Sheet("Assets/Art/Characters/Raranes.png", "Recover"),
                new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(-150f, 24f), new Vector2(128f, 128f));

            Image panel = AddImage(canvas.transform, "Panel", S("Assets/Art/UI/Panel.png"), Color.white);
            Box(panel.rectTransform, Center, Center, Vector2.zero, new Vector2(940f, 540f));
            panel.type = Image.Type.Sliced;

            AddPanelTitle(panel.transform, "¡Nivel completado!", 195f);

            Text info = AddText(panel.transform, "Info", "Nivel 1 completado — El pequeño bosque\nNiveles 2 a 5 en preparación.", 26, TextAnchor.MiddleCenter, Gold);
            Box(info.rectTransform, Center, Center, new Vector2(0f, 120f), new Vector2(800f, 70f));

            Text dialogue = AddText(panel.transform, "Dialogue", "", 27, TextAnchor.UpperLeft, Cream);
            Box(dialogue.rectTransform, Center, Center, new Vector2(0f, -10f), new Vector2(800f, 160f));

            Button next = AddButton(panel.transform, "NextButton", "Siguiente", Center, Center, new Vector2(-190f, -200f), new Vector2(320f, 64f), 28);
            Button menu = AddButton(panel.transform, "MenuButton", "Volver al menú", Center, Center, new Vector2(190f, -200f), new Vector2(320f, 64f), 28);

            LevelCompleteUI ui = canvas.gameObject.AddComponent<LevelCompleteUI>();
            ui.infoText = info;
            ui.dialogueText = dialogue;
            ui.nextButton = next;
            ui.menuButton = menu;
            ui.dialogue = new[]
            {
                "Nico: ¡Raranes! ¡Lo logré! Traje las manzanas.",
                "Raranes: Sabía que volverías...",
                "Raranes come despacio. El color vuelve poco a poco a su piel.",
                "Gracias a Nico, Raranes logró sobrevivir un día más. Pero el bosque todavía guarda muchos secretos..."
            };

            SaveScene(scene, "LevelComplete");
        }

        // ---------------------------------------------------------------- Game Over

        static void BuildGameOver()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            AddGameSystems();
            CreateCamera(new Color(0.14f, 0.12f, 0.14f), 5.5f, new Vector3(0f, 0f, -10f));
            AddMusicCue("Assets/Audio/Music/GameOverMusic.wav");

            Canvas canvas = CreateCanvas("GameOverCanvas", 10);
            Image sky = AddFullscreenImage(canvas.transform, "Sky", S("Assets/Art/Backgrounds/Sky.png"), new Color(0.4f, 0.4f, 0.46f, 1f));
            sky.raycastTarget = false;
            AddBottomStrip(canvas.transform, "ForestFar", S("Assets/Art/Backgrounds/ForestFar.png"), 220f).color = new Color(0.45f, 0.45f, 0.5f, 1f);
            AddBottomStrip(canvas.transform, "ForestMid", S("Assets/Art/Backgrounds/ForestMid.png"), 200f).color = new Color(0.4f, 0.4f, 0.45f, 1f);

            AddSpriteImage(canvas.transform, "Ssspencer", Sheet("Assets/Art/Characters/Ssspencer.png", "Capture"),
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -30f), new Vector2(220f, 165f));

            Image panel = AddImage(canvas.transform, "Panel", S("Assets/Art/UI/Panel.png"), Color.white);
            Box(panel.rectTransform, Center, Center, new Vector2(0f, -70f), new Vector2(860f, 460f));
            panel.type = Image.Type.Sliced;

            AddPanelTitle(panel.transform, "Fin de la partida", 155f, Danger);

            Text info = AddText(panel.transform, "Info", "", 28, TextAnchor.MiddleCenter, Cream);
            Box(info.rectTransform, Center, Center, new Vector2(0f, 40f), new Vector2(740f, 150f));

            Button restart = AddButton(panel.transform, "RestartButton", "Reintentar", Center, Center, new Vector2(-180f, -140f), new Vector2(320f, 64f), 28);
            Button menu = AddButton(panel.transform, "MenuButton", "Menú principal", Center, Center, new Vector2(180f, -140f), new Vector2(320f, 64f), 28);

            GameOverUI ui = canvas.gameObject.AddComponent<GameOverUI>();
            ui.infoText = info;
            ui.restartButton = restart;
            ui.menuButton = menu;

            SaveScene(scene, "GameOver");
        }

        // ---------------------------------------------------------------- Helpers: escena

        static void SaveScene(Scene scene, string name)
        {
            string path = $"{ScenesDir}/{name}.unity";
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene, path))
                Debug.LogError($"RARANES: no se pudo guardar la escena {path}.");
            else
                Debug.Log($"RARANES: escena guardada {path}.");
        }

        static void AddGameSystems()
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Core/GameSystems.prefab");
            if (prefab == null)
            {
                Debug.LogError("RARANES: falta GameSystems.prefab.");
                return;
            }
            PrefabUtility.InstantiatePrefab(prefab);
        }

        static MusicCue AddMusicCue(string clipPath, bool stop = false)
        {
            GameObject go = new GameObject("MusicCue");
            MusicCue cue = go.AddComponent<MusicCue>();
            cue.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(clipPath);
            cue.stopMusic = stop;
            return cue;
        }

        static Camera CreateCamera(Color background, float orthoSize, Vector3 position)
        {
            GameObject go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            Camera cam = go.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = orthoSize;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = background;
            cam.transform.position = position;
            go.AddComponent<AudioListener>();
            return cam;
        }

        // ---------------------------------------------------------------- Helpers: mundo

        static void CreateParallax(Transform parent, string name, string spritePath, Vector3 position,
            string sortingLayer, int order, float factorX, float factorY, Vector3 scale)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = position;
            go.transform.localScale = scale;

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = S(spritePath);
            sr.sortingLayerName = sortingLayer;
            sr.sortingOrder = order;

            ParallaxLayer p = go.AddComponent<ParallaxLayer>();
            p.factor = factorX;
            p.verticalFactor = factorY;
        }

        static void CreateGround(Transform parent, float centerX, float topY, float width, float height, string name)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.layer = RaranesBuilder.GroundLayer;
            go.transform.position = new Vector3(centerX, topY - height * 0.5f, 0f);

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = S("Assets/Art/Environment/GroundTile.png");
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.tileMode = SpriteTileMode.Continuous;
            sr.size = new Vector2(width, height);
            sr.sortingLayerName = RaranesBuilder.SortingWorld;
            sr.sortingOrder = 0;

            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(width, height);
        }

        static void CreatePlatform(Transform parent, float centerX, float topY, float width, string name)
        {
            const float thickness = 0.5f;

            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.layer = RaranesBuilder.GroundLayer;
            go.transform.position = new Vector3(centerX, topY - thickness * 0.5f, 0f);

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = S("Assets/Art/Environment/PlatformTile.png");
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.tileMode = SpriteTileMode.Continuous;
            sr.size = new Vector2(width, thickness);
            sr.sortingLayerName = RaranesBuilder.SortingPlatforms;
            sr.sortingOrder = 0;

            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(width, thickness);
        }

        static void CreateWall(Transform parent, float x, float centerY, float width, float height)
        {
            GameObject go = new GameObject("Wall");
            go.transform.SetParent(parent, false);
            go.layer = RaranesBuilder.GroundLayer;
            go.transform.position = new Vector3(x, centerY, 0f);

            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(width, height);
        }

        static void CreateDecor(Transform parent, string name, string spritePath, Vector3 position,
            string sortingLayer, int order, float scale)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = position;
            go.transform.localScale = Vector3.one * scale;

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = S(spritePath);
            sr.sortingLayerName = sortingLayer;
            sr.sortingOrder = order;
        }

        static AppleCollectible CreateApple(Transform parent, Vector3 position)
        {
            GameObject go = InstantiatePrefab("Assets/Prefabs/Items/Manzana.prefab", position, parent);
            return go.GetComponent<AppleCollectible>();
        }

        static GameObject InstantiatePrefab(string path, Vector3 position, Transform parent)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
            {
                Debug.LogError($"RARANES: falta el prefab {path}.");
                return new GameObject("MissingPrefab");
            }

            GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            go.transform.position = position;
            return go;
        }

        // ---------------------------------------------------------------- Helpers: UI

        static readonly Vector2 Center = new Vector2(0.5f, 0.5f);

        static Canvas CreateCanvas(string name, int order)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            Canvas canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingLayerName = RaranesBuilder.SortingForeground;
            canvas.sortingOrder = 100 + order;

            CanvasScaler scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            go.AddComponent<GraphicRaycaster>();
            EnsureEventSystem();
            return canvas;
        }

        static void EnsureEventSystem()
        {
            if (UnityEngine.Object.FindFirstObjectByType<EventSystem>() != null) return;

            GameObject go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
            go.AddComponent<StandaloneInputModule>();
        }

        static RectTransform NewRect(string name, Transform parent)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        static RectTransform Stretch(RectTransform rt, float left, float bottom, float right, float top)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
            return rt;
        }

        static RectTransform Box(RectTransform rt, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
        {
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = pivot;
            rt.anchoredPosition = position;
            rt.sizeDelta = size;
            return rt;
        }

        static Image AddImage(Transform parent, string name, Sprite sprite, Color color)
        {
            RectTransform rt = NewRect(name, parent);
            Image img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            if (sprite != null && sprite.border.sqrMagnitude > 0f) img.type = Image.Type.Sliced;
            return img;
        }

        static Image AddFullscreenImage(Transform parent, string name, Sprite sprite, Color color)
        {
            Image img = AddImage(parent, name, sprite, color);
            Stretch(img.rectTransform, 0f, 0f, 0f, 0f);
            img.preserveAspect = false;
            img.raycastTarget = false;
            return img;
        }

        static Image AddBottomStrip(Transform parent, string name, Sprite sprite, float height)
        {
            Image img = AddImage(parent, name, sprite, Color.white);
            Box(img.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(1280f, height));
            img.preserveAspect = false;
            img.raycastTarget = false;
            return img;
        }

        static Image AddSpriteImage(Transform parent, string name, Sprite sprite, Vector2 anchor, Vector2 pivot,
            Vector2 position, Vector2 size)
        {
            Image img = AddImage(parent, name, sprite, Color.white);
            Box(img.rectTransform, anchor, pivot, position, size);
            img.preserveAspect = true;
            img.raycastTarget = false;
            return img;
        }

        static Text AddText(Transform parent, string name, string content, int fontSize, TextAnchor alignment, Color color)
        {
            RectTransform rt = NewRect(name, parent);
            Text text = rt.gameObject.AddComponent<Text>();
            text.font = AssetFactory.UIFont;
            text.text = content;
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = color;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            text.supportRichText = true;
            return text;
        }

        static void AddOutline(Text text)
        {
            if (text == null) return;

            Outline outline = text.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0.12f, 0.08f, 0.05f, 0.92f);
            outline.effectDistance = new Vector2(1.5f, -1.5f);
            outline.useGraphicAlpha = true;
        }

        static Button AddButton(Transform parent, string name, string label, Vector2 anchor, Vector2 pivot,
            Vector2 position, Vector2 size, int fontSize)
        {
            Image img = AddImage(parent, name, S("Assets/Art/UI/Button.png"), Color.white);
            Box(img.rectTransform, anchor, pivot, position, size);
            img.type = Image.Type.Sliced;

            Button button = img.gameObject.AddComponent<Button>();
            button.targetGraphic = img;

            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1f, 0.94f, 0.82f, 1f);
            colors.pressedColor = new Color(0.85f, 0.78f, 0.66f, 1f);
            colors.selectedColor = Color.white;
            button.colors = colors;

            Text text = AddText(img.transform, "Label", label, fontSize, TextAnchor.MiddleCenter, CreamBright);
            Stretch(text.rectTransform, 10f, 4f, 10f, 4f);
            return button;
        }

        static GameObject CreatePanelRoot(Transform parent, string name)
        {
            RectTransform root = NewRect(name, parent);
            Stretch(root, 0f, 0f, 0f, 0f);

            Image overlay = AddImage(root, "Overlay", S("Assets/Art/UI/White.png"), new Color(0f, 0f, 0f, 0.62f));
            Stretch(overlay.rectTransform, 0f, 0f, 0f, 0f);
            overlay.raycastTarget = true;

            return root.gameObject;
        }

        static Image AddPanelBox(Transform parent, Vector2 size)
        {
            Image img = AddImage(parent, "Panel", S("Assets/Art/UI/Panel.png"), Color.white);
            Box(img.rectTransform, Center, Center, Vector2.zero, size);
            img.type = Image.Type.Sliced;
            return img;
        }

        static void AddPanelTitle(Transform parent, string title, float y)
        {
            AddPanelTitle(parent, title, y, CreamBright);
        }

        static void AddPanelTitle(Transform parent, string title, float y, Color color)
        {
            Text text = AddText(parent, "Title", title, 48, TextAnchor.MiddleCenter, color);
            Box(text.rectTransform, Center, Center, new Vector2(0f, y), new Vector2(760f, 62f));
            text.fontStyle = FontStyle.Bold;
        }

        static void AddOptionRow(Transform parent, string label, float y, out Slider slider, out Text value)
        {
            Text lbl = AddText(parent, label + "Label", label, 28, TextAnchor.MiddleRight, Cream);
            Box(lbl.rectTransform, Center, new Vector2(1f, 0.5f), new Vector2(-120f, y), new Vector2(250f, 42f));

            slider = AddSlider(parent, label + "Slider", new Vector2(95f, y));

            value = AddText(parent, label + "Value", "100%", 26, TextAnchor.MiddleLeft, Gold);
            Box(value.rectTransform, Center, new Vector2(0f, 0.5f), new Vector2(330f, y), new Vector2(90f, 42f));
        }

        static Slider AddSlider(Transform parent, string name, Vector2 position)
        {
            RectTransform root = NewRect(name, parent);
            Box(root, Center, Center, position, new Vector2(420f, 30f));

            Slider slider = root.gameObject.AddComponent<Slider>();

            Image background = AddImage(root, "Background", S("Assets/Art/UI/White.png"), new Color(0.15f, 0.1f, 0.07f, 0.95f));
            Stretch(background.rectTransform, 0f, 7f, 0f, 7f);

            RectTransform fillArea = NewRect("Fill Area", root);
            Stretch(fillArea, 8f, 11f, 8f, 11f);

            Image fill = AddImage(fillArea, "Fill", S("Assets/Art/UI/White.png"), Gold);
            Stretch(fill.rectTransform, 0f, 0f, 0f, 0f);

            RectTransform handleArea = NewRect("Handle Slide Area", root);
            Stretch(handleArea, 8f, 0f, 8f, 0f);

            Image handle = AddImage(handleArea, "Handle", S("Assets/Art/UI/White.png"), CreamBright);
            handle.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            handle.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            handle.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            handle.rectTransform.anchoredPosition = Vector2.zero;
            handle.rectTransform.sizeDelta = new Vector2(22f, 32f);

            slider.fillRect = fill.rectTransform;
            slider.handleRect = handle.rectTransform;
            slider.targetGraphic = handle;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 1f;
            return slider;
        }

        // ---------------------------------------------------------------- Helpers: assets

        static Sprite S(string path) => AssetDatabase.LoadAssetAtPath<Sprite>(path);

        static Dictionary<string, Sprite> LoadSheet(string path)
        {
            Dictionary<string, Sprite> dict = new Dictionary<string, Sprite>();
            foreach (UnityEngine.Object o in AssetDatabase.LoadAllAssetsAtPath(path))
            {
                Sprite sprite = o as Sprite;
                if (sprite != null) dict[sprite.name] = sprite;
            }
            return dict;
        }

        static Sprite Sheet(string path, string spriteName)
        {
            Dictionary<string, Sprite> dict = LoadSheet(path);
            if (dict.TryGetValue(spriteName, out Sprite sprite)) return sprite;

            Debug.LogError($"RARANES: falta el sprite '{spriteName}' en {path}.");
            return null;
        }
    }
}
