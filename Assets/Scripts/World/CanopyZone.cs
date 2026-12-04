using System.Collections;
using UnityEngine;

namespace Raranes
{
    /// <summary>
    /// Zona de las copas de los árboles. Si Nico pisa fuera de un <see cref="CanopyDeck"/>
    /// sin estar brincando, cae al suelo del bosque: pierde una vida y, si le quedan,
    /// vuelve al último tablón seguro conservando sus manzanas.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class CanopyZone : MonoBehaviour
    {
        public float graceTime = 0.12f;
        public string[] fallMessages =
        {
            "¡Uy! Nico cayó de las copas. Brinca (Espacio) los huecos entre tablones.",
            "Las ramas son traicioneras... ¡con cuidado!",
            "Fuera de los tablones solo hay hojas."
        };

        PlayerController _player;
        Vector3 _lastSafe;
        bool _hasSafe;
        float _offDeck;
        bool _falling;
        int _falls;
        readonly Collider2D[] _hits = new Collider2D[16];

        void OnTriggerEnter2D(Collider2D other)
        {
            var pc = other.GetComponent<PlayerController>();
            if (pc == null) return;
            _player = pc;
            pc.IsInCanopy = true;
            // En las copas Nico se dibuja por encima de todo lo que está en el suelo
            var ys = pc.GetComponent<YSort>();
            if (ys != null) ys.offset = 6000;
        }

        void OnTriggerExit2D(Collider2D other)
        {
            var pc = other.GetComponent<PlayerController>();
            if (pc == null || pc != _player) return;
            pc.IsInCanopy = false;
            var ys = pc.GetComponent<YSort>();
            if (ys != null) ys.offset = 0;
            _player = null; _offDeck = 0f;
        }

        void Update()
        {
            if (_player == null || _falling || _player.IsCaptured) return;
            if (AreaManager.Instance != null && AreaManager.Instance.Busy) return;
            if (LevelManager.Instance != null && LevelManager.Instance.Busy) return;

            CanopyDeck deck = DeckUnder(_player.transform.position);
            if (deck != null)
            {
                _lastSafe = deck.SafePosition; _hasSafe = true; _offDeck = 0f;
                return;
            }
            if (_player.IsHopping) { _offDeck = 0f; return; }

            _offDeck += Time.deltaTime;
            if (_offDeck >= graceTime) StartCoroutine(FallRoutine());
        }

        CanopyDeck DeckUnder(Vector2 p)
        {
            var filter = ContactFilter2D.noFilter;
            filter.useTriggers = true;
            int n = Physics2D.OverlapPoint(p, filter, _hits);
            for (int i = 0; i < n; i++)
            {
                var d = _hits[i] != null ? _hits[i].GetComponent<CanopyDeck>() : null;
                if (d != null) return d;
            }
            return null;
        }

        IEnumerator FallRoutine()
        {
            _falling = true;
            PlayerController p = _player;
            p.LockControls(true);
            AudioManager.Instance?.PlayFall();

            Transform vis = p.visual;
            Vector3 baseScale = vis != null ? vis.localScale : Vector3.one;
            float t = 0f;
            while (t < 0.45f)
            {
                t += Time.deltaTime;
                if (vis != null) vis.localScale = baseScale * Mathf.Lerp(1f, 0.35f, t / 0.45f);
                yield return null;
            }
            // Caer de las copas cuesta una vida (las manzanas se conservan)
            LevelManager lm = LevelManager.Instance;
            bool alive = lm == null || lm.LoseLife("Nico cayó de las copas de los árboles.");
            if (!alive)
            {
                if (vis != null) vis.localScale = baseScale;
                _falling = false;
                yield break; // LevelManager se encarga del Game Over (deja los controles bloqueados)
            }

            var am = AreaManager.Instance;
            if (am != null) yield return am.FadeTo(1f);
            if (vis != null) vis.localScale = baseScale;
            if (_hasSafe) { p.Respawn(_lastSafe); p.LockControls(true); } // parpadeo de invulnerabilidad
            CameraFollow2D.Instance?.SnapToTarget();
            if (am != null) yield return am.FadeTo(0f);

            var ui = FindFirstObjectByType<UIManager>();
            ui?.ShowMessage($"{fallMessages[Mathf.Min(_falls, fallMessages.Length - 1)]} {LevelManager.LivesLeftText()}", 3.2f);
            _falls++;
            p.LockControls(false);
            _offDeck = 0f;
            _falling = false;
        }
    }
}
