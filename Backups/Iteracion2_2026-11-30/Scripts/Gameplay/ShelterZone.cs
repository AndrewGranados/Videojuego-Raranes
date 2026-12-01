using UnityEngine;

namespace Raranes
{
    /// <summary>Punto de inicio y destino final del nivel.</summary>
    public class ShelterZone : MonoBehaviour
    {
        public LevelManager level;

        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponent<PlayerController>() == null) return;

            if (level == null) level = Object.FindFirstObjectByType<LevelManager>();
            if (level != null) level.OnShelterEntered();
        }
    }
}
