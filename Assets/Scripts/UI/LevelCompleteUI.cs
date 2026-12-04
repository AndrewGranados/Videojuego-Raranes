using UnityEngine;
using UnityEngine.UI;

namespace Raranes
{
    /// <summary>Final de un nivel: diálogo y nombres para el mapa del viaje.</summary>
    [System.Serializable]
    public class LevelEnding
    {
        public int level = 1;
        public string levelName = "El pequeño bosque";
        public string nextName = "El bosque profundo";
        [TextArea] public string[] dialogue;
        [Tooltip("Título del panel (vacío = \"¡Nivel completado!\")")]
        public string title = "";
        [Tooltip("Texto del botón en la última línea cuando ya no hay siguiente nivel (vacío = \"Continuar\")")]
        public string lastButton = "";
    }

    /// <summary>
    /// Cierre narrativo del nivel: diálogo con Raranes, mapa del viaje (5 niveles)
    /// y gancho al siguiente nivel.
    /// </summary>
    public class LevelCompleteUI : MonoBehaviour
    {
        public Button menuButton;
        public Button nextButton;
        public Text nextButtonLabel;
        public Text dialogueText;
        public Text speakerText;
        public Image portrait;
        public Text infoText;
        public Text titleText;
        public string[] dialogue;
        public Sprite nicoPortrait;
        public Sprite raranesPortrait;

        [Header("Mapa del viaje")]
        public Image[] levelNodes;
        public Text[] levelLabels;
        public int completedLevel = 1;
        public string completedName = "El pequeño bosque";
        public string nextName = "El bosque profundo";

        [Header("Finales por nivel (se elige según el nivel que se acaba de ganar)")]
        public LevelEnding[] endings;

        int _index;
        bool _finished;
        string _lastButton = "";

        void Start()
        {
            if (menuButton != null) menuButton.onClick.AddListener(Menu);
            if (nextButton != null) nextButton.onClick.AddListener(NextDialogue);

            // ¿Qué nivel se acaba de completar? Elige su final.
            int won = GameManager.Instance != null ? GameManager.Instance.LevelNumber : completedLevel;
            if (endings != null)
                foreach (var e in endings)
                    if (e != null && e.level == won && e.dialogue != null && e.dialogue.Length > 0)
                    {
                        completedLevel = e.level;
                        completedName = e.levelName;
                        nextName = e.nextName;
                        dialogue = e.dialogue;
                        if (!string.IsNullOrEmpty(e.title) && titleText != null) titleText.text = e.title;
                        _lastButton = e.lastButton ?? "";
                        break;
                    }

            if (infoText != null)
                infoText.text = $"Día {completedLevel} superado — Nivel {completedLevel}: {completedName}";

            PaintMap();
            _index = 0;
            Show();
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)) NextDialogue();
        }

        void PaintMap()
        {
            if (levelNodes == null) return;
            for (int i = 0; i < levelNodes.Length; i++)
            {
                if (levelNodes[i] == null) continue;
                int level = i + 1;
                Color c = level <= completedLevel ? new Color(0.55f, 0.85f, 0.45f)
                        : level == completedLevel + 1 ? new Color(1f, 0.82f, 0.4f)
                        : new Color(0.45f, 0.42f, 0.4f);
                levelNodes[i].color = c;
                if (levelLabels != null && i < levelLabels.Length && levelLabels[i] != null)
                    levelLabels[i].color = level <= completedLevel + 1 ? new Color(1f, 0.96f, 0.85f) : new Color(0.7f, 0.66f, 0.6f);
            }
        }

        void Show()
        {
            if (dialogue == null || dialogue.Length == 0 || dialogueText == null) return;
            string line = dialogue[Mathf.Clamp(_index, 0, dialogue.Length - 1)];

            string speaker = "";
            int colon = line.IndexOf(':');
            if (colon > 0 && colon < 12)
            {
                speaker = line.Substring(0, colon).Trim();
                line = line.Substring(colon + 1).Trim();
            }
            if (speakerText != null) speakerText.text = speaker;
            dialogueText.text = line;
            dialogueText.fontStyle = string.IsNullOrEmpty(speaker) ? FontStyle.Italic : FontStyle.Normal;

            if (portrait != null)
            {
                Sprite s = speaker == "Nico" ? nicoPortrait : speaker == "Raranes" ? raranesPortrait : null;
                portrait.enabled = s != null;
                portrait.sprite = s;
            }

            bool last = _index >= dialogue.Length - 1;
            if (nextButtonLabel != null)
                nextButtonLabel.text = last ? (GameManager.Instance != null && GameManager.Instance.NextLevelAvailable
                    ? $"Nivel {GameManager.Instance.NextLevelNumber}" : (string.IsNullOrEmpty(_lastButton) ? "Continuar" : _lastButton)) : "Siguiente";
        }

        void NextDialogue()
        {
            AudioManager.Instance?.PlayClick();
            if (_finished) return;
            _index++;

            if (dialogue == null || _index >= dialogue.Length)
            {
                _finished = true;
                if (GameManager.Instance != null) GameManager.Instance.ContinueToNextLevel();
                return;
            }
            Show();
        }

        void Menu()
        {
            AudioManager.Instance?.PlayClick();
            GameManager.Instance?.ReturnToMenu();
        }
    }
}
