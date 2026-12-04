using System.Collections;
using UnityEngine;

namespace Raranes
{
    /// <summary>
    /// Un área del nivel (el bosque, la madriguera...). Define los límites de la cámara,
    /// la música y si está oscura.
    /// </summary>
    public class LevelArea : MonoBehaviour
    {
        public string displayName = "Bosque";
        public Vector2 worldMin = new Vector2(-30f, -22f);
        public Vector2 worldMax = new Vector2(30f, 22f);
        public AudioClip music;
        public bool dark;
        public Color playerTint = Color.white;
        [Tooltip("Hacia dónde apunta la flecha del HUD cuando no hay manzanas en esta área")]
        public Transform exitHint;
        [Tooltip("Desde otra área: a dónde apunta la flecha para llegar aquí cuando aquí quedan manzanas (p. ej. la entrada de una cueva)")]
        public Transform entranceHint;
        public string entranceLabel = "Entrada";
        [Tooltip("Mensaje la primera vez que se entra")]
        [TextArea] public string firstVisitMessage;

        [System.NonSerialized] public bool visited;

        public bool Contains(Vector2 p) =>
            p.x >= worldMin.x && p.x <= worldMax.x && p.y >= worldMin.y && p.y <= worldMax.y;

        void OnDrawGizmos()
        {
            Gizmos.color = dark ? new Color(0.6f, 0.4f, 1f, 0.8f) : new Color(0.3f, 1f, 0.4f, 0.6f);
            Gizmos.DrawWireCube((worldMin + worldMax) * 0.5f, worldMax - worldMin);
        }
    }
}
