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
            {
                string reason = GameManager.Instance != null ? GameManager.Instance.LastDeathReason : "Ssspencer atrapó a Nico.";
                infoText.text = reason + "\nSe acabaron las vidas. Si reintentas, Nico vuelve con 3.";
            }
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
