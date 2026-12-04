using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Raranes
{
    /// <summary>HUD del nivel: manzanas, vidas, nivel, objetivo y mensajes.</summary>
    public class UIManager : MonoBehaviour
    {
        [Header("HUD")]
        public Text levelText;
        public Text applesText;
        public Text objectiveText;
        public Text messageText;
        public Image[] hearts;
        public CanvasGroup messageGroup;
        [Tooltip("Texto pequeño de acción, por ejemplo \"E: entrar\"")]
        public Text promptText;
        [Tooltip("Lugar al que hay que volver con las manzanas")]
        public string homeName = "al refugio";

        GameManager _gm;
        Coroutine _messageRoutine;
        int _lastApples = -1;

        void Start()
        {
            _gm = GameManager.Instance;
            if (_gm != null)
            {
                _gm.OnApplesChanged += HandleApples;
                _gm.OnLivesChanged += HandleLives;
                HandleApples(_gm.Apples, _gm.applesRequired);
                HandleLives(_gm.Lives, _gm.maxLives);
            }

            if (messageGroup != null) messageGroup.alpha = 0f;
            HidePrompt();
        }

        void OnDestroy()
        {
            if (_gm == null) return;
            _gm.OnApplesChanged -= HandleApples;
            _gm.OnLivesChanged -= HandleLives;
        }

        [Tooltip("Si el nivel pide una sola manzana especial (Nivel 5: \"la Gran Manzana\"), el objetivo la nombra")]
        public string singleAppleName = "";

        string Objective(int required) =>
            !string.IsNullOrEmpty(singleAppleName) ? $"Objetivo: consigue {singleAppleName} y vuelve {homeName}"
            : required == 1 ? $"Objetivo: consigue 1 manzana y vuelve {homeName}"
            : $"Objetivo: consigue {required} manzanas y vuelve {homeName}";

        public void SetLevelInfo(int number, string levelName, int required)
        {
            if (levelText != null) levelText.text = $"Nivel {number} — {levelName}";
            if (applesText != null) applesText.text = $"Manzanas: 0/{required}";
            if (objectiveText != null)
                objectiveText.text = Objective(required);
        }

        void HandleApples(int current, int required)
        {
            if (applesText != null) applesText.text = $"Manzanas: {current}/{required}";

            if (objectiveText != null)
                objectiveText.text = current >= required
                    ? $"¡Objetivo cumplido! Vuelve {homeName}."
                    : Objective(required);

            if (current >= required && _lastApples < required && string.IsNullOrEmpty(singleAppleName))
                ShowMessage($"¡Manzanas completas! Regresa {homeName}.", 3f);

            _lastApples = current;
        }

        static readonly Color HeartFull = Color.white;
        static readonly Color HeartEmpty = new Color(0.18f, 0.12f, 0.14f, 0.45f);
        int _lastLives = -1;

        /// <summary>
        /// Corazones llenos = vidas que tiene Nico; corazones oscuros = vidas perdidas
        /// (de las 3 base). El 4.º solo aparece con el corazón extra de la madriguera.
        /// </summary>
        void HandleLives(int current, int max)
        {
            if (hearts == null) return;
            int baseLives = _gm != null ? _gm.maxLives : 3;
            for (int i = 0; i < hearts.Length; i++)
            {
                Image h = hearts[i];
                if (h == null) continue;
                bool owned = i < current;
                h.enabled = owned || i < baseLives;
                h.color = owned ? HeartFull : HeartEmpty;
            }

            // El corazón que se acaba de perder (o ganar) da un pequeño salto
            if (_lastLives >= 0 && current != _lastLives)
            {
                int idx = current < _lastLives ? current : current - 1;
                if (idx >= 0 && idx < hearts.Length && hearts[idx] != null)
                    StartCoroutine(PopHeart(hearts[idx].rectTransform, current < _lastLives));
            }
            _lastLives = current;
        }

        IEnumerator PopHeart(RectTransform rt, bool lost)
        {
            Vector3 s0 = Vector3.one;
            float t = 0f;
            const float dur = 0.45f;
            while (t < dur)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Sin(Mathf.Clamp01(t / dur) * Mathf.PI);
                rt.localScale = s0 * (1f + k * (lost ? 0.6f : 0.4f));
                if (lost) rt.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 50f) * 14f * k);
                yield return null;
            }
            rt.localScale = s0;
            rt.localRotation = Quaternion.identity;
        }

        public void ShowMessage(string text, float duration = 2.5f)
        {
            if (messageText == null) return;

            messageText.text = text;
            if (messageGroup != null) messageGroup.alpha = 1f;

            if (_messageRoutine != null) StopCoroutine(_messageRoutine);
            _messageRoutine = StartCoroutine(MessageRoutine(duration));
        }

        /// <summary>Muestra varias líneas seguidas (diálogos cortos dentro del nivel).</summary>
        public void ShowSequence(string[] lines, float secondsPerLine = 3f)
        {
            if (lines == null || lines.Length == 0) return;
            if (_sequenceRoutine != null) StopCoroutine(_sequenceRoutine);
            _sequenceRoutine = StartCoroutine(SequenceRoutine(lines, secondsPerLine));
        }

        Coroutine _sequenceRoutine;

        IEnumerator SequenceRoutine(string[] lines, float secondsPerLine)
        {
            for (int i = 0; i < lines.Length; i++)
            {
                float d = Mathf.Max(secondsPerLine, 1.2f + lines[i].Length * 0.045f);
                ShowMessage(lines[i], d);
                yield return new WaitForSeconds(d + 0.45f);
            }
            _sequenceRoutine = null;
        }

        public void ShowPrompt(string text)
        {
            if (promptText == null) return;
            promptText.text = text;
            promptText.enabled = true;
        }

        public void HidePrompt()
        {
            if (promptText != null) promptText.enabled = false;
        }

        IEnumerator MessageRoutine(float duration)
        {
            yield return new WaitForSeconds(duration);

            float t = 0f;
            while (t < 0.4f)
            {
                t += Time.deltaTime;
                if (messageGroup != null) messageGroup.alpha = 1f - t / 0.4f;
                yield return null;
            }

            if (messageGroup != null) messageGroup.alpha = 0f;
            _messageRoutine = null;
        }
    }
}
