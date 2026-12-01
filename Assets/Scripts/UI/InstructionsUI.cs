using UnityEngine;
using UnityEngine.UI;

namespace Raranes
{
    /// <summary>Pantalla de instrucciones previa al nivel y accesible desde el menu.</summary>
    public class InstructionsUI : MonoBehaviour
    {
        public Button startButton;
        public Button backButton;
        public Text contextText;

        void Start()
        {
            if (startButton != null) startButton.onClick.AddListener(StartGame);
            if (backButton != null) backButton.onClick.AddListener(BackToMenu);

            GameManager gm = GameManager.Instance;
            if (contextText != null && gm != null)
                contextText.text = gm.State == GameState.Intro
                    ? "Cuando estés listo, comienza la aventura."
                    : "Consulta los controles y vuelve cuando quieras.";
        }

        void StartGame()
        {
            AudioManager.Instance?.PlayClick();
            GameManager gm = GameManager.Instance;
            if (gm == null) return;

            if (gm.State == GameState.Menu) gm.ResetRun();
            gm.SetState(GameState.Playing);
            gm.GoToScene(gm.levelSceneName);
        }

        void BackToMenu()
        {
            AudioManager.Instance?.PlayClick();
            GameManager.Instance?.ReturnToMenu();
        }
    }
}
