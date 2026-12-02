using UnityEngine;
using UnityEngine.UI;

namespace Raranes
{
    /// <summary>
    /// "Volveré antes de que anochezca": la luz pasa de mañana a tarde dorada
    /// conforme Nico junta manzanas. Es una capa de color suave sobre el juego.
    /// </summary>
    public class DayTint : MonoBehaviour
    {
        public Image overlay;
        public Color morning = new Color(1f, 0.95f, 0.75f, 0f);
        public Color afternoon = new Color(1f, 0.62f, 0.3f, 0.17f);

        float _target, _current;

        void Start()
        {
            var gm = GameManager.Instance;
            if (gm != null) { gm.OnApplesChanged += OnApples; OnApples(gm.Apples, gm.applesRequired); }
            _current = _target;
            Apply();
        }

        void OnDestroy()
        {
            if (GameManager.Instance != null) GameManager.Instance.OnApplesChanged -= OnApples;
        }

        void OnApples(int have, int need) => _target = need > 0 ? Mathf.Clamp01((float)have / need) : 0f;

        void Update()
        {
            _current = Mathf.MoveTowards(_current, _target, Time.deltaTime * 0.25f);
            Apply();
        }

        void Apply()
        {
            if (overlay == null) return;
            var area = AreaManager.Instance != null ? AreaManager.Instance.Current : null;
            Color c = Color.Lerp(morning, afternoon, _current);
            if (area != null && area.dark) c.a = 0f;
            overlay.color = c;
        }
    }
}
