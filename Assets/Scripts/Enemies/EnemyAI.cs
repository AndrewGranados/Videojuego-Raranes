using UnityEngine;

namespace Raranes
{
    public enum EnemyState { Patrol, Alert, Chase, Search, Return, Recovering }

    /// <summary>
    /// Ssspencer en vista superior. Vive en un territorio circular (su árbol) y no sale de él.
    /// Patrulla entre puntos → si ve a Nico (cerca, dentro del territorio y sin esconderse) sisea
    /// (Alerta) → lo persigue → si lo pierde, busca en el último lugar donde lo vio → regresa.
    /// Mantiene los campos que usan las factories y la validación del proyecto.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class EnemyAI : MonoBehaviour
    {
        [Header("Referencias")]
        public Transform player;
        public SpriteRenderer spriteRenderer;
        public SpriteAnimator animator;
        public Transform visionOrigin;
        public Collider2D bodyCollider;

        [Header("Capas (compatibilidad)")]
        public LayerMask groundLayer;
        public LayerMask obstacleLayer;

        [Header("Territorio y patrulla")]
        public Vector2 territoryCenter;
        public Vector2[] patrolPoints;
        public float patrolSpeed = 1.3f;
        public float chaseSpeed = 2.7f;
        [Tooltip("Compatibilidad con la versión lateral")]
        public float patrolLeftX = 18f;
        public float patrolRightX = 26f;
        public Vector2 patrolOrigin;

        [Header("Detección")]
        public float detectionRange = 5.5f;
        public float fieldOfView = 360f;
        public float loseInterestTime = 2.0f;
        public float chaseDuration = 7f;
        public float searchTime = 1.8f;
        public float captureDistance = 0.9f;
        public float captureCooldown = 2.5f;
        [Tooltip("Radio del territorio: Ssspencer no persigue fuera de él")]
        public float leashRange = 9f;
        public float alertTime = 0.55f;

        public EnemyState State => _state;
        public bool IsChasing => _state == EnemyState.Chase || _state == EnemyState.Alert;

        Rigidbody2D _rb;
        PlayerController _pc;
        EnemyState _state = EnemyState.Patrol;
        int _patrolIndex;
        float _stateTimer, _chaseTimer, _lastSeenTime, _captureTimer, _waitTimer;
        Vector2 _lastSeenPos;
        float _moveSfxTimer, _ambientTimer = 3f;
        bool _facingRight = true;
        Vector2 _homePos;

        void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            if (animator == null) animator = GetComponentInChildren<SpriteAnimator>();
            _rb.gravityScale = 0f;
            _rb.freezeRotation = true;
            _rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            _homePos = transform.position;
            if (territoryCenter == Vector2.zero) territoryCenter = _homePos;
        }

        void Start()
        {
            if (player == null)
            {
                GameObject go = GameObject.FindGameObjectWithTag("Player");
                if (go != null) player = go.transform;
            }
            if (player != null) _pc = player.GetComponent<PlayerController>();
            if (player != null && bodyCollider != null)
                foreach (var c in player.GetComponents<Collider2D>()) Physics2D.IgnoreCollision(bodyCollider, c, true);
            if (patrolPoints == null || patrolPoints.Length == 0)
                patrolPoints = new[] { territoryCenter + new Vector2(-3f, -1f), territoryCenter + new Vector2(3f, -1.5f), territoryCenter + new Vector2(2f, 2f) };
        }

        public void ResetToPatrol()
        {
            if (_rb == null) _rb = GetComponent<Rigidbody2D>();
            transform.position = _homePos;
            _rb.position = _homePos;
            _rb.linearVelocity = Vector2.zero;
            _state = EnemyState.Patrol;
            _stateTimer = 0f;
            _captureTimer = 0f;
            AudioManager.Instance?.SetTension(0f);
        }

        // ------------------------------------------------------------------ IA

        void Update()
        {
            if (_pc == null && player != null) _pc = player.GetComponent<PlayerController>();
            _stateTimer += Time.deltaTime;
            if (_captureTimer > 0f) _captureTimer -= Time.deltaTime;

            bool sees = CanSeePlayer();
            if (sees) { _lastSeenPos = player.position; _lastSeenTime = Time.time; }

            switch (_state)
            {
                case EnemyState.Patrol:
                case EnemyState.Return:
                    if (sees && _captureTimer <= 0f) Enter(EnemyState.Alert);
                    break;
                case EnemyState.Alert:
                    if (_stateTimer >= alertTime) Enter(sees ? EnemyState.Chase : EnemyState.Search);
                    break;
                case EnemyState.Chase:
                    _chaseTimer += Time.deltaTime;
                    bool lost = !sees && Time.time - _lastSeenTime > loseInterestTime;
                    bool hidden = _pc != null && _pc.IsHidden;
                    if (hidden || lost || _chaseTimer > chaseDuration || !InTerritory(player.position, 0.5f))
                        Enter(EnemyState.Search);
                    else TryCapture();
                    break;
                case EnemyState.Search:
                    if (sees && !(_pc != null && _pc.IsHidden)) Enter(EnemyState.Alert);
                    else if (_stateTimer > searchTime + 2.5f) Enter(EnemyState.Return);
                    break;
                case EnemyState.Recovering:
                    if (_stateTimer > 1.2f) Enter(EnemyState.Return);
                    break;
            }

            UpdateAudio();
            UpdateAnimation();
        }

