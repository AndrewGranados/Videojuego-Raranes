using UnityEngine;

namespace Raranes
{
    /// <summary>
    /// Entrada/salida de la madriguera. Con Nico encima muestra el aviso y al presionar E
    /// lo lleva al destino (otra área del nivel).
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class Portal : MonoBehaviour
    {
        public Transform destination;
        public LevelArea destinationArea;
        public string prompt = "E: entrar a la madriguera";

        PlayerController _inside;

        void OnTriggerEnter2D(Collider2D other)
        {
            var pc = other.GetComponent<PlayerController>();
            if (pc == null) return;
            _inside = pc;
            AreaManager.Instance?.ui?.ShowPrompt(prompt);
        }

        void OnTriggerExit2D(Collider2D other)
        {
            if (other.GetComponent<PlayerController>() != _inside) return;
            _inside = null;
            AreaManager.Instance?.ui?.HidePrompt();
        }

        void Update()
        {
            if (_inside == null || destination == null) return;
            if (!_inside.InteractPressed || _inside.IsCaptured || _inside.IsHopping) return;
            var am = AreaManager.Instance;
            if (am == null || am.Busy) return;
            am.ui?.HidePrompt();
            am.TravelTo(destinationArea, destination.position);
            _inside = null;
        }
    }
}
