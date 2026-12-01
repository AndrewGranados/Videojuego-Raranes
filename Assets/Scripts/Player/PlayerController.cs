using System;
using System.Collections;
using UnityEngine;

namespace Raranes
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movimiento")]
        public float moveSpeed = 6f;
        public float acceleration = 70f;
        public float deceleration = 95f;
        [Range(0f, 1f)] public float airControl = 0.65f;
        public float jumpForce = 11.5f;
        public float gravityScale = 3f;
        public float maxFallSpeed = 20f;
        public float coyoteTime = 0.1f;
        public float jumpBufferTime = 0.12f;

        [Header("Suelo")]
        public Transform groundCheck;
        public float groundCheckRadius = 0.14f;
        public LayerMask groundLayer;

        [Header("Referencias")]
        public SpriteRenderer spriteRenderer;
        public SpriteAnimator animator;
        public Transform spawnPoint;

        public bool IsGrounded { get; private set; }
        public bool IsHidden { get; private set; }
        public bool IsCaptured { get; private set; }
        public bool IsInvulnerable { get; private set; }
        public int Facing { get; private set; } = 1;

        public event Action OnCaptured;

        Rigidbody2D _rb;
        float _moveInput;
        float _jumpBuffer;
        float _coyote;
        bool _wasGrounded;
        HideSpot _currentHide;
        Coroutine _invulnRoutine;

        void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            if (animator == null) animator = GetComponent<SpriteAnimator>();

            _rb.gravityScale = gravityScale;
            _rb.freezeRotation = true;
            _rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }

        void Update()
        {
            if (IsCaptured) return;

            float left = (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) ? 1f : 0f;
            float right = (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) ? 1f : 0f;
            _moveInput = right - left;

            if (_moveInput > 0.01f) Facing = 1;
            else if (_moveInput < -0.01f) Facing = -1;

            if (spriteRenderer != null) spriteRenderer.flipX = Facing < 0;

            bool jumpPressed = Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.Space);
            if (jumpPressed) _jumpBuffer = jumpBufferTime;
            if (_jumpBuffer > 0f) _jumpBuffer -= Time.deltaTime;

            UpdateAnimation();
        }

        void FixedUpdate()
        {
            if (IsCaptured) return;

            Vector2 feet = groundCheck != null ? (Vector2)groundCheck.position : (Vector2)transform.position;
            IsGrounded = Physics2D.OverlapCircle(feet, groundCheckRadius, groundLayer) && _rb.linearVelocity.y <= 0.2f;

            if (IsGrounded) _coyote = coyoteTime;
            else if (_coyote > 0f) _coyote -= Time.fixedDeltaTime;

            if (_jumpBuffer > 0f && _coyote > 0f)
            {
                _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, jumpForce);
                _jumpBuffer = 0f;
                _coyote = 0f;
                AudioManager.Instance?.PlayJump();
            }

            float target = _moveInput * moveSpeed;
            float accel = IsGrounded
                ? (Mathf.Abs(target) > 0.01f ? acceleration : deceleration)
                : acceleration * airControl;

            float newX = Mathf.MoveTowards(_rb.linearVelocity.x, target, accel * Time.fixedDeltaTime);
            float vy = _rb.linearVelocity.y;
            if (vy < -maxFallSpeed) vy = -maxFallSpeed;
            _rb.linearVelocity = new Vector2(newX, vy);

            if (!_wasGrounded && IsGrounded && Mathf.Abs(_rb.linearVelocity.y) < 0.1f)
                AudioManager.Instance?.PlayLand();

            _wasGrounded = IsGrounded;
        }

        void UpdateAnimation()
        {
            if (animator == null) return;

            if (IsCaptured) { animator.Play("Hurt"); return; }
            if (IsHidden) { animator.Play("Hide"); return; }
            if (!IsGrounded) { animator.Play(_rb.linearVelocity.y > 0.1f ? "Jump" : "Fall"); return; }
            if (Mathf.Abs(_rb.linearVelocity.x) > 0.2f) { animator.Play("Walk"); return; }
            animator.Play("Idle");
        }

        public void SetHidden(bool hidden, HideSpot spot)
        {
            if (IsCaptured) return;

            if (hidden)
            {
                _currentHide = spot;
                IsHidden = true;
                if (spriteRenderer != null) spriteRenderer.color = new Color(1f, 1f, 1f, 0.55f);
                if (animator != null) animator.Play("Hide", true);
            }
            else if (_currentHide == spot)
            {
                _currentHide = null;
                IsHidden = false;
                if (spriteRenderer != null) spriteRenderer.color = Color.white;
            }
        }

        public bool TryCapture()
        {
            if (IsCaptured || IsHidden || IsInvulnerable) return false;

            IsCaptured = true;
            _moveInput = 0f;
            if (_rb != null) _rb.linearVelocity = Vector2.zero;
            if (animator != null) animator.Play("Hurt", true);
            if (spriteRenderer != null) spriteRenderer.color = Color.white;
            OnCaptured?.Invoke();
            return true;
        }

        public void Respawn(Vector3 position)
        {
            StopInvulnerability();
            transform.position = position;
            if (_rb != null) _rb.linearVelocity = Vector2.zero;

            IsCaptured = false;
            IsHidden = false;
            _currentHide = null;
            if (spriteRenderer != null) spriteRenderer.color = Color.white;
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
                if (spriteRenderer != null)
                    spriteRenderer.enabled = Mathf.FloorToInt(t * 12f) % 2 == 0;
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
