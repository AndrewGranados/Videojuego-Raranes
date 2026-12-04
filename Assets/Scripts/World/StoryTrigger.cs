using UnityEngine;

namespace Raranes
{
    /// <summary>
    /// Zona que muestra pensamientos/diálogos cortos de Nico al entrar (historia y tutoriales).
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class StoryTrigger : MonoBehaviour
    {
        [TextArea] public string[] lines;
        public bool once = true;
        [Tooltip("Solo se activa cuando ya tiene todas las manzanas")]
        public bool requireAllApples;
        [Tooltip("Solo se activa si aún le faltan manzanas")]
        public bool requireMissingApples;

        bool _done;

        void OnTriggerEnter2D(Collider2D other)
        {
            if (_done && once) return;
            if (other.GetComponent<PlayerController>() == null) return;
            var gm = GameManager.Instance;
            if (requireAllApples && (gm == null || !gm.HasAllApples)) return;
            if (requireMissingApples && gm != null && gm.HasAllApples) return;
            var ui = FindFirstObjectByType<UIManager>();
            if (ui == null || lines == null || lines.Length == 0) return;
            ui.ShowSequence(lines);
            _done = true;
        }
    }
}
