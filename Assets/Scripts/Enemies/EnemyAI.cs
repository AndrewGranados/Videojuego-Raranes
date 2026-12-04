using System.Collections;
using UnityEngine;

namespace Raranes
{
    public enum EnemyState { Patrol, Alert, Chase, Search, Return, Recovering, Diving, Underground, Emerging, Blocking, Frenzy }

    /// <summary>
    /// Ssspencer en vista superior. Vive en un territorio circular (su árbol) y no sale de él.
    /// Patrulla entre puntos → si ve a Nico (cerca, dentro del territorio y sin esconderse) sisea
    /// (Alerta) → lo persigue → si lo pierde, busca en el último lugar donde lo vio → regresa.
    /// Mantiene los campos que usan las factories y la validación del proyecto.
    ///
    /// Nivel 2: si tiene <see cref="holes"/>, cada cierto tiempo se mete en su madriguera y
    /// sale por otra distinta (con aviso de polvo), así que el jugador no puede memorizar dónde está.
    /// Nunca sube a las copas ni a las ramas.
    ///
    /// Nivel 4: con <see cref="sequentialHoles"/> recorre sus madrigueras SIEMPRE en el mismo orden
    /// y, al salir de cada una, se enrosca en su <see cref="blockSpots"/> (un puente o un paso
    /// estrecho) durante <see cref="blockTime"/> segundos: lo bloquea. El jugador aprende el ciclo
    /// observando y cruza por donde Ssspencer no está.
    ///
    /// Nivel 5: <see cref="StartFrenzy"/> lo pone en frenesí. Persigue a Nico por todo el camino
    /// (sigue <see cref="frenzyPath"/> cuando no lo ve directo), pasa sobre raíces y agujeros,
    /// ya no se mete en sus madrigueras. En el camino de las zarzas no hay dónde esconderse: solo queda correr.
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

        [Header("Madrigueras (Nivel 2): aparece desde distintos lugares")]
        public SnakeHole[] holes;
        public int startHole;
        public float burrowEveryMin = 8f;
        public float burrowEveryMax = 13f;
        public float undergroundMin = 1.8f;
        public float undergroundMax = 2.8f;
        [Tooltip("Segundos de aviso (polvo y temblor) antes de salir")]
        public float warnTime = 1.3f;
        [Tooltip("No sale a menos de esta distancia de Nico")]
        public float minEmergeDistance = 5.5f;
        public float holePatrolRadius = 2.6f;

        [Header("Nivel 4: ciclo fijo de madrigueras y bloqueo de pasos")]
        [Tooltip("Sale por las madrigueras en orden (0, 1, 2, …) en vez de al azar")]
        public bool sequentialHoles;
        [Tooltip("Lugar que bloquea al salir de cada madriguera (mismo orden que holes)")]
        public Vector2[] blockSpots;
        [Tooltip("Segundos que se queda enroscado bloqueando el paso")]
        public float blockTime = 7f;
        [Tooltip("Mientras bloquea solo ve a Nico de cerca: se puede observar desde lejos")]
        public float blockDetectionRange = 3.2f;

        [Header("Nivel 5: frenesí")]
        [Tooltip("Camino que sigue en el frenesí cuando no ve a Nico directo (puntos en orden)")]
        public Vector2[] frenzyPath;
        public float frenzySpeed = 4.6f;
        [Tooltip("Segundos que tarda en salir de su madriguera antes de perseguir")]
        public float frenzyDelay = 1.2f;
        public Color frenzyTint = new Color(1f, 0.72f, 0.66f);

        public EnemyState State => _state;
        public bool IsChasing => _state == EnemyState.Chase || _state == EnemyState.Alert || _state == EnemyState.Frenzy;
        public bool InFrenzy => _frenzy;
        public bool IsUnderground => _state == EnemyState.Underground;
        bool UsesHoles => holes != null && holes.Length > 1;
        bool UsesBlocks => UsesHoles && blockSpots != null && blockSpots.Length == holes.Length;
        public bool IsBlocking => _state == EnemyState.Blocking;
        /// <summary>Lugar que está bloqueando (o al que va a bloquear) ahora.</summary>
        public Vector2 CurrentBlockSpot => UsesBlocks ? blockSpots[Mathf.Clamp(_holeIndex, 0, blockSpots.Length - 1)] : (Vector2)transform.position;
        /// <summary>Índice de la madriguera actual en el ciclo.</summary>
        public int CurrentHoleIndex => _holeIndex;

