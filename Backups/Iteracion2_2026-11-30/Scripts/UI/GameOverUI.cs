using UnityEngine;
using UnityEngine.UI;

namespace Raranes
{
    /// <summary>Pantalla de derrota con reinicio y vuelta al menu.</summary>
    public class GameOverUI : MonoBehaviour
    {
        public Button restartButton;
        public Button menuButton;
        public Text infoText;

        void Start()
        {
            if (restartButton != null) restartButton.onClick.AddListener(Restart);
            if (menuButton != null) menuButton.onClick.AddListener(Menu);

            if (infoText != null)
                infoText.text = "Ssspencer atrapó a Nico.\nEl bosque sigue esperando su último bocado...";
        }

        void Restart()
        {
            AudioManager.Instance?.PlayClick();
            GameManager.Instance?.RestartFromGameOver();
        }

        void Menu()
        {
            AudioManager.Instance?.PlayClick();
            GameManager.Instance?.ReturnToMenu();
        }
    }
}
