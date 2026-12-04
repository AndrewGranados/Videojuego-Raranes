using System.Collections.Generic;
using UnityEngine;

namespace Raranes
{
    /// <summary>
    /// Lodo del pantano (Nivel 3): Nico camina lento mientras lo pisa. Brincando se despega
    /// un poco (va más rápido que caminando). Varias zonas de lodo pueden tocarse entre sí.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class MudZone : MonoBehaviour
    {
        [Range(0.2f, 1f)] public float speedMultiplier = 0.5f;

        static readonly List<MudZone> all = new List<MudZone>();
        Collider2D _col;
        static PlayerController s_pc;

        void Awake()
        {
            _col = GetComponent<Collider2D>();
            _col.isTrigger = true;
        }

        void OnEnable() { if (!all.Contains(this)) all.Add(this); }
        void OnDisable() { all.Remove(this); }

        /// <summary>True si la posición está sobre algún lodo.</summary>
        public static bool IsMud(Vector2 p, out float multiplier)
        {
            multiplier = 1f;
            bool any = false;
            foreach (var m in all)
                if (m != null && m._col != null && m._col.OverlapPoint(p)) { multiplier = Mathf.Min(multiplier, m.speedMultiplier); any = true; }
            return any;
        }

        void Update()
        {
            // Solo la primera zona actualiza al jugador (así no se pisan entre ellas)
            if (all.Count == 0 || all[0] != this) return;
            if (s_pc == null) { s_pc = FindFirstObjectByType<PlayerController>(); if (s_pc == null) return; }
            s_pc.SpeedMultiplier = IsMud(s_pc.transform.position, out float k) ? k : 1f;
        }
    }
}
