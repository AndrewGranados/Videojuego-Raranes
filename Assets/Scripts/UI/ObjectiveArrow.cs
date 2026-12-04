using UnityEngine;
using UnityEngine.UI;

namespace Raranes
{
    /// <summary>
    /// Flecha del HUD: apunta a la manzana más cercana; con todas las manzanas apunta al refugio.
    /// Dentro de la madriguera apunta a la salida (o al corazón si aún no se toma).
    /// Nivel 2: el mapa tiene pisos (suelo, ramas bajas, ramas altas). Si el objetivo está en
    /// otro piso, la flecha señala la liana que hay que trepar (o bajar).
    /// </summary>
    public class ObjectiveArrow : MonoBehaviour
    {
        public RectTransform arrow;
        public Text label;
        public CanvasGroup group;
        public Transform player;
        public Transform refuge;
        public float hideDistance = 2.5f;
        public string refugeLabel = "Refugio";

        [Header("Pisos (Nivel 2)")]
        [Tooltip("Altura Y donde empieza cada piso de arriba, de menor a mayor")]
        public float[] floorSplitsY;
        [Tooltip("Lianas que conectan pisos")]
        public Transform[] links;
        [Tooltip("Piso de abajo de cada liana (0 = suelo): conecta ese piso con el de arriba")]
        public int[] linkFloor;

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
                else { target = refuge; what = refugeLabel; }
            }
            else
            {
                float best = float.MaxValue;
                foreach (var a in _apples)
                {
                    if (a == null || !a.gameObject.activeInHierarchy || a.Collected) continue;
                    Transform t = a.transform;
                    string label = "Manzana";
                    float extra = 0f;
                    if (area != null && !area.Contains(t.position))
                    {
                        // Nivel 4: la manzana está en otra área (la cueva): la flecha va a su entrada
                        var other = AreaManager.Instance != null ? AreaManager.Instance.AreaAt(t.position) : null;
                        if (other == null || other == area || other.entranceHint == null) continue;
                        t = other.entranceHint; label = other.entranceLabel; extra = 6f;
                    }
                    // Prefiere manzanas del mismo piso (subir o bajar cuesta)
                    float d = (t.position - player.position).magnitude + extra
                              + 20f * Mathf.Abs(FloorOf(t.position.y) - FloorOf(player.position.y));
                    if (d < best) { best = d; target = t; what = label; }
                }
                if (target == null && area != null && area.dark)
                {
                    foreach (var h in _hearts)
                        if (h != null && h.gameObject.activeInHierarchy) { target = h.transform; what = "Corazón"; break; }
                    if (target == null && area.exitHint != null) { target = area.exitHint; what = "Salida"; }
                }
            }

            if (target == null) { SetAlpha(0f); return; }

            // ¿El objetivo está en otro piso? Entonces la flecha va a la liana.
            int pf = FloorOf(player.position.y), tf = FloorOf(target.position.y);
            if (pf != tf)
            {
                Transform link = NearestLink(tf > pf ? pf : pf - 1);
                if (link != null) { target = link; what = tf > pf ? "Liana: subir" : "Liana: bajar"; }
            }
            Vector2 delta = target.position - player.position;
            float dist = delta.magnitude;
            SetAlpha(dist < hideDistance ? 0f : 1f);
            float ang = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg - 90f;
            arrow.localRotation = Quaternion.Euler(0f, 0f, ang);
            if (label != null) label.text = $"{what}  {Mathf.RoundToInt(dist)} m";
        }

        int FloorOf(float y)
        {
            if (floorSplitsY == null) return 0;
            int f = 0;
            foreach (float s in floorSplitsY) if (y >= s) f++;
            return f;
        }

        Transform NearestLink(int floor)
        {
            if (links == null || linkFloor == null) return null;
            Transform best = null; float bd = float.MaxValue;
            for (int i = 0; i < links.Length && i < linkFloor.Length; i++)
            {
                if (links[i] == null || linkFloor[i] != floor) continue;
                float d = (links[i].position - player.position).sqrMagnitude;
                if (d < bd) { bd = d; best = links[i]; }
            }
            return best;
        }

        void SetAlpha(float a)
        {
            if (group != null) group.alpha = Mathf.MoveTowards(group.alpha, a, Time.deltaTime * 4f);
        }
    }
}
