using System.Collections;
using UnityEngine;

namespace Raranes
{
    /// <summary>
    /// Nivel 5 — fase 2: la huida. Cuando Nico toma la Gran Manzana, la rama dorada se rompe:
    /// Nico cae al pie del árbol, la zarza que cerraba el camino se abre y Ssspencer sale en
    /// frenesí. Desde ahí, si atrapa a Nico, reaparece al inicio de la huida (no del nivel),
    /// conservando la Gran Manzana.
    /// </summary>
    public class GreatAppleEscape : MonoBehaviour
    {
        public PlayerController player;
        public EnemyAI enemy;
        public LevelManager level;
        public UIManager ui;
        [Tooltip("Dónde cae Nico (pie del árbol, al inicio del camino de las zarzas)")]
        public Transform escapeStart;
        [Tooltip("Madriguera de donde sale Ssspencer en frenesí")]
        public SnakeHole frenzyHole;
        [Tooltip("Zarza que cierra el camino durante la fase 1")]
        public GameObject gate;
        [TextArea] public string[] grabLines =
        {
            "Nico: ¡La Gran Manzana! Es enorme... ¡y brilla!",
            "¡CRAC! La rama dorada se rompe..."
        };
        [TextArea] public string runMessage = "¡Ssspencer está furioso! ¡Corre a la madriguera por el camino de las zarzas!";

        public bool Started { get; private set; }

        void Start()
        {
            if (player == null) player = FindFirstObjectByType<PlayerController>();
            if (enemy == null) enemy = FindFirstObjectByType<EnemyAI>();
            if (level == null) level = FindFirstObjectByType<LevelManager>();
            if (ui == null) ui = FindFirstObjectByType<UIManager>();
            if (GameManager.Instance != null) GameManager.Instance.OnApplesChanged += OnApples;
        }

        void OnDestroy()
        {
            if (GameManager.Instance != null) GameManager.Instance.OnApplesChanged -= OnApples;
        }

        void OnApples(int have, int need)
        {
            if (Started || need <= 0 || have < need) return;
            StartCoroutine(EscapeRoutine());
        }

        /// <summary>Empieza la huida de inmediato (también lo usan las pruebas).</summary>
        public void BeginEscape()
        {
            if (!Started) StartCoroutine(EscapeRoutine());
        }

        IEnumerator EscapeRoutine()
        {
            Started = true;
            if (player != null) player.LockControls(true);
            ui?.ShowSequence(grabLines, 1.6f);
            yield return new WaitForSeconds(1.7f);

            CameraFollow2D.Instance?.Shake(0.35f, 0.5f);
            AudioManager.Instance?.PlayFall();
            yield return new WaitForSeconds(0.6f);

            var am = AreaManager.Instance;
            if (am != null) yield return am.FadeTo(1f);

            if (gate != null) gate.SetActive(false);
            if (escapeStart != null)
            {
                if (player != null) player.Teleport(escapeStart.position);
                if (level != null) level.spawnPoint = escapeStart; // punto de control de la huida
            }
            if (enemy != null)
            {
                Vector2 start = frenzyHole != null ? frenzyHole.EmergePoint : (Vector2)enemy.transform.position;
                enemy.StartFrenzy(start);
            }
            frenzyHole?.Warn(1.2f);
            CameraFollow2D.Instance?.SnapToTarget();
            yield return new WaitForSeconds(0.25f);
            if (am != null) yield return am.FadeTo(0f);

            ui?.ShowMessage(runMessage, 3.5f);
            if (player != null) player.LockControls(false);
        }
    }
}
