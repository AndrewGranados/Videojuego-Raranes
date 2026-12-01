using UnityEngine;

namespace Raranes
{
    /// <summary>Zona real de escondite: solo oculta a Nico mientras permanece dentro.</summary>
    public class HideSpot : MonoBehaviour
    {
        void OnTriggerEnter2D(Collider2D other)
        {
            PlayerController pc = other.GetComponent<PlayerController>();
            if (pc != null) pc.SetHidden(true, this);
        }

        void OnTriggerExit2D(Collider2D other)
        {
            PlayerController pc = other.GetComponent<PlayerController>();
            if (pc != null) pc.SetHidden(false, this);
        }
    }
}
