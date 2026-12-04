using System;
using System.Collections;
using UnityEngine;

namespace Raranes
{
    /// <summary>
    /// Nico en vista superior (estilo Zelda): 8 direcciones + BRINCO.
    /// El brinco es visual (el sprite sube y la sombra se queda en el suelo) y mientras dura
    /// Nico ignora los obstáculos bajos (<see cref="LowObstacle"/>) y no cae de las copas.
    /// Mantiene la API que usan LevelManager, EnemyAI, HideSpot y las pruebas.
    /// Controles: WASD / flechas = moverse | Espacio = brincar | E = interactuar.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movimiento")]
        public float moveSpeed = 5f;
        public float acceleration = 42f;
        public float deceleration = 60f;

        [Header("Brinco")]
        public float hopDuration = 0.5f;
        public float hopHeight = 0.6f;
        public float hopSpeedMultiplier = 1.1f;
        public float hopCooldown = 0.08f;
        public float hopBufferTime = 0.12f;

        [Header("Doble brinco (se desbloquea en el Nivel 2)")]
        public bool allowDoubleJump = false;
        public float doubleHopDuration = 0.4f;
        public float doubleHopHeight = 0.5f;

        [Header("Trepar (lianas del Nivel 2)")]
        public float climbSpeed = 2.8f;

        [Header("Referencias")]
        public SpriteRenderer spriteRenderer;
        public SpriteAnimator animator;
        public Transform visual;
        public Transform shadow;
        public ParticleSystem dust;
        public Transform spawnPoint;

        public bool IsGrounded => !_hopping;
        public bool IsHopping => _hopping;
        public bool IsHidden { get; private set; }
        public bool IsCaptured { get; private set; }
        public bool IsInvulnerable { get; private set; }
        public bool ControlsLocked => _lockCount > 0;
        public int Facing { get; private set; } = 1;
        public Vector2 FacingDir { get; private set; } = Vector2.down;
        public Vector2 Velocity => _rb != null ? _rb.linearVelocity : Vector2.zero;
        public float HopOffset { get; private set; }
        public bool InteractPressed { get; private set; }
        /// <summary>True mientras Nico está trepando una liana.</summary>
        public bool IsClimbing => _climb != null;
        /// <summary>True mientras Nico está arriba, en las copas o en las ramas (Ssspencer no sube).</summary>
        public bool IsInCanopy { get; set; }
        /// <summary>Multiplicador de velocidad del suelo (lodo del pantano). 1 = normal.</summary>
        public float SpeedMultiplier { get; set; } = 1f;
        /// <summary>True durante el empujón de una planta carnívora.</summary>
        public bool IsKnockedBack => _knockTimer > 0f;

        public event Action OnCaptured;
        public event Action OnHopped;
        public event Action OnLanded;

        Rigidbody2D _rb;
        Collider2D _body;
        Vector2 _move;
        HideSpot _currentHide;
        Coroutine _invulnRoutine;
        int _lockCount;
        ClimbZone _climb;
        float _climbBob;

        bool _hopping, _usedDouble, _ignoringLow;
        Vector2 _knock;
        float _knockTimer;
        float _hopTimer, _hopDur, _hopH, _hopStart, _hopCool, _hopBuffer;

        Vector3 _visualBase, _visualScaleBase, _shadowScaleBase;
        Vector3 _squash = Vector3.one;
        Color _tint = Color.white;

        void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _body = GetComponent<Collider2D>();
            if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            if (animator == null) animator = GetComponentInChildren<SpriteAnimator>();
            if (visual == null && spriteRenderer != null) visual = spriteRenderer.transform;

