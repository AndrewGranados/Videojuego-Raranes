using UnityEngine;

namespace Raranes
{
    /// <summary>Desplaza una capa de fondo a distinta velocidad que la camara.</summary>
    public class ParallaxLayer : MonoBehaviour
    {
        public float factor = 0.3f;
        public float verticalFactor = 0f;

        Transform _cam;
        Vector3 _start;
        float _offsetX;
        float _offsetY;

        void Start()
        {
            _cam = Camera.main != null ? Camera.main.transform : null;
            _start = transform.position;

            if (_cam != null)
            {
                _offsetX = _start.x - _cam.position.x * factor;
                _offsetY = _start.y - _cam.position.y * verticalFactor;
            }
        }

        void LateUpdate()
        {
            if (_cam == null)
            {
                if (Camera.main == null) return;
                _cam = Camera.main.transform;
                _offsetX = _start.x - _cam.position.x * factor;
                _offsetY = _start.y - _cam.position.y * verticalFactor;
            }

            transform.position = new Vector3(
                _cam.position.x * factor + _offsetX,
                _cam.position.y * verticalFactor + _offsetY,
                _start.z);
        }
    }
}
