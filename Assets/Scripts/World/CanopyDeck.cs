using UnityEngine;

namespace Raranes
{
    /// <summary>Superficie segura de las copas (tablones, puentes, rampas). Va en un collider trigger.</summary>
    [RequireComponent(typeof(Collider2D))]
    public class CanopyDeck : MonoBehaviour
    {
        [Tooltip("Punto al que vuelve Nico si se cae justo después de pisar este tablón")]
        public Transform safePoint;

        public Vector3 SafePosition => safePoint != null ? safePoint.position : transform.position;
    }
}
