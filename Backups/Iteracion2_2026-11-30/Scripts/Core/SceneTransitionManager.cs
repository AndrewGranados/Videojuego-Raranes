using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Raranes
{
    /// <summary>
    /// Fundido a negro y carga de escenas. Sobrevive entre escenas.
    /// </summary>
    public class SceneTransitionManager : MonoBehaviour
    {
        public static SceneTransitionManager Instance { get; private set; }

        public float fadeDuration = 0.3f;

        float _alpha;
        bool _busy;
        string _queued;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            if (Application.isPlaying) DontDestroyOnLoad(gameObject);
        }

        public void Load(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName)) return;

            if (_busy)
            {
                _queued = sceneName;
                return;
            }

            StartCoroutine(LoadRoutine(sceneName));
        }

        IEnumerator LoadRoutine(string sceneName)
        {
            _busy = true;
            _alpha = 0f;

            while (_alpha < 1f)
            {
                _alpha += Time.unscaledDeltaTime / Mathf.Max(0.01f, fadeDuration);
                yield return null;
            }

            _alpha = 1f;
            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
            yield return null;

            while (_alpha > 0f)
            {
                _alpha -= Time.unscaledDeltaTime / Mathf.Max(0.01f, fadeDuration);
                yield return null;
            }

            _alpha = 0f;
            _busy = false;

            if (!string.IsNullOrEmpty(_queued))
            {
                string next = _queued;
                _queued = null;
                StartCoroutine(LoadRoutine(next));
            }
        }

        void OnGUI()
        {
            if (_alpha <= 0.001f) return;

            Color old = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, Mathf.Clamp01(_alpha));
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = old;
        }
    }
}
