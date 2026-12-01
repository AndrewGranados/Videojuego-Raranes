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
        }

        void OnDestroy()
        {
            if (_gm == null) return;
            _gm.OnApplesChanged -= HandleApples;
            _gm.OnLivesChanged -= HandleLives;
        }

        public void SetLevelInfo(int number, string levelName, int required)
        {
            if (levelText != null) levelText.text = $"Nivel {number} — {levelName}";
            if (applesText != null) applesText.text = $"Manzanas: 0/{required}";
            if (objectiveText != null)
                objectiveText.text = $"Objetivo: consigue {required} manzanas y vuelve al refugio";
        }

        void HandleApples(int current, int required)
        {
            if (applesText != null) applesText.text = $"Manzanas: {current}/{required}";

            if (objectiveText != null)
                objectiveText.text = current >= required
                    ? "¡Objetivo cumplido! Vuelve al refugio."
                    : $"Objetivo: consigue {required} manzanas y vuelve al refugio";

            if (current >= required && _lastApples < required)
                ShowMessage("¡Manzanas completas! Regresa al refugio.", 3f);

            _lastApples = current;
        }

        void HandleLives(int current, int max)
        {
            if (hearts == null) return;
            for (int i = 0; i < hearts.Length; i++)
                if (hearts[i] != null) hearts[i].enabled = i < current;
        }

        public void ShowMessage(string text, float duration = 2.5f)
        {
            if (messageText == null) return;

            messageText.text = text;
            if (messageGroup != null) messageGroup.alpha = 1f;

            if (_messageRoutine != null) StopCoroutine(_messageRoutine);
            _messageRoutine = StartCoroutine(MessageRoutine(duration));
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