        void FixedUpdate()
        {
            Vector2 pos = _rb.position;
            Vector2 target = pos;
            float speed = 0f;

            switch (_state)
            {
                case EnemyState.Patrol:
                    target = patrolPoints[_patrolIndex];
                    speed = patrolSpeed;
                    if (Vector2.Distance(pos, target) < 0.3f)
                    {
                        _waitTimer += Time.fixedDeltaTime;
                        speed = 0f;
                        if (_waitTimer > 1.1f) { _waitTimer = 0f; _patrolIndex = (_patrolIndex + 1) % patrolPoints.Length; }
                    }
                    break;
                case EnemyState.Chase:
                    if (player != null) target = ClampToTerritory(player.position);
                    speed = chaseSpeed;
                    break;
                case EnemyState.Search:
                    target = ClampToTerritory(_lastSeenPos);
                    speed = patrolSpeed * 1.2f;
                    if (Vector2.Distance(pos, target) < 0.35f) speed = 0f;
                    break;
                case EnemyState.Return:
                    target = patrolPoints[_patrolIndex];
                    speed = patrolSpeed * 1.1f;
                    if (Vector2.Distance(pos, target) < 0.4f) _state = EnemyState.Patrol;
                    break;
            }

            Vector2 delta = target - pos;
            Vector2 desired = delta.sqrMagnitude > 0.0025f ? delta.normalized * speed : Vector2.zero;
            _rb.linearVelocity = Vector2.MoveTowards(_rb.linearVelocity, desired, 18f * Time.fixedDeltaTime);
            if (_rb.linearVelocity.x > 0.05f) _facingRight = true;
            else if (_rb.linearVelocity.x < -0.05f) _facingRight = false;
        }

        void Enter(EnemyState s)
        {
            _state = s;
            _stateTimer = 0f;
            if (s == EnemyState.Alert) { AudioManager.Instance?.PlaySnakeAlert(); AudioManager.Instance?.PlayDetect(); }
            if (s == EnemyState.Chase) { _chaseTimer = 0f; AudioManager.Instance?.PlaySnakeChase(); }
            if (s == EnemyState.Return) _patrolIndex = NearestPatrolIndex();
        }

        bool CanSeePlayer()
        {
            if (player == null || _pc == null) return false;
            if (_pc.IsHidden || _pc.IsCaptured || _pc.IsInvulnerable) return false;
            if (!InTerritory(player.position, 1.5f)) return false;
            float range = _state == EnemyState.Chase ? detectionRange * 1.4f : detectionRange;
            return Vector2.Distance(transform.position, player.position) <= range;
        }

        void TryCapture()
        {
            if (player == null || _pc == null || _captureTimer > 0f) return;
            if (Vector2.Distance(transform.position, player.position) > captureDistance) return;
            if (_pc.IsHopping && _pc.HopOffset > 0.35f) return; // brincando muy alto lo esquiva
            if (_pc.TryCapture())
            {
                AudioManager.Instance?.PlaySnakeCapture();
                CameraFollow2D.Instance?.Shake(0.25f, 0.3f);
                _captureTimer = captureCooldown;
                if (animator != null) animator.Play("Capture", true);
                Enter(EnemyState.Recovering);
            }
        }

        bool InTerritory(Vector2 p, float margin) => Vector2.Distance(p, territoryCenter) <= leashRange + margin;

        Vector2 ClampToTerritory(Vector2 p)
        {
            Vector2 d = p - territoryCenter;
            return d.magnitude > leashRange ? territoryCenter + d.normalized * leashRange : p;
        }

        int NearestPatrolIndex()
        {
            int best = 0; float bd = float.MaxValue;
            for (int i = 0; i < patrolPoints.Length; i++)
            {
                float d = Vector2.Distance(transform.position, patrolPoints[i]);
                if (d < bd) { bd = d; best = i; }
            }
            return best;
        }

        // ------------------------------------------------------------------ audio y animación

        void UpdateAudio()
        {
            var am = AudioManager.Instance;
            if (am == null || player == null) return;
            float dist = Vector2.Distance(transform.position, player.position);
            float near = Mathf.Clamp01(1f - (dist - 2f) / 10f);
            float tension = IsChasing ? 1f : near * 0.7f;
            if (_pc != null && _pc.IsHidden) tension *= 0.5f;
            am.SetTension(tension);

            float vol = Mathf.Clamp01(1f - dist / 14f);
            if (_rb.linearVelocity.sqrMagnitude > 0.1f && vol > 0.05f)
            {
                _moveSfxTimer -= Time.deltaTime;
                if (_moveSfxTimer <= 0f) { am.PlaySnakeMove(vol); _moveSfxTimer = IsChasing ? 0.45f : 0.9f; }
            }
            _ambientTimer -= Time.deltaTime;
            if (_ambientTimer <= 0f && vol > 0.1f) { am.PlaySnakeAmbient(vol); _ambientTimer = Random.Range(4f, 7f); }
        }

        void UpdateAnimation()
        {
            if (spriteRenderer != null) spriteRenderer.flipX = !_facingRight;
            if (animator == null) return;
            switch (_state)
            {
                case EnemyState.Alert: animator.Play("Alert"); break;
                case EnemyState.Chase: animator.Play("Chase"); break;
                case EnemyState.Recovering: animator.Play("Capture"); break;
                default: animator.Play("Patrol"); break;
            }
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.4f, 0.2f, 0.6f);
            Vector2 c = territoryCenter == Vector2.zero ? (Vector2)transform.position : territoryCenter;
            Gizmos.DrawWireSphere(c, leashRange);
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionRange);
        }
    }
}
