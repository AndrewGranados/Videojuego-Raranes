using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Raranes
{
    public enum GameState { Menu, Intro, Playing, Paused, LevelComplete, GameOver }

    /// <summary>
    /// Estado central de la partida. Es el unico responsable de vidas, manzanas y flujo de escenas.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Escenas")]
        public string menuSceneName = "MainMenu";
        public string introSceneName = "Intro";
        public string instructionsSceneName = "Instructions";
        public string levelSceneName = "Level01_ElPequenoBosque";
        public string gameOverSceneName = "GameOver";
        public string levelCompleteSceneName = "LevelComplete";

        [Header("Partida")]
        public int maxLives = 3;
        public int startingLevel = 1;
        public int applesRequired = 3;

        public int Lives { get; private set; }
        public int Apples { get; private set; }
        public int LevelNumber { get; private set; }
        public GameState State { get; private set; } = GameState.Menu;

        public event Action<int, int> OnLivesChanged;
        public event Action<int, int> OnApplesChanged;
        public event Action<GameState> OnStateChanged;
        public event Action OnLevelWon;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            if (Application.isPlaying) DontDestroyOnLoad(gameObject);

            if (Lives <= 0) Lives = maxLives;
            if (LevelNumber <= 0) LevelNumber = startingLevel;
        }

        public void ResetRun()
        {
            Lives = maxLives;
            Apples = 0;
            LevelNumber = startingLevel;
            SetState(GameState.Menu);
            RaiseLives();
            RaiseApples();
        }

        public void StartNewGame()
        {
            ResetRun();
            SetState(GameState.Intro);
            GoToScene(introSceneName);
        }

        public void BeginLevel(int requiredApples, int levelNumber)
        {
            if (Lives <= 0) Lives = maxLives;

            applesRequired = Mathf.Max(1, requiredApples);
            LevelNumber = levelNumber;
            Apples = 0;
            Time.timeScale = 1f;
            SetState(GameState.Playing);
            RaiseLives();
            RaiseApples();
        }

        public bool CollectApple()
        {
            if (State != GameState.Playing) return false;
            if (Apples >= applesRequired) return false;

            Apples++;
            RaiseApples();
            return true;
        }

        public void ResetApples()
        {
            Apples = 0;
            RaiseApples();
        }

        public bool HasAllApples => Apples >= applesRequired;

        /// <summary>Descuenta exactamente una vida. Devuelve las vidas restantes.</summary>
        public int LoseLife()
        {
            if (Lives <= 0) return 0;

            Lives--;
            RaiseLives();

            if (Lives <= 0) SetState(GameState.GameOver);
            return Lives;
        }

        public void WinLevel()
        {
            if (State != GameState.Playing) return;
            if (!HasAllApples) return;

            SetState(GameState.LevelComplete);
            OnLevelWon?.Invoke();
        }

        public void RestartLevel()
        {
            Time.timeScale = 1f;
            SetState(GameState.Playing);
            GoToScene(levelSceneName);
        }

        public void RestartFromGameOver()
        {
            ResetRun();
            SetState(GameState.Playing);
            GoToScene(levelSceneName);
        }

        public void ReturnToMenu()
        {
            ResetRun();
            SetState(GameState.Menu);
            GoToScene(menuSceneName);
        }

        public void GoToGameOver()
        {
            SetState(GameState.GameOver);
            GoToScene(gameOverSceneName);
        }

        public void GoToLevelComplete()
        {
            SetState(GameState.LevelComplete);
            GoToScene(levelCompleteSceneName);
        }

        public void GoToInstructions()
        {
            GoToScene(instructionsSceneName);
        }

        public void GoToScene(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName)) return;

            if (SceneTransitionManager.Instance != null)
                SceneTransitionManager.Instance.Load(sceneName);
            else
                SceneManager.LoadScene(sceneName);
        }

        public void SetState(GameState s)
        {
            if (State == s) return;
            State = s;
            OnStateChanged?.Invoke(s);
        }

        void RaiseLives() => OnLivesChanged?.Invoke(Lives, maxLives);
        void RaiseApples() => OnApplesChanged?.Invoke(Apples, applesRequired);
    }
}
