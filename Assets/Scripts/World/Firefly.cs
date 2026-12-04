using UnityEngine;

namespace Raranes
{
    /// <summary>Luciérnaga: flota alrededor de su punto y su brillo parpadea suavemente.</summary>
    public class Firefly : MonoBehaviour
    {
        public SpriteRenderer glow;
        public SpriteRenderer dot;
        public float wander = 0.6f;
        public float speed = 0.35f;
        public float glowScale = 3.2f;
        public Color color = new Color(0.85f, 1f, 0.45f, 0.55f);

        Vector3 _origin;
        float _seed;

        void Start()
        {
            _origin = transform.position;
            _seed = Random.value * 100f;
        }

        void Update()
        {
            float t = Time.time * speed + _seed;
            transform.position = _origin + new Vector3(
                (Mathf.PerlinNoise(t, 0.3f) - 0.5f) * 2f * wander,
                (Mathf.PerlinNoise(0.7f, t) - 0.5f) * 2f * wander, 0f);
            float pulse = 0.75f + 0.25f * Mathf.Sin(Time.time * 3.1f + _seed);
            if (glow != null)
            {
                glow.color = new Color(color.r, color.g, color.b, color.a * pulse);
                glow.transform.localScale = Vector3.one * glowScale * (0.9f + 0.1f * pulse);
            }
            if (dot != null) dot.color = new Color(1f, 1f, 0.8f, 0.6f + 0.4f * pulse);
        }
    }
}
