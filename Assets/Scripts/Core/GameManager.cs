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
        [Tooltip("Vidas máximas contando corazones extra (el corazón secreto de la madriguera)")]
        public int bonusLifeCap = 4;

        [Header("Progreso de la historia")]
        [Tooltip("Escena del siguiente nivel (la define el LevelManager de cada nivel)")]
        public string nextLevelSceneName = "Level02_ElBosqueProfundo";
        [Tooltip("Escenas de los 5 niveles, en orden (Día 1 a Día 5)")]
        public string[] levelScenes =
        {
            "Level01_ElPequenoBosque", "Level02_ElBosqueProfundo", "Level03_ElPantano",
            "Level04_ElTerritorio", "Level05_LaGranManzana"
        };

        public int Lives { get; private set; }
        /// <summary>Cómo perdió Nico su última vida (se muestra en la pantalla de Game Over).</summary>
        public string LastDeathReason { get; set; } = "Ssspencer atrapó a Nico.";
        public int Apples { get; private set; }
        public int LevelNumber { get; private set; }
        /// <summary>Escena del nivel que se está jugando (para reiniciar el nivel correcto).</summary>
        public string CurrentLevelScene { get; private set; }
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
            LastDeathReason = "Ssspencer atrapó a Nico.";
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
            // Cada nivel es un día nuevo: Nico descansó y empieza con sus 3 vidas
            // (si trae el corazón extra, lo conserva).
            if (Lives < maxLives) Lives = maxLives;
            CurrentLevelScene = SceneManager.GetActiveScene().name;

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

        /// <summary>Suma una vida (corazón extra) sin pasar de bonusLifeCap. Devuelve las vidas.</summary>
        public int GainLife()
        {
            if (Lives < bonusLifeCap)
            {
                Lives++;
                RaiseLives();
            }
            return Lives;
        }

        /// <summary>Nivel más alto que el jugador ha desbloqueado (se guarda entre partidas).</summary>
        public int HighestLevelUnlocked
        {
            get => PlayerPrefs.GetInt("raranes_level_unlocked", 1);
            private set { PlayerPrefs.SetInt("raranes_level_unlocked", value); PlayerPrefs.Save(); }
        }

        /// <summary>
        /// Escena a la que lleva "siguiente nivel". Si el siguiente aún no está en el juego
        /// (p. ej. el Nivel 3 en preparación), salta al próximo nivel que sí exista.
        /// Devuelve null si no queda ninguno.
        /// </summary>
        public string ResolvedNextLevelScene
        {
            get
            {
                if (!string.IsNullOrEmpty(nextLevelSceneName) && Application.CanStreamedLevelBeLoaded(nextLevelSceneName))
                    return nextLevelSceneName;
                if (string.IsNullOrEmpty(nextLevelSceneName)) return null;
                int from = System.Array.IndexOf(levelScenes, nextLevelSceneName);
                if (from < 0) from = LevelNumber;
                for (int i = from; i < levelScenes.Length; i++)
                    if (Application.CanStreamedLevelBeLoaded(levelScenes[i])) return levelScenes[i];
                return null;
            }
        }

        /// <summary>Número (1–5) del nivel al que lleva "siguiente nivel", o 0 si no hay.</summary>
        public int NextLevelNumber
        {
            get
            {
                string s = ResolvedNextLevelScene;
                int i = s != null ? System.Array.IndexOf(levelScenes, s) : -1;
                return i >= 0 ? i + 1 : 0;
            }
        }

        /// <summary>True si hay un siguiente nivel jugable en Build Settings.</summary>
        public bool NextLevelAvailable => ResolvedNextLevelScene != null;

        public void ContinueToNextLevel()
        {
            string next = ResolvedNextLevelScene;
            if (next != null)
            {
                Time.timeScale = 1f;
                SetState(GameState.Playing);
                GoToScene(next);
            }
            else ReturnToMenu();
        }

        public void WinLevel()
        {
            if (State != GameState.Playing) return;
            if (!HasAllApples) return;

            SetState(GameState.LevelComplete);
            int unlocked = Mathf.Max(LevelNumber + 1, NextLevelNumber);
            if (HighestLevelUnlocked < unlocked) HighestLevelUnlocked = unlocked;
            OnLevelWon?.Invoke();
        }

        string LevelToRestart => string.IsNullOrEmpty(CurrentLevelScene) ? levelSceneName : CurrentLevelScene;

        public void RestartLevel()
        {
            Time.timeScale = 1f;
            SetState(GameState.Playing);
            GoToScene(LevelToRestart);
        }

        public void RestartFromGameOver()
        {
            string scene = LevelToRestart;
            ResetRun();
            SetState(GameState.Playing);
            GoToScene(scene);
        }

        /// <summary>Escena del nivel más avanzado que ya se desbloqueó y existe en el juego.</summary>
        public string FurthestAvailableLevelScene()
        {
            int lvl = Mathf.Clamp(HighestLevelUnlocked, 1, levelScenes.Length);
            for (int i = lvl; i >= 1; i--)
            {
                string s = levelScenes[i - 1];
                if (Application.CanStreamedLevelBeLoaded(s)) return s;
            }
            return levelSceneName;
        }

        /// <summary>Número del nivel más avanzado jugable (para el botón "Continuar" del menú).</summary>
        public int FurthestAvailableLevel()
        {
            string s = FurthestAvailableLevelScene();
            int i = System.Array.IndexOf(levelScenes, s);
            return i >= 0 ? i + 1 : 1;
        }

        /// <summary>Empieza directamente en un nivel (botón "Continuar" del menú).</summary>
        public void StartAtLevel(string sceneName)
        {
            ResetRun();
            Time.timeScale = 1f;
            SetState(GameState.Playing);
            GoToScene(sceneName);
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

        void RaiseLives() => OnLivesChanged?.Invoke(Lives, bonusLifeCap);
        void RaiseApples() => OnApplesChanged?.Invoke(Apples, applesRequired);
    }
}