        Rigidbody2D _rb;
        PlayerController _pc;
        EnemyState _state = EnemyState.Patrol;
        int _patrolIndex;
        float _stateTimer, _chaseTimer, _lastSeenTime, _captureTimer, _waitTimer;
        Vector2 _lastSeenPos;
        float _moveSfxTimer, _ambientTimer = 3f;
        bool _facingRight = true;
        Vector2 _homePos;
        float _burrowTimer;
        SnakeHole _currentHole;
        Renderer[] _renderers;
        Vector3 _visualScale = Vector3.one;
        Coroutine _burrowRoutine;
        int _holeIndex;
        bool _frenzy;
        Vector2 _frenzyStart;
        int _frenzyIndex;
        float _frenzyWait;
        readonly RaycastHit2D[] _losHits = new RaycastHit2D[4];
        float _blockTimer, _hissTimer;
        bool _atBlock;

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
            _renderers = GetComponentsInChildren<Renderer>(true);
            if (spriteRenderer != null) _visualScale = spriteRenderer.transform.localScale;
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
            if (UsesHoles)
            {
                SetHome(holes[Mathf.Clamp(startHole, 0, holes.Length - 1)]);
                _burrowTimer = Random.Range(burrowEveryMin, burrowEveryMax);
                if (UsesBlocks) Enter(EnemyState.Blocking);
            }
        }

        public void ResetToPatrol()
        {
            if (_rb == null) _rb = GetComponent<Rigidbody2D>();
            if (_burrowRoutine != null) { StopCoroutine(_burrowRoutine); _burrowRoutine = null; }
            SetVisible(true);
            if (_frenzy) { PlaceForFrenzy(); return; } // tras una captura vuelve a salir de su madriguera
            if (UsesHoles)
            {
                SetHome(holes[Mathf.Clamp(startHole, 0, holes.Length - 1)]);
                _homePos = _rb.position;
                _burrowTimer = Random.Range(burrowEveryMin, burrowEveryMax);
            }
            transform.position = _homePos;
            _rb.position = _homePos;
            _rb.linearVelocity = Vector2.zero;
            _state = EnemyState.Patrol;
            _stateTimer = 0f;
            _captureTimer = 0f;
            if (UsesBlocks) Enter(EnemyState.Blocking);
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
                    else if (UsesHoles)
                    {
                        _burrowTimer -= Time.deltaTime;
                        if (_burrowTimer <= 0f) Enter(EnemyState.Diving);
                    }
                    break;
                case EnemyState.Diving:
                    if (sees && _captureTimer <= 0f) Enter(EnemyState.Alert);
                    else if (_currentHole != null && Vector2.Distance(_rb.position, _currentHole.EmergePoint) < 0.4f)
                        _burrowRoutine = StartCoroutine(BurrowRoutine());
                    else if (_stateTimer > 8f) _burrowRoutine = StartCoroutine(BurrowRoutine());
                    break;
                case EnemyState.Underground:
                case EnemyState.Emerging:
                    break;
                case EnemyState.Frenzy:
                    if (_frenzyWait > 0f) _frenzyWait -= Time.deltaTime;
                    else TryCapture();
                    break;
                case EnemyState.Blocking:
                    if (sees && _captureTimer <= 0f) Enter(EnemyState.Alert);
                    else
                    {
                        TryCapture(); // tocarlo mientras bloquea también es peligroso
                        if (_atBlock) _blockTimer += Time.deltaTime;
                        if (_blockTimer >= blockTime) Enter(EnemyState.Diving);
                        else if (_stateTimer > blockTime + 8f) Enter(EnemyState.Diving); // no se queda atorado
                    }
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
                    if (_stateTimer > 1.2f) Enter(_frenzy ? EnemyState.Frenzy : UsesHoles ? EnemyState.Diving : EnemyState.Return);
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
                case EnemyState.Diving:
                    if (_currentHole != null) target = _currentHole.EmergePoint;
                    speed = patrolSpeed * 1.6f;
                    break;
                case EnemyState.Frenzy:
                    if (_frenzyWait > 0f || player == null) break;
                    target = FrenzyTarget(pos);
                    speed = frenzySpeed;
                    break;
                case EnemyState.Blocking:
                    target = CurrentBlockSpot;
                    speed = patrolSpeed * 1.5f;
                    if (Vector2.Distance(pos, target) < 0.25f) { speed = 0f; _atBlock = true; }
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
            // Con ciclo de bloqueo, "regresar" es volver a enroscarse en su paso
            if (s == EnemyState.Return && UsesBlocks) s = EnemyState.Blocking;
            if (s == EnemyState.Blocking) { _blockTimer = 0f; _atBlock = false; }
            _state = s;
            _stateTimer = 0f;
            if (s == EnemyState.Alert) { AudioManager.Instance?.PlaySnakeAlert(); AudioManager.Instance?.PlayDetect(); }
            if (s == EnemyState.Chase) { _chaseTimer = 0f; AudioManager.Instance?.PlaySnakeChase(); }
            if (s == EnemyState.Return) _patrolIndex = NearestPatrolIndex();
        }

        bool CanSeePlayer()
        {
            if (player == null || _pc == null) return false;
            if (_pc.IsHidden || _pc.IsCaptured || _pc.IsInvulnerable || _pc.IsInCanopy) return false;
            if (_state == EnemyState.Underground || _state == EnemyState.Emerging) return false;
            if (!InTerritory(player.position, 1.5f)) return false;
            float range = _state == EnemyState.Chase ? detectionRange * 1.4f
                         : _state == EnemyState.Blocking ? blockDetectionRange : detectionRange;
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

        // ------------------------------------------------------------------ frenesí (Nivel 5)

        /// <summary>
        /// Frenesí: Ssspencer sale de la madriguera en <paramref name="start"/> y persigue a Nico
        /// sin territorio ni descanso. Las raíces y troncos bajos ya no lo detienen.
        /// </summary>
        public void StartFrenzy(Vector2 start)
        {
            if (_rb == null) _rb = GetComponent<Rigidbody2D>();
            if (_burrowRoutine != null) { StopCoroutine(_burrowRoutine); _burrowRoutine = null; }
            _frenzy = true;
            _frenzyStart = start;
            holes = null;          // ya no se esconde en sus madrigueras
            blockSpots = null;
            leashRange = 9999f;
            if (bodyCollider != null)
                foreach (var low in FindObjectsByType<LowObstacle>(FindObjectsSortMode.None))
                    foreach (var c in low.GetComponents<Collider2D>()) Physics2D.IgnoreCollision(bodyCollider, c, true);
            if (spriteRenderer != null) spriteRenderer.color = frenzyTint;
            SetVisible(true);
            PlaceForFrenzy();
        }

        void PlaceForFrenzy()
        {
            transform.position = _frenzyStart;
            _rb.position = _frenzyStart;
            _rb.linearVelocity = Vector2.zero;
            _homePos = _frenzyStart;
            territoryCenter = _frenzyStart;
            _frenzyIndex = 0;
            _frenzyWait = frenzyDelay;
            _captureTimer = 0f;
            _state = EnemyState.Frenzy;
            _stateTimer = 0f;
            AudioManager.Instance?.PlaySnakeAlert();
        }

        Vector2 FrenzyTarget(Vector2 pos)
        {
            Vector2 pp = player.position;
            if (HasLineOfSight(pos, pp)) return pp;
            if (frenzyPath == null || frenzyPath.Length == 0) return pp;
            // Avanza por el camino: el siguiente punto que aún no alcanza
            while (_frenzyIndex < frenzyPath.Length - 1 && Vector2.Distance(pos, frenzyPath[_frenzyIndex]) < 0.6f) _frenzyIndex++;
            // Si ya ve directo un punto más adelante, lo toma (no se regresa en las esquinas)
            for (int i = frenzyPath.Length - 1; i > _frenzyIndex; i--)
                if (HasLineOfSight(pos, frenzyPath[i])) { _frenzyIndex = i; break; }
            return frenzyPath[_frenzyIndex];
        }

        bool HasLineOfSight(Vector2 a, Vector2 b)
        {
            var filter = new ContactFilter2D { useTriggers = false, useLayerMask = true, layerMask = 1 << 0 };
            int n = Physics2D.Linecast(a, b, filter, _losHits);
            for (int i = 0; i < n; i++)
            {
                var col = _losHits[i].collider;
                if (col == null || col == bodyCollider || col.GetComponent<LowObstacle>() != null) continue;
                return false;
            }
            return true;
        }

        // ------------------------------------------------------------------ madrigueras

        void SetHome(SnakeHole hole)
        {
            if (hole == null) return;
            _currentHole = hole;
            _holeIndex = System.Array.IndexOf(holes, hole);
            Vector2 p = hole.EmergePoint;
            transform.position = p;
            if (_rb != null) { _rb.position = p; _rb.linearVelocity = Vector2.zero; }
            territoryCenter = hole.transform.position;
            float a0 = Random.Range(0f, Mathf.PI * 2f);
            patrolPoints = new Vector2[4];
            for (int i = 0; i < 4; i++)
            {
                float a = a0 + i * Mathf.PI * 0.5f;
                patrolPoints[i] = territoryCenter + new Vector2(Mathf.Cos(a), Mathf.Sin(a) * 0.75f) * holePatrolRadius;
            }
            _patrolIndex = 0;
        }

        SnakeHole PickNextHole()
        {
            if (sequentialHoles) return holes[(Mathf.Max(0, _holeIndex) + 1) % holes.Length];
            Vector2 pp = player != null ? (Vector2)player.position : Vector2.zero;
            bool playerUp = _pc != null && _pc.IsInCanopy;
            float total = 0f;
            var weights = new float[holes.Length];
            for (int i = 0; i < holes.Length; i++)
            {
                var h = holes[i];
                if (h == null || h == _currentHole) continue;
                float d = Vector2.Distance(h.EmergePoint, pp);
                if (!playerUp && d < minEmergeDistance) continue;
                // Prefiere salir no muy lejos de Nico: así no se puede memorizar dónde está
                weights[i] = playerUp ? 1f : 1f / (1f + d / 9f);
                total += weights[i];
            }
            if (total <= 0f)
            {
                // Todas quedan cerca de Nico: la más lejana
                SnakeHole far = null; float best = -1f;
                foreach (var h in holes)
                {
                    if (h == null || h == _currentHole) continue;
                    float d = Vector2.Distance(h.EmergePoint, pp);
                    if (d > best) { best = d; far = h; }
                }
                return far != null ? far : _currentHole;
            }
            float r = Random.value * total;
            for (int i = 0; i < holes.Length; i++)
            {
                r -= weights[i];
                if (weights[i] > 0f && r <= 0f) return holes[i];
            }
            return holes[holes.Length - 1];
        }

        IEnumerator BurrowRoutine()
        {
            _state = EnemyState.Underground;
            _stateTimer = 0f;
            _rb.linearVelocity = Vector2.zero;
            float vol = PlayerVolume();
            _currentHole?.Puff(5);
            AudioManager.Instance?.PlaySnakeMove(vol);
            yield return ScaleVisual(1f, 0.15f, 0.35f);
            SetVisible(false);

            SnakeHole next = PickNextHole();
            float under = Random.Range(undergroundMin, undergroundMax);
            yield return new WaitForSeconds(Mathf.Max(0.2f, under - warnTime));

            if (next != null)
            {
                next.Warn(warnTime);
                float v = player != null ? Mathf.Clamp01(1f - Vector2.Distance(next.EmergePoint, player.position) / 14f) : 0.5f;
                AudioManager.Instance?.PlaySnakeAmbient(Mathf.Max(0.25f, v));
            }
            yield return new WaitForSeconds(warnTime);

            SetHome(next != null ? next : _currentHole);
            _state = EnemyState.Emerging;
            SetVisible(true);
            _currentHole?.Puff(7);
            AudioManager.Instance?.PlaySnakeMove(PlayerVolume());
            yield return ScaleVisual(0.15f, 1f, 0.35f);

            _burrowTimer = Random.Range(burrowEveryMin, burrowEveryMax);
            _burrowRoutine = null;
            Enter(UsesBlocks ? EnemyState.Blocking : EnemyState.Patrol);
        }

        IEnumerator ScaleVisual(float from, float to, float duration)
        {
            Transform v = spriteRenderer != null ? spriteRenderer.transform : null;
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                if (v != null) v.localScale = _visualScale * Mathf.Lerp(from, to, t / duration);
                yield return null;
            }
            if (v != null) v.localScale = _visualScale * to;
        }

        void SetVisible(bool visible)
        {
            if (_renderers != null)
                foreach (var r in _renderers) if (r != null) r.enabled = visible;
            if (bodyCollider != null) bodyCollider.enabled = visible;
            if (visible && spriteRenderer != null) spriteRenderer.transform.localScale = _visualScale;
        }

        float PlayerVolume() => player != null ? Mathf.Clamp01(1f - Vector2.Distance(transform.position, player.position) / 14f) : 0.5f;

        // ------------------------------------------------------------------ audio y animación

        void UpdateAudio()
        {
            var am = AudioManager.Instance;
            if (am == null || player == null) return;
            if (_state == EnemyState.Underground) { am.SetTension(0f); return; }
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
                case EnemyState.Chase:
                case EnemyState.Frenzy: animator.Play("Chase"); break;
                case EnemyState.Recovering: animator.Play("Capture"); break;
                case EnemyState.Blocking:
                    // Enroscado en el paso: si Nico se acerca, sisea (aviso antes de verlo)
                    bool near = player != null && _atBlock &&
                                Vector2.Distance(transform.position, player.position) < blockDetectionRange + 2.2f &&
                                (_pc == null || !_pc.IsInCanopy);
                    animator.Play(near ? "Alert" : "Patrol");
                    if (near)
                    {
                        _hissTimer -= Time.deltaTime;
                        if (_hissTimer <= 0f) { AudioManager.Instance?.PlaySnakeAlert(); _hissTimer = 2.6f; }
                    }
                    break;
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
