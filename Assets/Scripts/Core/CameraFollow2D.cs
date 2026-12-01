using UnityEngine;

namespace Raranes
{
    /// <summary>Camara lateral con suavizado y limites de nivel.</summary>
    public class CameraFollow2D : MonoBehaviour
    {
        public Transform target;
        public float smoothTime = 0.15f;
        public Vector2 offset = new Vector2(0f, 1.5f);

        public bool useBounds;
        public float minX = -100f;
        public float maxX = 100f;
        public float minY = -100f;
        public float maxY = 100f;

        [Header("Pixel perfect")]
        public bool pixelSnap = true;
        public float pixelsPerUnit = 16f;

        Vector3 _velocity;

        void LateUpdate()
        {
            if (target == null) return;

            Vector3 desired = new Vector3(
                target.position.x + offset.x,
                target.position.y + offset.y,
                transform.position.z);

            if (useBounds)
            {
                desired.x = Mathf.Clamp(desired.x, minX, maxX);
                desired.y = Mathf.Clamp(desired.y, minY, maxY);
            }

            Vector3 next = Vector3.SmoothDamp(transform.position, desired, ref _velocity, smoothTime);

            if (pixelSnap && pixelsPerUnit > 0.01f)
            {
                next.x = Mathf.Round(next.x * pixelsPerUnit) / pixelsPerUnit;
                next.y = Mathf.Round(next.y * pixelsPerUnit) / pixelsPerUnit;
            }

            transform.position = next;
        }
    }
}
