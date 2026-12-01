using UnityEngine;

namespace Raranes
{
    public enum EnemyState { Patrol, Alert, Chase, Search, Return, Recovering }

    [RequireComponent(typeof(Rigidbody2D))]
    public class EnemyAI : MonoBehaviour
    {
        [Header("Referencias")]
        public Transform player;
        public SpriteRenderer spriteRenderer;
        public SpriteAnimator animator;
        public Transform visionOrigin;
        public Collider2D bodyCollider;

        [Header("Capas")]
        public LayerMask groundLayer;
        public LayerMask obstacleLayer;

        [Header("Patrulla")]
        public float patrolLeftX = 18f;
        public float patrolRightX = 29f;
        public float patrolSpeed = 1.4f;
        public float chaseSpeed = 2.6f;
        public Vector2 patrolOrigin;

        [Header("Deteccion")]
        public float detectionRange = 7f;
        public float fieldOfView = 110f;
        public float loseInterestTime = 2.5f;
        public float chaseDuration = 7f;
        public float searchTime = 1.6f;
        public float captureDistance = 1.05f;
        public float captureCooldown = 2.5f;
        public float leashRange = 10f;

        [Header("Suelo")]
        public float edgeCheckDistance = 0.65f;
        public float groundProbeDepth = 1.6f;

        public EnemyState State => _state;
        public bool IsChasing => _state == EnemyState.Chase || _state == EnemyState.Alert;

        Rigidbody2D _rb;
        EnemyState _state = EnemyState.Patrol;
        int _dir = 1;
        float _stateTimer;
        float _lastSeen = -999f;
        float _chaseTimer;
        float _captureTimer;
        bool _canCapture = true;
        float _searchFlipTimer;
        float _patrolCenterX;
        float _snakeMoveTimer;
        float _snakeChaseTimer;
        float _snakeAmbientTimer = 2f;
        bool _initialized;

        void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            if (animator == null) animator = GetComponent<SpriteAnimator>();

            _rb.gravityScale = 3f;
            _rb.freezeRotation = true;
            _rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        }

        void Start()
        {
            if (player == null)
            {
                GameObject go = GameObject.FindGameObjectWithTag("Player");
                if (go != null) player = go.transform;
            }

            if (player != null && bodyCollider != null)
            {
                Collider2D pc = player.GetComponent<Collider2D>();
                if (pc != null) Physics2D.IgnoreCollision(bodyCollider, pc);
            }

            _patrolCenterX = (patrolLeftX + patrolRightX) * 0.5f;
            if (patrolOrigin == Vector2.zero) patrolOrigin = transform.position;
            _initialized = true;
            ResetToPatrol();
        }

        void Update()
        {
            if (!_initialized || Time.timeScale == 0f) return;
            if (player == null) return;

            if (!_canCapture)
            {
                _captureTimer -= Time.deltaTime;
                if (_captureTimer <= 0f) _canCapture = true;
            }

            bool visible = CanSeePlayer();
            if (visible) _lastSeen = Time.time;

            switch (_state)
            {
                case EnemyState.Patrol: TickPatrol(visible); break;
                case EnemyState.Alert: TickAlert(visible); break;
                case EnemyState.Chase: TickChase(visible); break;
                case EnemyState.Search: TickSearch(visible); break;
                case EnemyState.Return: TickReturn(visible); break;
                case EnemyState.Recovering: TickRecovering(); break;
            }

            TickSnakeAudio();
            UpdateAnimation();
        }

