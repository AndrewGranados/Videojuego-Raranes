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
    public static partial class SceneFactory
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
            BuildLevel02();
            BuildLevel03();
            BuildLevel04();
            BuildLevel05();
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

            AddSpriteImage(canvas.transform, "Nico", AssetFactory.Char("Nico", "nico_run_0"),
                new Vector2(0f, 0f), new Vector2(0.5f, 0f), new Vector2(180f, 24f), new Vector2(160f, 190f));
            AddSpriteImage(canvas.transform, "Raranes", AssetFactory.Char("Raranes", "raranes_sick_0"),
                new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(-180f, 22f), new Vector2(180f, 190f));

            Text title = AddText(canvas.transform, "Title", "Raranes", 104, TextAnchor.MiddleCenter, CreamBright);
            Box(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -64f), new Vector2(900f, 120f));
            title.fontStyle = FontStyle.Bold;
            AddOutline(title);

            Text subtitle = AddText(canvas.transform, "Subtitle", "El último bocado", 40, TextAnchor.MiddleCenter, Gold);
            Box(subtitle.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -172f), new Vector2(900f, 56f));
            AddOutline(subtitle);

            Button cont = AddButton(canvas.transform, "ContinueButton", "Continuar: Día 2", Center, Center, new Vector2(0f, 112f), new Vector2(380f, 56f), 30);
            Button play = AddButton(canvas.transform, "PlayButton", "Jugar", Center, Center, new Vector2(0f, 44f), new Vector2(380f, 56f), 32);
            Button levelSelect = AddButton(canvas.transform, "LevelSelectButton", "Elegir nivel", Center, Center, new Vector2(0f, -24f), new Vector2(380f, 56f), 30);
            Button instructions = AddButton(canvas.transform, "InstructionsButton", "Instrucciones", Center, Center, new Vector2(0f, -92f), new Vector2(380f, 56f), 30);
            Button options = AddButton(canvas.transform, "OptionsButton", "Opciones", Center, Center, new Vector2(0f, -160f), new Vector2(380f, 56f), 30);
            Button credits = AddButton(canvas.transform, "CreditsButton", "Créditos", Center, Center, new Vector2(0f, -228f), new Vector2(380f, 56f), 30);
            Button quit = AddButton(canvas.transform, "QuitButton", "Salir", Center, Center, new Vector2(0f, -296f), new Vector2(380f, 56f), 30);

            // ---- Level select panel (un nivel sin escena aparece como "próximamente")
            GameObject lvlRoot = CreatePanelRoot(canvas.transform, "LevelSelectPanel");
            Image lvlBox = AddPanelBox(lvlRoot.transform, new Vector2(980f, 600f));
            AddPanelTitle(lvlBox.transform, "Elegir nivel", 230f);
            Vector2[] lvlPos = { new Vector2(-310f, 95f), new Vector2(0f, 95f), new Vector2(310f, 95f), new Vector2(-155f, -50f), new Vector2(155f, -50f) };
            Button[] lvlButtons = new Button[5];
            for (int i = 0; i < 5; i++)
            {
                lvlButtons[i] = AddButton(lvlBox.transform, $"Nivel{i + 1}Button", $"Día {i + 1}", Center, Center, lvlPos[i], new Vector2(290f, 118f), 30);
                var lbl = lvlButtons[i].GetComponentInChildren<Text>();
                lbl.supportRichText = true;
                lbl.lineSpacing = 0.9f;
            }
            Button closeLvl = AddButton(lvlBox.transform, "Close", "Cerrar", Center, Center, new Vector2(0f, -220f), new Vector2(280f, 60f), 28);

            // ---- Instructions panel
            GameObject instrRoot = CreatePanelRoot(canvas.transform, "InstructionsPanel");
            Image instrBox = AddPanelBox(instrRoot.transform, new Vector2(840f, 540f));
            AddPanelTitle(instrBox.transform, "Cómo jugar", 205f);
            Text instrBody = AddText(instrBox.transform, "Body",
                "Muévete: WASD o flechas (8 direcciones)\n" +
                "Brinca: Espacio (troncos, piedras y huecos)\n" +
                "Entrar / interactuar: E      Pausa: Esc\n\n" +
                "Explora el bosque en cualquier dirección: 3 manzanas\n" +
                "y vuelve al refugio. La flecha de arriba te guía.\n" +
                "Escóndete en los arbustos si Ssspencer te ve.",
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
                "Equipo: Alberto Yael Zongua Hernández, Aleks Andrew García Granados,\n" +
                "Diego López Espinoza\n" +
                "Personajes ilustrados, mundo abierto, música y efectos: hechos para este proyecto\n" +
                "Motor: Unity 2D\n\n" +
                "Los 5 niveles jugables",
                26, TextAnchor.UpperCenter, Cream);
            Box(credBody.rectTransform, Center, Center, new Vector2(0f, 20f), new Vector2(720f, 290f));
            Button closeCred = AddButton(credBox.transform, "Close", "Cerrar", Center, Center, new Vector2(0f, -195f), new Vector2(280f, 60f), 28);

            instrRoot.SetActive(false);
            optsRoot.SetActive(false);
            credRoot.SetActive(false);
            lvlRoot.SetActive(false);

            MainMenuUI ui = canvas.gameObject.AddComponent<MainMenuUI>();
            ui.playButton = play;
            ui.continueButton = cont;
            ui.instructionsButton = instructions;
            ui.optionsButton = options;
            ui.creditsButton = credits;
            ui.quitButton = quit;
            ui.levelSelectButton = levelSelect;
            ui.levelSelectPanel = lvlRoot;
            ui.closeLevelSelectButton = closeLvl;
            ui.levelButtons = lvlButtons;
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

            Sprite nico = AssetFactory.Char("Nico", "nico_run_0");
            Sprite raranes = AssetFactory.Char("Raranes", "raranes_sick_1");
            Sprite snake = AssetFactory.Char("Ssspencer", "snake_patrol_0");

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
                "Muévete: WASD o flechas   ·   Brinca: Espacio   ·   Entrar: E   ·   Pausa: Esc\n\n" +
                "El refugio está al centro del bosque. Ve a donde quieras:\n" +
                "el prado al oeste, las copas de los árboles al norte\n" +
                "y el árbol de Ssspencer al este. Hay una manzana en cada lugar.\n" +
                "La flecha de arriba señala la más cercana; con 3/3, el refugio.\n\n" +
                "Tienes 3 vidas. Pierdes una si Ssspencer te atrapa o si caes\n" +
                "de las copas; tus manzanas se quedan contigo. Sin vidas, se reinicia.\n" +
                "Dicen que cerca del refugio hay una madriguera secreta...",
                23, TextAnchor.UpperLeft, Cream);
            Box(body.rectTransform, Center, Center, new Vector2(0f, 30f), new Vector2(840f, 350f));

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
            // Vista superior, mundo abierto: ver SceneFactory.Level01.cs
            BuildLevel01TopDown();
        }

        static void BuildLevelHud(Canvas canvas, out UIManager ui, out PauseManager pause)
        {
            Transform root = canvas.transform;

            // Luz del día (mañana → tarde dorada al juntar manzanas)
            Image tint = AddImage(root, "LuzDelDia", S("Assets/Art/UI/White.png"), new Color(1f, 0.95f, 0.75f, 0f));
            Stretch(tint.rectTransform, 0f, 0f, 0f, 0f);
            tint.raycastTarget = false;
            canvas.gameObject.AddComponent<DayTint>().overlay = tint;

            Text levelText = AddText(root, "LevelText", "Nivel 1 — El pequeño bosque", 28, TextAnchor.MiddleLeft, CreamBright);
            Box(levelText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -18f), new Vector2(820f, 38f));

            Text applesText = AddText(root, "ApplesText", "Manzanas: 0/3", 26, TextAnchor.MiddleLeft, Gold);
            Box(applesText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -58f), new Vector2(420f, 34f));

            Text objectiveText = AddText(root, "ObjectiveText", "Objetivo: consigue 3 manzanas y vuelve al refugio", 22, TextAnchor.MiddleLeft, Cream);
            Box(objectiveText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -94f), new Vector2(860f, 32f));

            Sprite heartSprite = S("Assets/Art/Items/Heart.png");
            Image[] hearts = new Image[4]; // el 4.º es el corazón extra de la madriguera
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

            Text hint = AddText(root, "PauseHint", "WASD: moverse  ·  Espacio: brincar  ·  E: entrar  ·  Esc: pausa", 18, TextAnchor.MiddleRight, Cream);
            Box(hint.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-24f, 18f), new Vector2(760f, 30f));

            // Aviso de acción (por ejemplo "E: entrar a la madriguera")
            Text prompt = AddText(root, "Prompt", "", 26, TextAnchor.MiddleCenter, CreamBright);
            Box(prompt.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 210f), new Vector2(700f, 40f));
            prompt.fontStyle = FontStyle.Bold;
            AddOutline(prompt);
            prompt.enabled = false;

            // Flecha guía (manzana más cercana / refugio)
            RectTransform arrowRoot = NewRect("ObjectiveArrow", root);
            Box(arrowRoot, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -14f), new Vector2(220f, 110f));
            CanvasGroup arrowGroup = arrowRoot.gameObject.AddComponent<CanvasGroup>();
            arrowGroup.interactable = false; arrowGroup.blocksRaycasts = false;
            Image arrowImg = AddImage(arrowRoot, "Arrow", S("Assets/Art/TopDown/ui_arrow.png"), Color.white);
            Box(arrowImg.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0f, -34f), new Vector2(56f, 56f));
            arrowImg.raycastTarget = false;
            Text arrowLabel = AddText(arrowRoot, "Label", "Manzana", 20, TextAnchor.MiddleCenter, CreamBright);
            Box(arrowLabel.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -66f), new Vector2(220f, 30f));
            AddOutline(arrowLabel);
            ObjectiveArrow oa = arrowRoot.gameObject.AddComponent<ObjectiveArrow>();
            oa.arrow = arrowImg.rectTransform;
            oa.label = arrowLabel;
            oa.group = arrowGroup;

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
            ui.promptText = prompt;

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
            // Atardecer: Nico volvió antes de que anocheciera
            AddFullscreenImage(canvas.transform, "Sky", S("Assets/Art/Backgrounds/Sky.png"), new Color(1f, 0.78f, 0.62f, 1f));
            AddBottomStrip(canvas.transform, "ForestFar", S("Assets/Art/Backgrounds/ForestFar.png"), 240f).color = new Color(0.85f, 0.7f, 0.62f, 1f);
            AddBottomStrip(canvas.transform, "ForestMid", S("Assets/Art/Backgrounds/ForestMid.png"), 220f).color = new Color(0.8f, 0.66f, 0.58f, 1f);

            AddSpriteImage(canvas.transform, "Raranes", AssetFactory.Char("Raranes", "raranes_recover_1"),
                new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(-130f, 18f), new Vector2(200f, 210f));
            AddSpriteImage(canvas.transform, "Nico", AssetFactory.Char("Nico", "nico_interact_1"),
                new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(-300f, 18f), new Vector2(150f, 170f));

            Image panel = AddImage(canvas.transform, "Panel", S("Assets/Art/UI/Panel.png"), Color.white);
            Box(panel.rectTransform, Center, Center, new Vector2(-90f, 20f), new Vector2(920f, 600f));
            panel.type = Image.Type.Sliced;

            AddPanelTitle(panel.transform, "¡Nivel completado!", 240f);

            Text info = AddText(panel.transform, "Info", "Día 1 superado — Nivel 1: El pequeño bosque", 24, TextAnchor.MiddleCenter, Gold);
            Box(info.rectTransform, Center, Center, new Vector2(0f, 190f), new Vector2(820f, 36f));

            // Mapa del viaje: los 5 niveles
            string[] names = { "Pequeño\nbosque", "Bosque\nprofundo", "Pantano", "Territorio de\nSsspencer", "La gran\nmanzana" };
            Image[] nodes = new Image[5];
            Text[] labels = new Text[5];
            for (int i = 0; i < 5; i++)
            {
                float x = -320f + i * 160f;
                if (i < 4)
                {
                    Image link = AddImage(panel.transform, "Camino" + i, S("Assets/Art/UI/White.png"), new Color(0.35f, 0.26f, 0.2f, 1f));
                    Box(link.rectTransform, Center, new Vector2(0f, 0.5f), new Vector2(x + 18f, 120f), new Vector2(124f, 6f));
                    link.raycastTarget = false;
                }
                Image node = AddImage(panel.transform, "Nivel" + (i + 1), S("Assets/Art/UI/White.png"), Color.white);
                Box(node.rectTransform, Center, Center, new Vector2(x, 120f), new Vector2(36f, 36f));
                node.raycastTarget = false;
                Text num = AddText(node.transform, "Num", (i + 1).ToString(), 22, TextAnchor.MiddleCenter, new Color(0.2f, 0.14f, 0.1f));
                Stretch(num.rectTransform, 0f, 0f, 0f, 0f);
                Text lbl = AddText(panel.transform, "Etiqueta" + (i + 1), names[i], 17, TextAnchor.UpperCenter, Cream);
                Box(lbl.rectTransform, Center, Center, new Vector2(x, 70f), new Vector2(150f, 48f));
                nodes[i] = node; labels[i] = lbl;
            }

            Image portrait = AddImage(panel.transform, "Portrait", AssetFactory.Char("Nico", "nico_run_0"), Color.white);
            Box(portrait.rectTransform, Center, Center, new Vector2(-340f, -60f), new Vector2(120f, 130f));
            portrait.preserveAspect = true; portrait.raycastTarget = false;

            Text speaker = AddText(panel.transform, "Speaker", "", 28, TextAnchor.MiddleLeft, Gold);
            Box(speaker.rectTransform, Center, new Vector2(0f, 0.5f), new Vector2(-260f, 10f), new Vector2(600f, 36f));
            speaker.fontStyle = FontStyle.Bold;

            Text dialogue = AddText(panel.transform, "Dialogue", "", 25, TextAnchor.UpperLeft, Cream);
            Box(dialogue.rectTransform, Center, new Vector2(0f, 1f), new Vector2(-260f, -12f), new Vector2(640f, 150f));

            Button next = AddButton(panel.transform, "NextButton", "Siguiente", Center, Center, new Vector2(-180f, -238f), new Vector2(320f, 62f), 28);
            Button menu = AddButton(panel.transform, "MenuButton", "Volver al menú", Center, Center, new Vector2(180f, -238f), new Vector2(320f, 62f), 28);

            LevelCompleteUI ui = canvas.gameObject.AddComponent<LevelCompleteUI>();
            ui.infoText = info;
            Transform titleTr = panel.transform.Find("Title");
            if (titleTr != null) ui.titleText = titleTr.GetComponent<Text>();
            ui.dialogueText = dialogue;
            ui.speakerText = speaker;
            ui.portrait = portrait;
            ui.nicoPortrait = AssetFactory.Char("Nico", "nico_run_0");
            ui.raranesPortrait = AssetFactory.Char("Raranes", "raranes_recover_0");
            ui.nextButton = next;
            ui.nextButtonLabel = next.GetComponentInChildren<Text>();
            ui.menuButton = menu;
            ui.levelNodes = nodes;
            ui.levelLabels = labels;
            ui.completedLevel = 1;
            ui.completedName = "El pequeño bosque";
            ui.nextName = "El bosque profundo";
            ui.endings = new[]
            {
                new LevelEnding { level = 1, levelName = "El pequeño bosque", nextName = "El bosque profundo", dialogue = Level1Ending },
                new LevelEnding { level = 2, levelName = "El bosque profundo", nextName = "El pantano", dialogue = Level2Ending },
                new LevelEnding { level = 3, levelName = "El pantano", nextName = "El territorio de Ssspencer", dialogue = Level3Ending },
                new LevelEnding { level = 4, levelName = "El territorio de Ssspencer", nextName = "La gran manzana", dialogue = Level4Ending },
                new LevelEnding { level = 5, levelName = "La gran manzana", nextName = "", dialogue = Level5Ending,
                                  title = "¡Raranes se salvó!", lastButton = "Fin" },
            };
            ui.dialogue = Level1Ending;

            SaveScene(scene, "LevelComplete");
        }

        static readonly string[] Level5Ending =
        {
            "Nico: ¡Raranes! ¡Lo logré!",
            "Raranes: Sabía que volverías...",
            "Nico le entrega la Gran Manzana. Brilla como el oro en la oscuridad de la madriguera.",
            "Raranes la come despacio... y, poco a poco, recupera todas sus fuerzas.",
            "Raranes: Nico... gracias. Ya no me duele nada.",
            "Nico: Entonces esta noche nadie sale. Ahora sí, a descansar.",
            "Los dos se acurrucan en el refugio. Afuera, Ssspencer se aleja entre las zarzas.",
            "Gracias a Nico, Raranes logró sobrevivir y recuperar sus fuerzas. Sin embargo, el bosque todavía guarda muchos secretos..."
        };

        static readonly string[] Level4Ending =
        {
            "Nico: ¡Raranes! ¡Ocho manzanas... del territorio de Ssspencer!",
            "Raranes: ¿Entraste a su territorio? Nico... eres muy valiente. Y un poquito loco.",
            "Raranes come despacio. Por primera vez en muchos días, se pone de pie.",
            "Nico: Desde lo alto de su guarida vi un árbol enorme que brilla como el oro. ¡La Gran Manzana!",
            "Raranes: La Gran Manzana... Dicen que una sola de sus manzanas devuelve todas las fuerzas.",
            "Raranes: Pero crece al final del territorio. Ssspencer jamás te dejará llegar tan fácil.",
            "Nico: Ya sé cómo se mueve: lo estuve observando todo el día. Mañana iré por ella.",
            "Esa noche Nico casi no duerme. Mañana empieza el Día 5: la Gran Manzana."
        };

        static readonly string[] Level3Ending =
        {
            "Nico: ¡Raranes! ¡Seis manzanas del pantano! Y no me caí al agua... casi nunca.",
            "Raranes: Hueles a lodo y a niebla, Nico. Gracias...",
            "Raranes come despacio. Hoy logra dar unos pasos dentro del refugio.",
            "Nico: En la orilla norte encontré huellas de víbora y pieles mudadas. Eran de Ssspencer.",
            "Nico: Las huellas iban hacia su territorio. Y allá están las mejores manzanas que quedan.",
            "Raranes: ¿Su territorio? Nico, ahí Ssspencer es más rápido... y vigila cada paso.",
            "Nico: El camino a las mejores manzanas pasa junto a su guarida. No hay otro.",
            "Esa noche Nico estudia las huellas que dibujó en la tierra. Mañana empieza el Día 4: el territorio de Ssspencer."
        };

        static readonly string[] Level2Ending =
        {
            "Nico: ¡Raranes! ¡Cinco manzanas del bosque profundo!",
            "Raranes: Nico... trepaste hasta las ramas más altas, ¿verdad? Hueles a hojas y a lluvia.",
            "Raranes come despacio. Esta vez logra sentarse sola.",
            "Raranes: Ya me siento más fuerte... pero todavía no puedo salir a buscar comida.",
            "Nico: Desde la copa más alta vi un pantano, lejos, entre la niebla. En la orilla hay manzanos.",
            "Raranes: El pantano... el agua es traicionera y el lodo te hace lento. Y Ssspencer cada día sale de más lugares.",
            "Nico: Tendré cuidado. Mañana iré al pantano.",
            "Esa noche, en la madriguera, Nico sueña con nenúfares y niebla. Mañana empieza el Día 3: el pantano."
        };

        static readonly string[] Level1Ending =
        {
                "Nico: ¡Raranes! ¡Lo logré! Traje las manzanas.",
                "Raranes: Sabía que volverías...",
                "Raranes come despacio. El color vuelve poco a poco a su piel.",
                "Raranes: Me siento un poco mejor... pero todavía estoy débil.",
                "Nico: Entonces mañana saldré otra vez.",
                "Raranes: Cerca del refugio ya casi no quedan manzanas. Tendrás que ir al bosque profundo, más allá de las copas.",
                "Nico: Allá Ssspencer se mueve más rápido... Pero en las copas aprendí a brincar mejor. ¡Creo que ya puedo dar un doble brinco!",
                "Raranes: Ten cuidado, Nico. Esa víbora ya conoce tu olor.",
                "Esa noche los dos descansan en el refugio. Mañana empieza el Día 2: el bosque profundo."
        };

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

            AddSpriteImage(canvas.transform, "Ssspencer", AssetFactory.Char("Ssspencer", "snake_attack_1"),
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -20f), new Vector2(240f, 190f));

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
