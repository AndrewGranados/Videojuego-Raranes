using UnityEngine;
using UnityEngine.UI;

namespace Raranes
{
    /// <summary>
    /// Flecha del HUD: apunta a la manzana más cercana; con todas las manzanas apunta al refugio.
    /// Dentro de la madriguera apunta a la salida (o al corazón si aún no se toma).
    /// </summary>
    public class ObjectiveArrow : MonoBehaviour
    {
        public RectTransform arrow;
        public Text label;
        public CanvasGroup group;
        public Transform player;
        public Transform refuge;
        public float hideDistance = 2.5f;

        AppleCollectible[] _apples;
        HeartPickup[] _hearts;

        void Start()
        {
            _apples = FindObjectsByType<AppleCollectible>(FindObjectsSortMode.None);
            _hearts = FindObjectsByType<HeartPickup>(FindObjectsSortMode.None);
            if (player == null)
            {
                var pc = FindFirstObjectByType<PlayerController>();
                if (pc != null) player = pc.transform;
            }
        }

        void LateUpdate()
        {
            if (player == null || arrow == null) return;
            var gm = GameManager.Instance;
            var area = AreaManager.Instance != null ? AreaManager.Instance.Current : null;

            Transform target = null;
            string what = "";
            if (gm != null && gm.HasAllApples)
            {
                if (area != null && area.dark && area.exitHint != null) { target = area.exitHint; what = "Salida"; }
                else { target = refuge; what = "Refugio"; }
            }
            else
            {
                float best = float.MaxValue;
                foreach (var a in _apples)
                {
                    if (a == null || !a.gameObject.activeInHierarchy || a.Collected) continue;
                    if (area != null && !area.Contains(a.transform.position)) continue;
                    float d = (a.transform.position - player.position).sqrMagnitude;
                    if (d < best) { best = d; target = a.transform; what = "Manzana"; }
                }
                if (target == null && area != null && area.dark)
                {
                    foreach (var h in _hearts)
                        if (h != null && h.gameObject.activeInHierarchy) { target = h.transform; what = "Corazón"; break; }
                    if (target == null && area.exitHint != null) { target = area.exitHint; what = "Salida"; }
                }
            }

            if (target == null) { SetAlpha(0f); return; }
            Vector2 delta = target.position - player.position;
            float dist = delta.magnitude;
            SetAlpha(dist < hideDistance ? 0f : 1f);
            float ang = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg - 90f;
            arrow.localRotation = Quaternion.Euler(0f, 0f, ang);
            if (label != null) label.text = $"{what}  {Mathf.RoundToInt(dist)} m";
        }

        void SetAlpha(float a)
        {
            if (group != null) group.alpha = Mathf.MoveTowards(group.alpha, a, Time.deltaTime * 4f);
        }
    }
}
