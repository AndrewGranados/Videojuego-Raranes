using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Raranes
{
    /// <summary>Menu principal con paneles de instrucciones, opciones y creditos.</summary>
    public class MainMenuUI : MonoBehaviour
    {
        [Header("Botones")]
        public Button playButton;
        [Tooltip("Aparece cuando ya se desbloqueó el Día 2 o más")]
        public Button continueButton;
        public Button instructionsButton;
        public Button optionsButton;
        public Button creditsButton;
        public Button quitButton;

        [Header("Paneles")]
        public GameObject instructionsPanel;
        public GameObject optionsPanel;
        public GameObject creditsPanel;
        public Button closeInstructionsButton;
        public Button closeOptionsButton;
        public Button closeCreditsButton;

        [Header("Selector de niveles")]
        public Button levelSelectButton;
        public GameObject levelSelectPanel;
        public Button closeLevelSelectButton;
        [Tooltip("Un botón por nivel: el 0 es el Nivel 1")]
        public Button[] levelButtons;
        public string[] levelNames = { "El pequeño bosque", "El bosque profundo", "El pantano", "El territorio de Ssspencer", "La gran manzana" };
        [Tooltip("Si está activo, solo se pueden elegir los niveles ya desbloqueados. Apagado: todos los que existen (para probar y presentar).")]
        public bool onlyUnlockedLevels = false;

        [Header("Opciones")]
        public Slider masterSlider;
        public Slider musicSlider;
        public Slider sfxSlider;
        public Text masterValueText;
        public Text musicValueText;
        public Text sfxValueText;

        void Start()
        {
            Wire(playButton, Play);
            Wire(continueButton, Continue);
            SetupContinue();
            Wire(instructionsButton, ShowInstructions);
            Wire(optionsButton, ShowOptions);
            Wire(creditsButton, ShowCredits);
            Wire(quitButton, QuitGame);
            Wire(levelSelectButton, ShowLevelSelect);
            Wire(closeLevelSelectButton, HidePanels);
            SetupLevelButtons();
            Wire(closeInstructionsButton, HidePanels);
            Wire(closeOptionsButton, HidePanels);
            Wire(closeCreditsButton, HidePanels);

            HidePanels();
            InitOptions();
        }

        static void Wire(Button b, UnityAction action)
        {
            if (b != null) b.onClick.AddListener(action);
        }

        void InitOptions()
        {
            AudioManager am = AudioManager.Instance;
            if (am == null) return;

            if (masterSlider != null)
            {
                masterSlider.SetValueWithoutNotify(am.MasterVolume);
                masterSlider.onValueChanged.AddListener(v => { am.SetMasterVolume(v); UpdateLabels(); });
            }

            if (musicSlider != null)
            {
                musicSlider.SetValueWithoutNotify(am.MusicVolume);
                musicSlider.onValueChanged.AddListener(v => { am.SetMusicVolume(v); UpdateLabels(); });
            }

            if (sfxSlider != null)
            {
                sfxSlider.SetValueWithoutNotify(am.SfxVolume);
                sfxSlider.onValueChanged.AddListener(v => { am.SetSfxVolume(v); UpdateLabels(); });
            }

            UpdateLabels();
        }

        void UpdateLabels()
        {
            AudioManager am = AudioManager.Instance;
            if (am == null) return;

            if (masterValueText != null) masterValueText.text = $"{Mathf.RoundToInt(am.MasterVolume * 100f)}%";
            if (musicValueText != null) musicValueText.text = $"{Mathf.RoundToInt(am.MusicVolume * 100f)}%";
            if (sfxValueText != null) sfxValueText.text = $"{Mathf.RoundToInt(am.SfxVolume * 100f)}%";
        }

        void SetupContinue()
        {
            if (continueButton == null) return;
            var gm = GameManager.Instance;
            int lvl = gm != null ? gm.FurthestAvailableLevel() : 1;
            bool show = lvl >= 2;
            continueButton.gameObject.SetActive(show);
            var label = continueButton.GetComponentInChildren<Text>();
            if (show && label != null) label.text = $"Continuar: Día {lvl}";
        }

        void SetupLevelButtons()
        {
            if (levelButtons == null) return;
            var gm = GameManager.Instance;
            for (int i = 0; i < levelButtons.Length; i++)
            {
                Button b = levelButtons[i];
                if (b == null) continue;
                int level = i + 1;
                string scene = gm != null && i < gm.levelScenes.Length ? gm.levelScenes[i] : null;
                bool exists = !string.IsNullOrEmpty(scene) && Application.CanStreamedLevelBeLoaded(scene);
                bool unlocked = !onlyUnlockedLevels || (gm != null && level <= gm.HighestLevelUnlocked);
                b.interactable = exists && unlocked;

                string name = levelNames != null && i < levelNames.Length ? levelNames[i] : "";
                var label = b.GetComponentInChildren<Text>();
                if (label != null)
                    label.text = !exists ? $"Día {level}\n<size=20>{name} · próximamente</size>"
                               : !unlocked ? $"Día {level}\n<size=20>{name} · bloqueado</size>"
                               : $"Día {level}\n<size=20>{name}</size>";

                b.onClick.AddListener(() =>
                {
                    AudioManager.Instance?.PlayClick();
                    if (GameManager.Instance != null && scene != null) GameManager.Instance.StartAtLevel(scene);
                });
            }
        }

        void ShowLevelSelect()
        {
            AudioManager.Instance?.PlayClick();
            HidePanels();
            if (levelSelectPanel != null) levelSelectPanel.SetActive(true);
        }

        void Continue()
        {
            AudioManager.Instance?.PlayClick();
            var gm = GameManager.Instance;
            if (gm != null) gm.StartAtLevel(gm.FurthestAvailableLevelScene());
        }

        void Play()
        {
            AudioManager.Instance?.PlayClick();
            GameManager.Instance?.StartNewGame();
        }

        void ShowInstructions()
        {
            AudioManager.Instance?.PlayClick();
            HidePanels();
            if (instructionsPanel != null) instructionsPanel.SetActive(true);
        }

        void ShowOptions()
        {
            AudioManager.Instance?.PlayClick();
            HidePanels();
            if (optionsPanel != null) optionsPanel.SetActive(true);
            UpdateLabels();
        }

        void ShowCredits()
        {
            AudioManager.Instance?.PlayClick();
            HidePanels();
            if (creditsPanel != null) creditsPanel.SetActive(true);
        }

        void HidePanels()
        {
            if (instructionsPanel != null) instructionsPanel.SetActive(false);
            if (optionsPanel != null) optionsPanel.SetActive(false);
            if (creditsPanel != null) creditsPanel.SetActive(false);
            if (levelSelectPanel != null) levelSelectPanel.SetActive(false);
        }

        void QuitGame()
        {
            AudioManager.Instance?.PlayClick();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
