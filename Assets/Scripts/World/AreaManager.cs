using System.Collections;
using UnityEngine;

namespace Raranes
{
    /// <summary>
    /// Controla en qué área está Nico y hace las transiciones (fundido, cámara, música, oscuridad).
    /// </summary>
    public class AreaManager : MonoBehaviour
    {
        public static AreaManager Instance { get; private set; }

        public LevelArea startArea;
        public PlayerController player;
        public CameraFollow2D cameraFollow;
        public UIManager ui;
        [Tooltip("Brillo suave alrededor de Nico, solo en áreas oscuras")]
        public GameObject playerGlow;
        public float fadeTime = 0.35f;

        public LevelArea Current { get; private set; }
        public bool Busy { get; private set; }

        LevelArea[] _areas;
        float _fade;

        void Awake() { Instance = this; }

        void Start()
        {
            _areas = FindObjectsByType<LevelArea>(FindObjectsSortMode.None);
            if (player == null) player = FindFirstObjectByType<PlayerController>();
            if (cameraFollow == null) cameraFollow = FindFirstObjectByType<CameraFollow2D>();
            if (ui == null) ui = FindFirstObjectByType<UIManager>();
            Apply(startArea != null ? startArea : AreaAt(player != null ? (Vector2)player.transform.position : Vector2.zero), false);
            if (Current != null) Current.visited = true;
        }

        public LevelArea AreaAt(Vector2 p)
        {
            if (_areas == null) _areas = FindObjectsByType<LevelArea>(FindObjectsSortMode.None);
            foreach (var a in _areas) if (a != null && a.Contains(p)) return a;
            return startArea;
        }

        void Apply(LevelArea area, bool music)
        {
            if (area == null) return;
            Current = area;
            if (cameraFollow != null)
            {
                cameraFollow.SetWorldBounds(area.worldMin, area.worldMax);
                cameraFollow.SnapToTarget();
            }
            if (player != null) player.SetTint(area.playerTint);
            if (playerGlow != null) playerGlow.SetActive(area.dark);
            if (music && area.music != null) AudioManager.Instance?.PlayMusic(area.music);
        }

        public void TravelTo(LevelArea area, Vector3 position)
        {
            if (Busy || player == null) return;
            StartCoroutine(TravelRoutine(area, position));
        }

        IEnumerator TravelRoutine(LevelArea area, Vector3 position)
        {
            Busy = true;
            player.LockControls(true);
            AudioManager.Instance?.PlayBurrow();
            yield return FadeTo(1f);
            player.Teleport(position);
            Apply(area, true);
            yield return new WaitForSeconds(0.15f);
            yield return FadeTo(0f);
            player.LockControls(false);
            Busy = false;
            if (area != null && !area.visited)
            {
                area.visited = true;
                if (!string.IsNullOrEmpty(area.firstVisitMessage)) ui?.ShowMessage(area.firstVisitMessage, 3.5f);
            }
        }

        /// <summary>Vuelve al área inicial sin fundido (reaparición tras una captura).</summary>
        public void ResetToStart(Vector3 position)
        {
            StopAllCoroutines();
            _fade = 0f;
            Busy = false;
            if (player != null) player.Teleport(position);
            Apply(startArea, Current != startArea);
        }

        public IEnumerator FadeTo(float target)
        {
            while (!Mathf.Approximately(_fade, target))
            {
                _fade = Mathf.MoveTowards(_fade, target, Time.deltaTime / Mathf.Max(0.01f, fadeTime));
                yield return null;
            }
        }

        void OnGUI()
        {
            if (_fade <= 0.001f) return;
            Color old = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, _fade);
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = old;
        }
    }
}
