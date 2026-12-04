using UnityEngine;

namespace Raranes
{
    /// <summary>
    /// Liana en el tronco de un árbol gigante (Nivel 2). Mientras Nico está encima trepa
    /// despacio, centrado en el tronco y sin poder brincar. Va en un collider trigger alto y angosto.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class ClimbZone : MonoBehaviour
    {
        [Tooltip("Texto la primera vez que Nico trepa")]
        public string firstTimeHint = "Nico trepa por la liana... (W para subir, S para bajar)";

        static bool s_hintShown;
        float _rustle;

        public float CenterX => transform.position.x;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => s_hintShown = false;

        void OnTriggerEnter2D(Collider2D other)
        {
            var pc = other.GetComponent<PlayerController>();
            if (pc == null) return;
            pc.SetClimb(this, true);
            if (!s_hintShown && !string.IsNullOrEmpty(firstTimeHint))
            {
                s_hintShown = true;
                FindFirstObjectByType<UIManager>()?.ShowMessage(firstTimeHint, 3f);
            }
        }

        void OnTriggerStay2D(Collider2D other)
        {
            var pc = other.GetComponent<PlayerController>();
            if (pc == null) return;
            if (!pc.IsClimbing) pc.SetClimb(this, true);
            // Crujido de hojas mientras trepa
            if (pc.Velocity.sqrMagnitude > 0.2f)
            {
                _rustle -= Time.deltaTime;
                if (_rustle <= 0f) { AudioManager.Instance?.PlayLand(); _rustle = 0.42f; }
            }
        }

        void OnTriggerExit2D(Collider2D other)
        {
            var pc = other.GetComponent<PlayerController>();
            if (pc != null) pc.SetClimb(this, false);
        }
    }
}
