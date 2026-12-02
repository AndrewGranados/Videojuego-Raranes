using UnityEngine;

namespace Raranes
{
    /// <summary>
    /// Orden de dibujo por altura (vista superior): lo que está más abajo en pantalla se dibuja encima.
    /// Para objetos que se mueven (Nico, Ssspencer). Los fijos reciben su orden al construir el nivel.
    /// </summary>
    public class YSort : MonoBehaviour
    {
        public int offset = 0;

        SpriteRenderer[] _renderers;
        int[] _baseOrders;

        void Awake()
        {
            _renderers = GetComponentsInChildren<SpriteRenderer>(true);
            _baseOrders = new int[_renderers.Length];
            for (int i = 0; i < _renderers.Length; i++) _baseOrders[i] = _renderers[i].sortingOrder;
        }

        void LateUpdate()
        {
            int order = OrderFor(transform.position.y) + offset;
            for (int i = 0; i < _renderers.Length; i++)
                if (_renderers[i] != null) _renderers[i].sortingOrder = order + _baseOrders[i];
        }

        /// <summary>Fórmula compartida con el constructor del nivel.</summary>
        public static int OrderFor(float y) => -Mathf.RoundToInt(y * 100f);
    }
}
