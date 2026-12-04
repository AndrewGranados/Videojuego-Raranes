using System.Collections.Generic;
using UnityEngine;

namespace Raranes
{
    /// <summary>
    /// Marca un obstáculo "bajo" (tronco, piedra chica, piedras en el agua):
    /// bloquea el paso caminando, pero Nico lo puede pasar BRINCANDO.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class LowObstacle : MonoBehaviour
    {
        static readonly List<Collider2D> all = new List<Collider2D>();
        public static IReadOnlyList<Collider2D> All => all;

        Collider2D col;

        void OnEnable()
        {
            col = GetComponent<Collider2D>();
            if (col != null && !all.Contains(col)) all.Add(col);
        }

        void OnDisable()
        {
            if (col != null) all.Remove(col);
        }
    }
}
