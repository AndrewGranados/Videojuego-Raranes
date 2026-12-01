using UnityEngine;
using UnityEngine.UI;

namespace Raranes
{
    /// <summary>Cierre narrativo del nivel y retorno al menu (niveles 2-5 pendientes).</summary>
    public class LevelCompleteUI : MonoBehaviour
    {
        public Button menuButton;
        public Button nextButton;
        public Text dialogueText;
        public Text infoText;
        public string[] dialogue;

        int _index;

        void Start()
        {
            if (menuButton != null) menuButton.onClick.AddListener(Menu);
            if (nextButton != null) nextButton.onClick.AddListener(NextDialogue);

            if (infoText != null)
                infoText.text = "Nivel 1 completado — El pequeño bosque\nNiveles 2 a 5 en preparación.";

            _index = 0;
            Show();
        }

        void Show()
        {
            if (dialogue != null && dialogue.Length > 0 && dialogueText != null)
                dialogueText.text = dialogue[Mathf.Clamp(_index, 0, dialogue.Length - 1)];
        }

        void NextDialogue()
        {
            AudioManager.Instance?.PlayClick();
            _index++;

            if (dialogue == null || _index >= dialogue.Length)
            {
                Menu();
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
