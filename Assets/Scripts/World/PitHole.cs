using System.Collections;
using UnityEngine;

namespace Raranes
{
    /// <summary>
    /// Agujero en el suelo del bosque profundo (Nivel 2). Si Nico lo pisa sin brincar,
    /// cae: pierde una vida y vuelve al último lugar seguro desde donde se acercó (antes de
    /// brincar o de pisar el agujero), conservando sus manzanas.
    /// El agujero de práctica (costsLife = false) solo lo regresa, sin quitar vida.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class PitHole : MonoBehaviour
    {
        public Transform respawnPoint;
        public bool costsLife = true;
        public float graceTime = 0.08f;
        [TextArea] public string fallMessage = "¡Nico cayó en un agujero!";

        Collider2D _col;
        PlayerController _pc;
        float _over;
        bool _falling;
        bool _hasSafe;
        Vector3 _lastSafe;

        void Awake()
        {
            _col = GetComponent<Collider2D>();
            _col.isTrigger = true;
        }

        void Update()
        {
            if (_falling) return;
            if (_pc == null)
            {
                _pc = FindFirstObjectByType<PlayerController>();
                if (_pc == null) return;
            }
            if (_pc.IsCaptured || _pc.ControlsLocked || _pc.IsInCanopy) { _over = 0f; return; }
            if (LevelManager.Instance != null && LevelManager.Instance.Busy) return;
            if (AreaManager.Instance != null && AreaManager.Instance.Busy) return;

            Vector2 pos = _pc.transform.position;
            bool inside = _col.OverlapPoint(pos);
            // Último lugar seguro cerca del agujero: en el suelo, sin brincar y fuera del agujero
            if (!inside && !_pc.IsHopping && !_pc.IsClimbing && ((Vector2)_col.bounds.center - pos).sqrMagnitude < 64f)
            { _lastSafe = pos; _hasSafe = true; }
            bool over = !_pc.IsHopping && inside;
            _over = over ? _over + Time.deltaTime : 0f;
            if (_over >= graceTime) StartCoroutine(FallRoutine());
        }

        IEnumerator FallRoutine()
        {
            _falling = true;
            _over = 0f;
            PlayerController p = _pc;
            p.LockControls(true);
            AudioManager.Instance?.PlayFall();

            // Nico se hunde hacia el centro del agujero
            Transform vis = p.visual;
            Vector3 baseScale = vis != null ? vis.localScale : Vector3.one;
            Vector3 start = p.transform.position;
            Vector3 center = _col.bounds.center;
            float t = 0f;
            while (t < 0.4f)
            {
                t += Time.deltaTime;
                float k = t / 0.4f;
                p.Teleport(Vector3.Lerp(start, new Vector3(center.x, Mathf.Lerp(start.y, center.y, 0.5f), start.z), k * 0.6f));
                if (vis != null) vis.localScale = baseScale * Mathf.Lerp(1f, 0.25f, k);
                yield return null;
            }

            LevelManager lm = LevelManager.Instance;
            bool alive = !costsLife || lm == null || lm.LoseLife("Nico cayó en un agujero del bosque profundo.");
            if (!alive)
            {
                if (vis != null) vis.localScale = baseScale;
                _falling = false;
                yield break; // LevelManager se encarga del Game Over
            }

            var am = AreaManager.Instance;
            if (am != null) yield return am.FadeTo(1f);
            if (vis != null) vis.localScale = baseScale;
            Vector3 back;
            if (_hasSafe)
            {
                // un poco más lejos del borde para no volver a caer
                Vector2 edge = _col.ClosestPoint(_lastSafe);
                Vector2 away = (Vector2)_lastSafe - edge;
                back = (Vector2)_lastSafe + (away.sqrMagnitude > 0.0001f ? away.normalized : Vector2.down) * 0.6f;
            }
            else back = respawnPoint != null ? respawnPoint.position : start + (start - center).normalized * 1.5f;
            p.Respawn(back);
            p.LockControls(true);
            CameraFollow2D.Instance?.SnapToTarget();
            if (am != null) yield return am.FadeTo(0f);

            var ui = FindFirstObjectByType<UIManager>();
            string extra = costsLife ? LevelManager.LivesLeftText() : "¡Espacio dos veces para el doble brinco!";
            ui?.ShowMessage($"{fallMessage} {extra}", 3.2f);
            p.LockControls(false);
            _falling = false;
        }
    }
}
