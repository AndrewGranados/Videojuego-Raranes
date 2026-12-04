using System.Collections;
using UnityEngine;

namespace Raranes
{
    /// <summary>
    /// Agua del pantano (Nivel 3): Nico no sabe nadar. Solo puede pisar nenúfares, troncos
    /// y piedras (<see cref="CanopyDeck"/> dentro del agua) o pasar brincando. Si pisa el agua,
    /// se hunde: pierde una vida y vuelve al último nenúfar o a la orilla, con sus manzanas.
    /// A Ssspencer el agua no le importa: nada y sale de ella.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class WaterZone : MonoBehaviour
    {
        public float graceTime = 0.12f;
        public string[] fallMessages =
        {
            "¡Splash! Nico no sabe nadar. Brinca de nenúfar en nenúfar.",
            "¡Splash! El agua del pantano es muy honda...",
            "¡Splash! Los nenúfares viejos se hunden si te quedas parado en ellos."
        };

        Collider2D _col;
        PlayerController _pc;
        Vector3 _lastSafe;
        bool _hasSafe;
        float _wet;
        bool _falling;
        int _falls;
        readonly Collider2D[] _hits = new Collider2D[16];

        public bool PlayerSinking => _falling;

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
            if (_pc.IsCaptured || _pc.ControlsLocked || _pc.IsClimbing) { _wet = 0f; return; }
            if (LevelManager.Instance != null && LevelManager.Instance.Busy) return;
            if (AreaManager.Instance != null && AreaManager.Instance.Busy) return;

            Vector2 pos = _pc.transform.position;
            if (!_col.OverlapPoint(pos))
            {
                // en la orilla: si se cae, vuelve aquí (solo cerca del agua)
                if (!_pc.IsHopping && ((Vector2)_col.ClosestPoint(pos) - pos).sqrMagnitude < 9f)
                { _lastSafe = pos; _hasSafe = true; }
                _wet = 0f;
                return;
            }

            CanopyDeck pad = PadUnder(pos);
            if (pad != null)
            {
                _lastSafe = pad.SafePosition; _hasSafe = true; _wet = 0f;
                return;
            }
            if (_pc.IsHopping) { _wet = 0f; return; }

            _wet += Time.deltaTime;
            if (_wet >= graceTime) StartCoroutine(SinkRoutine());
        }

        CanopyDeck PadUnder(Vector2 p)
        {
            var filter = ContactFilter2D.noFilter;
            filter.useTriggers = true;
            int n = Physics2D.OverlapPoint(p, filter, _hits);
            for (int i = 0; i < n; i++)
            {
                var d = _hits[i] != null && _hits[i].enabled ? _hits[i].GetComponent<CanopyDeck>() : null;
                if (d != null) return d;
            }
            return null;
        }

        IEnumerator SinkRoutine()
        {
            _falling = true;
            PlayerController p = _pc;
            p.LockControls(true);
            AudioManager.Instance?.PlayFall();

            Transform vis = p.visual;
            Vector3 baseScale = vis != null ? vis.localScale : Vector3.one;
            Vector3 basePos = vis != null ? vis.localPosition : Vector3.zero;
            float t = 0f;
            while (t < 0.5f)
            {
                t += Time.deltaTime;
                float k = t / 0.5f;
                if (vis != null)
                {
                    vis.localScale = new Vector3(baseScale.x * Mathf.Lerp(1f, 0.8f, k), baseScale.y * Mathf.Lerp(1f, 0.2f, k), baseScale.z);
                    vis.localPosition = basePos + Vector3.down * 0.3f * k;
                }
                yield return null;
            }

            LevelManager lm = LevelManager.Instance;
            bool alive = lm == null || lm.LoseLife("Nico cayó al agua del pantano.");
            if (vis != null) { vis.localScale = baseScale; vis.localPosition = basePos; }
            if (!alive)
            {
                _falling = false;
                yield break; // LevelManager se encarga del Game Over
            }

            var am = AreaManager.Instance;
            if (am != null) yield return am.FadeTo(1f);
            Vector3 back = _hasSafe ? _lastSafe : p.spawnPoint != null ? p.spawnPoint.position : p.transform.position;
            if (_hasSafe && !_col.OverlapPoint(back))
            {
                // un poco más lejos de la orilla para no volver a caer
                Vector2 edge = _col.ClosestPoint(back);
                Vector2 away = (Vector2)back - edge;
                back = (Vector2)back + (away.sqrMagnitude > 0.0001f ? away.normalized : Vector2.down) * 0.6f;
            }
            p.Respawn(back);
            p.LockControls(true);
            CameraFollow2D.Instance?.SnapToTarget();
            if (am != null) yield return am.FadeTo(0f);

            var ui = FindFirstObjectByType<UIManager>();
            ui?.ShowMessage($"{fallMessages[Mathf.Min(_falls, fallMessages.Length - 1)]} {LevelManager.LivesLeftText()}", 3.2f);
            _falls++;
            p.LockControls(false);
            _wet = 0f;
            _falling = false;
        }
    }
}
