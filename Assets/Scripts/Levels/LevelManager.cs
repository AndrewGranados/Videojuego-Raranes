using System.Collections;
using UnityEngine;

namespace Raranes
{
    /// <summary>
    /// Orquesta el nivel 1: condicion de victoria, capturas, reaparicion y manzanas.
    /// No descuenta vidas por su cuenta: delega en GameManager para evitar dobles registros.
    /// </summary>
    public class LevelManager : MonoBehaviour
    {
        [Header("Nivel")]
        public int levelNumber = 1;
        public string levelDisplayName = "El pequeño bosque";
        public int applesRequired = 3;
        public float killY = -12f;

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

        void Start()
        {
            GameManager gm = GameManager.Instance;
            if (gm != null) gm.BeginLevel(applesRequired, levelNumber);

            if (player == null) player = Object.FindFirstObjectByType<PlayerController>();
            if (enemy == null) enemy = Object.FindFirstObjectByType<EnemyAI>();
            if (ui == null) ui = Object.FindFirstObjectByType<UIManager>();

            _apples = Object.FindObjectsByType<AppleCollectible>(FindObjectsSortMode.None);

            if (player != null)
            {
                player.OnCaptured += HandlePlayerCaptured;
                if (spawnPoint != null) player.transform.position = spawnPoint.position;
            }

            if (enemy != null && player != null) enemy.player = player.transform;
            if (ui != null) ui.SetLevelInfo(levelNumber, levelDisplayName, applesRequired);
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
            if (player != null) player.OnCaptured -= HandlePlayerCaptured;
        }

        void Update()
        {
            if (_won || _processingCapture || player == null) return;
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
                ui?.ShowMessage($"Aún te faltan {missing} manzana{(missing == 1 ? "" : "s")}. Explora el bosque.", 3f);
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

        void HandlePlayerCaptured()
        {
            if (_processingCapture || _won) return;
            _processingCapture = true;

            AudioManager.Instance?.PlayCapture();
            AudioManager.Instance?.PlayHurt();

            GameManager gm = GameManager.Instance;
            int remaining = gm != null ? gm.LoseLife() : 0;

            if (remaining <= 0) StartCoroutine(GameOverRoutine());
            else StartCoroutine(RespawnRoutine());
        }

        IEnumerator GameOverRoutine()
        {
            ui?.ShowMessage("Nico ha sido atrapado...", 2f);
            yield return new WaitForSecondsRealtime(1.3f);
            GameManager.Instance?.GoToGameOver();
        }

        IEnumerator RespawnRoutine()
        {
            ui?.ShowMessage("¡Ssspencer te atrapó! Las manzanas volvieron a su lugar.", 2.8f);
            yield return new WaitForSecondsRealtime(0.9f);

            GameManager gm = GameManager.Instance;
            gm?.ResetApples();
            ResetApples();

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