            _rb.gravityScale = 0f;
            _rb.freezeRotation = true;
            _rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            if (visual != null) { _visualBase = visual.localPosition; _visualScaleBase = visual.localScale; }
            if (shadow != null) _shadowScaleBase = shadow.localScale;
        }

        /// <summary>Solo para pruebas automáticas: dirección simulada (null = teclado).</summary>
        public static Vector2? TestMove;
        /// <summary>Solo para pruebas automáticas: simula presionar Espacio en el siguiente cuadro.</summary>
        public static bool TestJumpPressed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetTestInput() { TestMove = null; TestJumpPressed = false; }

        bool CanControl => !IsCaptured && _lockCount == 0 && _knockTimer <= 0f;

        void Update()
        {
            InteractPressed = false;
            float dt = Time.deltaTime;
            if (_hopCool > 0f) _hopCool -= dt;
            if (_hopBuffer > 0f) _hopBuffer -= dt;

            if (CanControl)
            {
                float x = (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) ? 1f : 0f)
                        - (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) ? 1f : 0f);
                float y = (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) ? 1f : 0f)
                        - (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow) ? 1f : 0f);
                _move = Vector2.ClampMagnitude(TestMove ?? new Vector2(x, y), 1f);

                if (Input.GetKeyDown(KeyCode.Space) || TestJumpPressed) _hopBuffer = hopBufferTime;
                TestJumpPressed = false;
                InteractPressed = Input.GetKeyDown(KeyCode.E);

                if (_climb != null)
                {
                    _hopBuffer = 0f;
                    _move = new Vector2(_move.x * 0.25f, _move.y);
                }

                if (_hopBuffer > 0f)
                {
                    if (!_hopping && _hopCool <= 0f) StartHop(hopDuration, hopHeight, false);
                    else if (_hopping && allowDoubleJump && !_usedDouble)
                    {
                        // Si el segundo Espacio llega antes de lo más alto del brinco, el doble brinco
                        // conserva lo que faltaba del primero: así "Espacio x2" rápido nunca acorta el
                        // salto (antes quedaba más corto que un brinco normal y Nico caía al hueco).
                        float remaining = Mathf.Max(0f, _hopDur - _hopTimer);
                        float extra = Mathf.Max(0f, remaining - _hopDur * 0.5f);
                        StartHop(doubleHopDuration + extra, doubleHopHeight, true);
                    }
                }

                if (_move.sqrMagnitude > 0.01f)
                {
                    FacingDir = _move.normalized;
                    if (_move.x > 0.1f) Facing = 1;
                    else if (_move.x < -0.1f) Facing = -1;
                }
            }
            else
            {
                _move = Vector2.zero;
            }

            UpdateHop(dt);
            UpdateVisual(dt);
            UpdateAnimation();
        }

        void FixedUpdate()
        {
            if (IsCaptured) { _rb.linearVelocity = Vector2.zero; return; }
            if (_knockTimer > 0f)
            {
                _knockTimer -= Time.fixedDeltaTime;
                _rb.linearVelocity = _knock * Mathf.Clamp01(_knockTimer / 0.25f + 0.2f);
                return;
            }

            // En el lodo Nico va lento; brincando se despega un poco (sale más rápido)
            float slow = _hopping ? Mathf.Lerp(SpeedMultiplier, 1f, 0.5f) : SpeedMultiplier;
            Vector2 target = _move * moveSpeed * slow * (_hopping ? hopSpeedMultiplier : 1f);
            if (_climb != null)
            {
                // En la liana: despacio y centrado en el tronco
                target = new Vector2(_move.x * climbSpeed + (_climb.CenterX - _rb.position.x) * 6f, _move.y * climbSpeed);
            }
            float rate = target.sqrMagnitude > 0.01f ? acceleration : deceleration;
            if (_hopping) rate *= 0.5f;
            _rb.linearVelocity = Vector2.MoveTowards(_rb.linearVelocity, target, rate * Time.fixedDeltaTime);

            if (!_hopping && _ignoringLow && !OverlapsAnyLow()) SetIgnoreLow(false);
        }

        // ------------------------------------------------------------------ brinco

        void StartHop(float duration, float height, bool isDouble)
        {
            _hopStart = _hopping ? HopOffset : 0f;
            _hopping = true;
            _hopTimer = 0f;
            _hopDur = duration;
            _hopH = height;
            _hopBuffer = 0f;
            SetIgnoreLow(true);
            _squash = new Vector3(0.85f, 1.15f, 1f);
            if (isDouble) _usedDouble = true;
            else { _usedDouble = false; if (dust != null) dust.Play(); }
            // Impulso al despegar: si Nico brinca desde parado (o casi) con una dirección presionada,
            // sale ya a velocidad de brinco. En el aire acelera a la mitad y antes no alcanzaba los huecos.
            if (_rb != null && _move.sqrMagnitude > 0.01f && _climb == null)
            {
                float slow = Mathf.Lerp(SpeedMultiplier, 1f, 0.5f);
                Vector2 launch = _move * moveSpeed * slow * hopSpeedMultiplier;
                if (Vector2.Dot(_rb.linearVelocity, _move.normalized) < launch.magnitude)
                    _rb.linearVelocity = launch;
            }
            AudioManager.Instance?.PlayJump();
            OnHopped?.Invoke();
        }

        void UpdateHop(float dt)
        {
            if (!_hopping) { HopOffset = 0f; return; }
            _hopTimer += dt;
            float t = Mathf.Clamp01(_hopTimer / _hopDur);
            HopOffset = _hopStart * (1f - t) + 4f * _hopH * t * (1f - t);
            if (t >= 1f)
            {
                _hopping = false;
                HopOffset = 0f;
                _hopCool = hopCooldown;
                if (!OverlapsAnyLow()) SetIgnoreLow(false);
                _squash = new Vector3(1.2f, 0.82f, 1f);
                if (dust != null) dust.Play();
                AudioManager.Instance?.PlayLand();
                OnLanded?.Invoke();
            }
        }

        void SetIgnoreLow(bool ignore)
        {
            if (_body == null) return;
            _ignoringLow = ignore;
            var list = LowObstacle.All;
            for (int i = 0; i < list.Count; i++)
                if (list[i] != null) Physics2D.IgnoreCollision(_body, list[i], ignore);
        }

        bool OverlapsAnyLow()
        {
            if (_body == null) return false;
            var list = LowObstacle.All;
            for (int i = 0; i < list.Count; i++)
            {
                var c = list[i];
                if (c == null || !c.enabled || !c.gameObject.activeInHierarchy) continue;
                if (Physics2D.Distance(_body, c).isOverlapped) return true;
            }
            return false;
        }

        // ------------------------------------------------------------------ visual

        void UpdateVisual(float dt)
        {
            if (visual != null)
            {
                visual.localPosition = _visualBase + new Vector3(0f, HopOffset, 0f);
                _squash = Vector3.Lerp(_squash, Vector3.one, dt * 12f);
                Vector3 s = _squash;
                bool idle = !_hopping && _rb.linearVelocity.sqrMagnitude < 0.05f && !IsCaptured;
                if (_climb != null && _rb.linearVelocity.sqrMagnitude > 0.05f)
                {
                    _climbBob += dt * 9f;
                    s.x *= 1f + Mathf.Sin(_climbBob) * 0.06f;
                    s.y *= 1f - Mathf.Sin(_climbBob) * 0.04f;
                }
                else if (idle)
                {
                    float b = Mathf.Sin(Time.time * 2.4f) * 0.025f;
                    s.x *= 1f - b * 0.5f; s.y *= 1f + b;
                }
                visual.localScale = Vector3.Scale(_visualScaleBase, s);
            }
            if (shadow != null)
                shadow.localScale = _shadowScaleBase * (1f - Mathf.Clamp01(HopOffset / 1.2f) * 0.45f);

            if (spriteRenderer != null)
            {
                spriteRenderer.flipX = Facing < 0;
                Color c = _tint;
                if (IsHidden) c.a *= 0.55f;
                spriteRenderer.color = c;
            }
        }

        void UpdateAnimation()
        {
            if (animator == null) return;
            if (IsCaptured || _knockTimer > 0f) { animator.Play("Hurt"); return; }
            if (_hopping) { animator.Play(_hopTimer / Mathf.Max(0.01f, _hopDur) < 0.5f ? "Jump" : "Fall"); return; }
            if (IsHidden && _rb.linearVelocity.sqrMagnitude < 0.05f) { animator.Play("Hide"); return; }
            if (_rb.linearVelocity.sqrMagnitude > 0.05f) { animator.Play("Walk"); return; }
            animator.Play("Idle");
        }

        // ------------------------------------------------------------------ API pública

        /// <summary>Lo llama <see cref="ClimbZone"/> al entrar/salir de una liana.</summary>
        public void SetClimb(ClimbZone zone, bool inside)
        {
            if (inside) { _climb = zone; _hopping = false; HopOffset = 0f; }
            else if (_climb == zone) _climb = null;
        }

        /// <summary>Color base de Nico (por ejemplo, más oscuro dentro de la madriguera).</summary>
        public void SetTint(Color c) => _tint = c;

        /// <summary>Bloquea/desbloquea los controles (diálogos, transiciones, caídas).</summary>
        public void LockControls(bool locked)
        {
            _lockCount = Mathf.Max(0, _lockCount + (locked ? 1 : -1));
            if (locked) { _move = Vector2.zero; if (_rb != null) _rb.linearVelocity = Vector2.zero; }
        }

        public void SetHidden(bool hidden, HideSpot spot)
        {
            if (IsCaptured) return;
            if (hidden) { _currentHide = spot; IsHidden = true; }
            else if (_currentHide == spot) { _currentHide = null; IsHidden = false; }
        }

        public bool TryCapture()
        {
            if (IsCaptured || IsHidden || IsInvulnerable) return false;
            IsCaptured = true;
            _move = Vector2.zero;
            _hopping = false; HopOffset = 0f;
            if (_rb != null) _rb.linearVelocity = Vector2.zero;
            if (animator != null) animator.Play("Hurt", true);
            OnCaptured?.Invoke();
            return true;
        }

        /// <summary>Mueve a Nico a una posición sin contar como captura (teletransporte, caída).</summary>
        public void Teleport(Vector3 position)
        {
            transform.position = position;
            if (_rb != null) { _rb.position = position; _rb.linearVelocity = Vector2.zero; }
            _hopping = false; HopOffset = 0f;
            if (_ignoringLow && !OverlapsAnyLow()) SetIgnoreLow(false);
        }

        /// <summary>
        /// Empujón (mordida de una planta): Nico sale despedido un instante y queda invulnerable.
        /// </summary>
        public void Knockback(Vector2 velocity, float duration = 0.3f, float invulnerable = 1.6f)
        {
            _knock = velocity;
            _knockTimer = duration;
            _move = Vector2.zero;
            if (animator != null) animator.Play("Hurt", true);
            StopInvulnerability();
            _invulnRoutine = StartCoroutine(InvulnerabilityRoutine(invulnerable));
        }

        public void Respawn(Vector3 position)
        {
            StopInvulnerability();
            Teleport(position);
            _knockTimer = 0f;
            SpeedMultiplier = 1f;
            IsCaptured = false;
            IsHidden = false;
            _currentHide = null;
            _lockCount = 0;
            if (animator != null) animator.Play("Idle", true);
            _invulnRoutine = StartCoroutine(InvulnerabilityRoutine(1.6f));
        }

        IEnumerator InvulnerabilityRoutine(float duration)
        {
            IsInvulnerable = true;
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                if (spriteRenderer != null) spriteRenderer.enabled = Mathf.FloorToInt(t * 12f) % 2 == 0;
                yield return null;
            }
            if (spriteRenderer != null) spriteRenderer.enabled = true;
            IsInvulnerable = false;
            _invulnRoutine = null;
        }

        void StopInvulnerability()
        {
            if (_invulnRoutine != null) StopCoroutine(_invulnRoutine);
            _invulnRoutine = null;
            IsInvulnerable = false;
            if (spriteRenderer != null) spriteRenderer.enabled = true;
        }

        void OnDisable()
        {
            if (_rb != null) _rb.linearVelocity = Vector2.zero;
        }
    }
}
