using System.Collections;
using UnityEngine;

namespace Raranes
{
    /// <summary>
    /// Orquesta el nivel 1: condicion de victoria, capturas, caidas, reaparicion y manzanas.
    /// Toda perdida de vida pasa por <see cref="LoseLife"/> y se descuenta en GameManager.
    /// Las manzanas ya recogidas se conservan; solo se reinician al perder las 3 vidas.
    /// </summary>
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance { get; private set; }

        [Header("Nivel")]
        public int levelNumber = 1;
        public string levelDisplayName = "El pequeño bosque";
        public int applesRequired = 3;
        public float killY = -12f;
        [Tooltip("Escena del siguiente nivel (vacío = el juego termina aquí por ahora)")]
        public string nextLevelScene = "Level02_ElBosqueProfundo";
        [Tooltip("Nico ya sabe dar doble brinco en este nivel")]
        public bool enableDoubleJump;
        [Tooltip("A dónde hay que volver, con artículo: al refugio / a la madriguera")]
        public string homeName = "al refugio";

        [Header("Referencias")]
        public PlayerController player;
        public EnemyAI enemy;
        public UIManager ui;
        public Transform spawnPoint;

        [Header("Historia")]
        [Tooltip("Pensamientos de Nico al empezar el nivel")]
        [TextArea] public string[] introLines;
        [TextArea] public string winMessage = "¡Has reunido las manzanas! Vuelves al refugio.";

        AppleCollectible[] _apples;
        bool _processingCapture;
        bool _won;
        bool _gameOver;

        /// <summary>True mientras se procesa una captura o el Game Over.</summary>
        public bool Busy => _processingCapture || _gameOver || _won;

        void Awake() { Instance = this; }

        void Start()
        {
            GameManager gm = GameManager.Instance;
            if (gm != null)
            {
                gm.nextLevelSceneName = nextLevelScene;
                gm.BeginLevel(applesRequired, levelNumber);
            }

            if (player == null) player = Object.FindFirstObjectByType<PlayerController>();
            if (enemy == null) enemy = Object.FindFirstObjectByType<EnemyAI>();
            if (ui == null) ui = Object.FindFirstObjectByType<UIManager>();

            _apples = Object.FindObjectsByType<AppleCollectible>(FindObjectsSortMode.None);

            if (player != null)
            {
                if (enableDoubleJump) player.allowDoubleJump = true;
                player.OnCaptured += HandlePlayerCaptured;
                if (spawnPoint != null) player.transform.position = spawnPoint.position;
            }

            if (enemy != null && player != null) enemy.player = player.transform;
            if (ui != null) { ui.homeName = homeName; ui.SetLevelInfo(levelNumber, levelDisplayName, applesRequired); }
            if (enemy != null) enemy.ResetToPatrol();
            if (ui != null && introLines != null && introLines.Length > 0) StartCoroutine(IntroRoutine());
        }

        IEnumerator IntroRoutine()
        {
            yield return new WaitForSeconds(0.8f);
            ui.ShowSequence(introLines);
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
            if (player != null) player.OnCaptured -= HandlePlayerCaptured;
        }

        void Update()
        {
            if (Busy || player == null) return;
            if (player.transform.position.y < killY) player.TryCapture();
        }

        public void OnShelterEntered()
        {
            GameManager gm = GameManager.Instance;
            if (gm == null || _won) return;

            if (gm.HasAllApples)
            {
                CompleteLevel();
            }
            else
            {
                int missing = Mathf.Max(0, gm.applesRequired - gm.Apples);
                ui?.ShowMessage($"Aún te faltan {missing} manzana{(missing == 1 ? "" : "s")}. La flecha te guía.", 3f);
            }
        }

        void CompleteLevel()
        {
            if (_won) return;
            _won = true;

            GameManager gm = GameManager.Instance;
            gm?.WinLevel();
            AudioManager.Instance?.PlayWin();
            ui?.ShowMessage(winMessage, 3f);
            StartCoroutine(WinRoutine());
        }

        IEnumerator WinRoutine()
        {
            yield return new WaitForSecondsRealtime(1.6f);
            GameManager.Instance?.GoToLevelComplete();
        }

        /// <summary>
        /// Descuenta una vida. Devuelve true si a Nico le quedan vidas (sigue jugando)
        /// y false si fue la última: en ese caso arranca el Game Over.
        /// </summary>
        public bool LoseLife(string deathReason)
        {
            if (_gameOver || _won) return false;

            GameManager gm = GameManager.Instance;
            int remaining = gm != null ? gm.LoseLife() : 0;
            CameraFollow2D.Instance?.Shake(0.2f, 0.25f);

            if (remaining <= 0)
            {
                _gameOver = true;
                if (gm != null) gm.LastDeathReason = deathReason;
                StartCoroutine(GameOverRoutine(deathReason));
                return false;
            }
            return true;
        }

        /// <summary>Texto "Te queda 1 vida" / "Te quedan 2 vidas".</summary>
        public static string LivesLeftText()
        {
            int n = GameManager.Instance != null ? GameManager.Instance.Lives : 0;
            return n == 1 ? "¡Te queda 1 vida!" : $"Te quedan {n} vidas.";
        }

        void HandlePlayerCaptured()
        {
            if (_processingCapture || _won || _gameOver) return;
            _processingCapture = true;

            AudioManager.Instance?.PlayCapture();
            AudioManager.Instance?.PlayHurt();

            if (LoseLife("Ssspencer atrapó a Nico.")) StartCoroutine(RespawnRoutine());
        }

        IEnumerator GameOverRoutine(string reason)
        {
            ui?.ShowMessage(reason + " Se acabaron las vidas...", 2.5f);
            if (player != null) player.LockControls(true);
            yield return new WaitForSecondsRealtime(1.6f);
            GameManager.Instance?.GoToGameOver();
        }

        IEnumerator RespawnRoutine()
        {
            ui?.ShowMessage($"¡Ssspencer te atrapó! {LivesLeftText()} Tus manzanas siguen contigo.", 3f);
            yield return new WaitForSecondsRealtime(0.9f);

            if (enemy != null) enemy.ResetToPatrol();

            if (player != null)
            {
                Vector3 pos = spawnPoint != null ? spawnPoint.position : player.transform.position;
                AreaManager.Instance?.ResetToStart(pos);
                player.Respawn(pos);
                CameraFollow2D.Instance?.SnapToTarget();
            }

            _processingCapture = false;
        }

        void ResetApples()
        {
            if (_apples == null) return;
            for (int i = 0; i < _apples.Length; i++)
                if (_apples[i] != null) _apples[i].ResetApple();
        }
    }
}
