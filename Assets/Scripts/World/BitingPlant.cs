using UnityEngine;

namespace Raranes
{
    /// <summary>
    /// Planta carnívora del pantano (Nivel 3). Repite siempre el mismo ciclo:
    /// cerrada (se puede pasar) → tiembla y se abre (aviso) → MUERDE.
    /// Si Nico está a su alcance mientras muerde, pierde una vida y sale despedido.
    /// El jugador observa el ritmo y pasa cuando está cerrada.
    /// </summary>
    public class BitingPlant : MonoBehaviour
    {
        public SpriteRenderer spriteRenderer;
        public Sprite closedSprite;
        public Sprite openSprite;
        [Tooltip("Alcance de la mordida, desde la boca")]
        public float reach = 1.15f;
        public Vector2 mouthOffset = new Vector2(0f, 0.6f);
        public float closedTime = 2.2f;
        public float warnTime = 0.7f;
        public float biteTime = 0.9f;
        [Tooltip("Desfase del ciclo (para que las plantas no muerdan todas a la vez)")]
        public float phase = 0f;
        [TextArea] public string biteMessage = "¡Auch! Una planta carnívora mordió a Nico.";

        enum State { Closed, Warning, Biting }
        State _state;
        float _timer;
        PlayerController _pc;
        Vector3 _baseScale, _basePos;

        public bool IsBiting => _state == State.Biting;
        public Vector2 Mouth => (Vector2)transform.position + mouthOffset;

        void Awake()
        {
            if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            if (spriteRenderer != null) { _baseScale = spriteRenderer.transform.localScale; _basePos = spriteRenderer.transform.localPosition; }
            float cycle = closedTime + warnTime + biteTime;
            _timer = Mathf.Repeat(phase, cycle);
            _state = State.Closed;
            Advance(0f);
        }

        void Update()
        {
            Advance(Time.deltaTime);
            Animate();
            if (_state == State.Biting) TryBite();
        }

        void Advance(float dt)
        {
            _timer += dt;
            float cycle = closedTime + warnTime + biteTime;
            if (_timer >= cycle) _timer -= cycle;
            State s = _timer < closedTime ? State.Closed : _timer < closedTime + warnTime ? State.Warning : State.Biting;
            if (s != _state)
            {
                _state = s;
                if (spriteRenderer != null) spriteRenderer.sprite = s == State.Biting && openSprite != null ? openSprite : closedSprite;
            }
        }

        void Animate()
        {
            if (spriteRenderer == null) return;
            Transform t = spriteRenderer.transform;
            switch (_state)
            {
                case State.Closed:
                    float b = Mathf.Sin(Time.time * 2f + phase) * 0.03f;
                    t.localScale = new Vector3(_baseScale.x * (1f - b), _baseScale.y * (1f + b), _baseScale.z);
                    t.localPosition = _basePos;
                    spriteRenderer.color = Color.white;
                    break;
                case State.Warning:
                    float k = (_timer - closedTime) / Mathf.Max(0.01f, warnTime);
                    t.localPosition = _basePos + new Vector3(Mathf.Sin(Time.time * 45f) * 0.05f * k, 0f, 0f);
                    t.localScale = _baseScale * (1f + 0.12f * k);
                    spriteRenderer.color = Color.Lerp(Color.white, new Color(1f, 0.7f, 0.75f), k);
                    break;
                case State.Biting:
                    t.localPosition = _basePos;
                    t.localScale = _baseScale * 1.15f;
                    spriteRenderer.color = new Color(1f, 0.82f, 0.85f);
                    break;
            }
        }

        void TryBite()
        {
            if (_pc == null) { _pc = FindFirstObjectByType<PlayerController>(); if (_pc == null) return; }
            if (_pc.IsCaptured || _pc.IsInvulnerable || _pc.ControlsLocked || _pc.IsHidden) return;
            if (LevelManager.Instance != null && LevelManager.Instance.Busy) return;
            if (AreaManager.Instance != null && AreaManager.Instance.Busy) return;
            Vector2 p = _pc.transform.position;
            if ((p - Mouth).sqrMagnitude > reach * reach) return;

            AudioManager.Instance?.PlayHurt();
            CameraFollow2D.Instance?.Shake(0.15f, 0.2f);
            LevelManager lm = LevelManager.Instance;
            bool alive = lm == null || lm.LoseLife("Una planta carnívora mordió a Nico.");
            if (!alive) return;
            Vector2 away = p - Mouth;
            if (away.sqrMagnitude < 0.0001f) away = Vector2.down;
            _pc.Knockback(away.normalized * 7f);
            FindFirstObjectByType<UIManager>()?.ShowMessage($"{biteMessage} {LevelManager.LivesLeftText()}", 2.8f);
        }
    }
}
