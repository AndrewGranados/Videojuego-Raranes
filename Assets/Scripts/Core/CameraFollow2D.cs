using UnityEngine;

namespace Raranes
{
    /// <summary>
    /// Cámara de vista superior: sigue a Nico en las dos direcciones, mira un poco hacia donde
    /// camina, respeta los límites del área actual (bosque o madriguera) y puede temblar.
    /// </summary>
    public class CameraFollow2D : MonoBehaviour
    {
        public static CameraFollow2D Instance { get; private set; }

        public Transform target;
        public float smoothTime = 0.15f;
        public Vector2 offset = new Vector2(0f, 0.5f);
        public float lookAhead = 1.5f;

        [Header("Límites (centro de la cámara)")]
        public bool useBounds;
        public float minX = -100f;
        public float maxX = 100f;
        public float minY = -100f;
        public float maxY = 100f;

        [Header("Pixel perfect")]
        public bool pixelSnap = false;
        public float pixelsPerUnit = 64f;

        Vector3 _velocity;
        Vector3 _base;
        Vector2 _look;
        float _shakeTime, _shakeDuration, _shakeMagnitude;
        Camera _cam;
        Rigidbody2D _targetBody;

        void Awake()
        {
            Instance = this;
            _cam = GetComponent<Camera>();
            _base = transform.position;
        }

        void Start()
        {
            if (target != null) _targetBody = target.GetComponent<Rigidbody2D>();
            SnapToTarget();
        }

        /// <summary>Define los límites del mundo visibles (en unidades) y ajusta el centro permitido.</summary>
        public void SetWorldBounds(Vector2 worldMin, Vector2 worldMax)
        {
            float halfH = _cam != null && _cam.orthographic ? _cam.orthographicSize : 5f;
            float halfW = halfH * (_cam != null ? _cam.aspect : 16f / 9f);
            minX = worldMin.x + halfW; maxX = worldMax.x - halfW;
            minY = worldMin.y + halfH; maxY = worldMax.y - halfH;
            if (minX > maxX) minX = maxX = (worldMin.x + worldMax.x) * 0.5f;
            if (minY > maxY) minY = maxY = (worldMin.y + worldMax.y) * 0.5f;
            useBounds = true;
        }

        public void SnapToTarget()
        {
            if (target == null) return;
            _look = Vector2.zero;
            _base = Clamp(new Vector3(target.position.x + offset.x, target.position.y + offset.y, transform.position.z));
            _velocity = Vector3.zero;
            transform.position = _base;
        }

        Vector3 Clamp(Vector3 p)
        {
            if (!useBounds) return p;
            p.x = Mathf.Clamp(p.x, minX, maxX);
            p.y = Mathf.Clamp(p.y, minY, maxY);
            return p;
        }

        public void Shake(float magnitude, float duration)
        {
            _shakeMagnitude = magnitude;
            _shakeDuration = Mathf.Max(0.01f, duration);
            _shakeTime = _shakeDuration;
        }

        void LateUpdate()
        {
            if (target == null) return;

            Vector2 lookTarget = Vector2.zero;
            if (_targetBody != null && _targetBody.linearVelocity.sqrMagnitude > 0.25f)
                lookTarget = _targetBody.linearVelocity.normalized * lookAhead;
            _look = Vector2.Lerp(_look, lookTarget, Time.deltaTime * 2.5f);

            Vector3 desired = Clamp(new Vector3(target.position.x + offset.x + _look.x,
                                                target.position.y + offset.y + _look.y,
                                                transform.position.z));
            _base = Vector3.SmoothDamp(_base, desired, ref _velocity, smoothTime);

            Vector3 next = _base;
            if (_shakeTime > 0f)
            {
                _shakeTime -= Time.deltaTime;
                next += (Vector3)(Random.insideUnitCircle * _shakeMagnitude * (_shakeTime / _shakeDuration));
            }
            if (pixelSnap && pixelsPerUnit > 0.01f)
            {
                next.x = Mathf.Round(next.x * pixelsPerUnit) / pixelsPerUnit;
                next.y = Mathf.Round(next.y * pixelsPerUnit) / pixelsPerUnit;
            }
            transform.position = next;
        }
    }
}