        void TickSnakeAudio()
        {
            if (player == null || AudioManager.Instance == null) return;

            float distance = Vector2.Distance(transform.position, player.position);
            float proximity = Mathf.Clamp01(1f - distance / 18f);
            _snakeMoveTimer -= Time.deltaTime;
            _snakeChaseTimer -= Time.deltaTime;
            _snakeAmbientTimer -= Time.deltaTime;

            if (_snakeAmbientTimer <= 0f && proximity > 0.05f)
            {
                AudioManager.Instance.PlaySnakeAmbient(0.35f + proximity * 0.4f);
                _snakeAmbientTimer = 9f;
            }

            if (_state == EnemyState.Chase && _snakeChaseTimer <= 0f)
            {
                AudioManager.Instance.PlaySnakeChase(0.5f + proximity * 0.5f);
                _snakeChaseTimer = 1.6f;
            }
            else if ((_state == EnemyState.Patrol || _state == EnemyState.Search || _state == EnemyState.Return) &&
                     _snakeMoveTimer <= 0f && _rb != null && Mathf.Abs(_rb.linearVelocity.x) > 0.15f)
            {
                AudioManager.Instance.PlaySnakeMove(0.28f + proximity * 0.35f);
                _snakeMoveTimer = 0.72f;
            }
        }

        void TickPatrol(bool visible)
        {
            if (visible) { EnterAlert(); return; }

            if (transform.position.x >= patrolRightX) _dir = -1;
            else if (transform.position.x <= patrolLeftX) _dir = 1;

            if (!GroundAhead(_dir)) _dir *= -1;
            Face(_dir);
            MoveHorizontal(_dir * patrolSpeed);
        }

        void TickAlert(bool visible)
        {
            StopHorizontal();
            FaceTowardsPlayer();

            _stateTimer -= Time.deltaTime;
            if (_stateTimer <= 0f)
            {
                if (visible) EnterChase();
                else EnterSearch();
            }
        }

        void TickChase(bool visible)
        {
            _chaseTimer += Time.deltaTime;

            float dx = player.position.x - transform.position.x;
            int dir = dx >= 0f ? 1 : -1;
            Face(dir);

            if (Vector2.Distance(transform.position, player.position) <= captureDistance)
            {
                TryCapturePlayer();
                return;
            }

            PlayerController pc = player.GetComponent<PlayerController>();
            bool lost = !visible || (pc != null && pc.IsHidden);
            bool tooLong = _chaseTimer > chaseDuration;
            bool tooFar = Mathf.Abs(transform.position.x - _patrolCenterX) > leashRange;

            if ((lost && Time.time - _lastSeen > loseInterestTime) || tooLong || tooFar)
            {
                EnterSearch();
                return;
            }

            if (GroundAhead(dir)) MoveHorizontal(dir * chaseSpeed);
            else StopHorizontal();
        }

        void TickSearch(bool visible)
        {
            StopHorizontal();
            if (visible) { EnterAlert(); return; }

            _stateTimer -= Time.deltaTime;
            _searchFlipTimer -= Time.deltaTime;
            if (_searchFlipTimer <= 0f)
            {
                _dir *= -1;
                Face(_dir);
                _searchFlipTimer = 0.45f;
            }

            if (_stateTimer <= 0f) EnterReturn();
        }

        void TickReturn(bool visible)
        {
            if (visible) { EnterAlert(); return; }

            float dx = _patrolCenterX - transform.position.x;
            if (Mathf.Abs(dx) < 0.4f) { EnterPatrol(); return; }

            int dir = dx >= 0f ? 1 : -1;
            Face(dir);
            if (GroundAhead(dir)) MoveHorizontal(dir * patrolSpeed);
            else EnterPatrol();
        }

        void TickRecovering()
        {
            StopHorizontal();
            _stateTimer -= Time.deltaTime;
            if (_stateTimer <= 0f) EnterPatrol();
        }

        void EnterPatrol() { _state = EnemyState.Patrol; _chaseTimer = 0f; }

        void EnterAlert()
        {
            if (_state == EnemyState.Alert) return;

            _state = EnemyState.Alert;
            _stateTimer = 0.45f;
            _chaseTimer = 0f;
            StopHorizontal();
            FaceTowardsPlayer();
            AudioManager.Instance?.PlaySnakeAlert(0.75f + ProximityVolume() * 0.25f);
            _snakeChaseTimer = 0f;
        }

