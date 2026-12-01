using UnityEngine;
using UnityEngine.UI;

namespace Raranes
{
    /// <summary>Pausa real con Time.timeScale y botones funcionales.</summary>
    public class PauseManager : MonoBehaviour
    {
        public GameObject pausePanel;
        public Button resumeButton;
        public Button restartButton;
        public Button menuButton;

        bool _paused;

        void Start()
        {
            if (pausePanel != null) pausePanel.SetActive(false);
            if (resumeButton != null) resumeButton.onClick.AddListener(Resume);
            if (restartButton != null) restartButton.onClick.AddListener(Restart);
            if (menuButton != null) menuButton.onClick.AddListener(ToMenu);
        }

        void Update()
        {
            if (!Input.GetKeyDown(KeyCode.Escape)) return;
            if (GameManager.Instance != null && GameManager.Instance.State == GameState.LevelComplete) return;
            Toggle();
        }

        void Toggle()
        {
            if (_paused) Resume();
            else Pause();
        }

        void Pause()
        {
            _paused = true;
            Time.timeScale = 0f;
            if (pausePanel != null) pausePanel.SetActive(true);
            AudioManager.Instance?.PlayClick();
        }

        public void Resume()
        {
            _paused = false;
            Time.timeScale = 1f;
            if (pausePanel != null) pausePanel.SetActive(false);
            AudioManager.Instance?.PlayClick();
        }

        void Restart()
        {
            Time.timeScale = 1f;
            AudioManager.Instance?.PlayClick();
            GameManager.Instance?.RestartLevel();
        }

        void ToMenu()
        {
            Time.timeScale = 1f;
            AudioManager.Instance?.PlayClick();
            GameManager.Instance?.ReturnToMenu();
        }

        void OnDestroy()
        {
            if (_paused) Time.timeScale = 1f;
        }
    }
}