        void EnterChase()
        {
            _state = EnemyState.Chase;
            _chaseTimer = 0f;
            _lastSeen = Time.time;
            _snakeChaseTimer = 0f;
        }

        float ProximityVolume()
        {
            if (player == null) return 0.5f;
            return Mathf.Clamp01(1f - Vector2.Distance(transform.position, player.position) / 18f);
        }

        void EnterSearch()
        {
            _state = EnemyState.Search;
            _stateTimer = searchTime;
            _searchFlipTimer = 0.45f;
            StopHorizontal();
        }

        void EnterReturn() { _state = EnemyState.Return; }

        void TryCapturePlayer()
        {
            if (!_canCapture) return;

            PlayerController pc = player.GetComponent<PlayerController>();
            if (pc == null || pc.IsHidden) return;

            if (pc.TryCapture())
            {
                _canCapture = false;
                _captureTimer = captureCooldown;
                _state = EnemyState.Recovering;
                _stateTimer = 0.9f;
                StopHorizontal();
                AudioManager.Instance?.PlaySnakeCapture(0.85f + ProximityVolume() * 0.15f);
                if (animator != null) animator.Play("Capture", true);
            }
        }

        public void ResetToPatrol()
        {
            _state = EnemyState.Patrol;
            _chaseTimer = 0f;
            _lastSeen = -999f;
            _canCapture = true;
            _dir = 1;

            if (_rb != null) _rb.linearVelocity = Vector2.zero;
            if (patrolOrigin != Vector2.zero)
                transform.position = new Vector3(patrolOrigin.x, patrolOrigin.y, transform.position.z);

            if (animator != null) animator.Play("Patrol", true);
        }

        void MoveHorizontal(float speed)
        {
            if (_rb == null) return;
            _rb.linearVelocity = new Vector2(speed, _rb.linearVelocity.y);
        }

        void StopHorizontal()
        {
            if (_rb == null) return;
            _rb.linearVelocity = new Vector2(0f, _rb.linearVelocity.y);
        }

        void Face(int dir)
        {
            if (dir == 0) return;
            _dir = dir;
            if (spriteRenderer != null) spriteRenderer.flipX = dir < 0;
        }

        void FaceTowardsPlayer()
        {
            if (player == null) return;
            Face(player.position.x >= transform.position.x ? 1 : -1);
        }

        bool GroundAhead(int dir)
        {
            Vector2 origin = new Vector2(transform.position.x + dir * edgeCheckDistance, transform.position.y + 0.15f);
            RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, groundProbeDepth, groundLayer);
            return hit.collider != null;
        }

        bool CanSeePlayer()
        {
            if (player == null) return false;

            PlayerController pc = player.GetComponent<PlayerController>();
            if (pc != null && (pc.IsHidden || pc.IsCaptured)) return false;

            Vector2 eye = visionOrigin != null ? (Vector2)visionOrigin.position : (Vector2)transform.position + Vector2.up;
            Vector2 target = (Vector2)player.position + Vector2.up * 0.6f;
            Vector2 to = target - eye;
            float dist = to.magnitude;
            if (dist > detectionRange) return false;
            if (dist < 0.01f) return true;

            Vector2 facing = new Vector2(_dir, 0f);
            if (Vector2.Angle(facing, to) > fieldOfView * 0.5f) return false;

            RaycastHit2D hit = Physics2D.Linecast(eye, target, obstacleLayer);
            return hit.collider == null;
        }

        void UpdateAnimation()
        {
            if (animator == null) return;

            switch (_state)
            {
                case EnemyState.Alert: animator.Play("Alert"); break;
                case EnemyState.Chase: animator.Play("Chase"); break;
                case EnemyState.Search: animator.Play("Alert"); break;
                case EnemyState.Recovering: animator.Play("Capture"); break;
                default: animator.Play("Patrol"); break;
            }
        }
    }
}
