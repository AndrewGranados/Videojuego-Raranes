using System.Collections;
using UnityEngine;

namespace Raranes
{
    /// <summary>
    /// Madriguera de Ssspencer (Nivel 2). Ssspencer se mete en una y sale por otra.
    /// Antes de que salga, la madriguera tiembla y suelta polvo: es el aviso para el jugador.
    /// </summary>
    public class SnakeHole : MonoBehaviour
    {
        public SpriteRenderer spriteRenderer;
        public Sprite dustSprite;
        [Tooltip("Dónde aparece Ssspencer (justo enfrente del agujero)")]
        public Vector2 emergeOffset = new Vector2(0f, -0.35f);

        public Vector2 EmergePoint => (Vector2)transform.position + emergeOffset;

        Vector3 _basePos;

        void Awake()
        {
            if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
            _basePos = transform.position;
        }

        /// <summary>Aviso: tiembla y echa polvo durante <paramref name="duration"/> segundos.</summary>
        public void Warn(float duration)
        {
            StopAllCoroutines();
            StartCoroutine(WarnRoutine(duration));
        }

        /// <summary>Nube de polvo (al entrar o salir Ssspencer).</summary>
        public void Puff(int count = 6) => StartCoroutine(PuffRoutine(count));

        IEnumerator WarnRoutine(float duration)
        {
            float t = 0f, nextPuff = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float k = t / duration;
                if (spriteRenderer != null)
                    spriteRenderer.transform.position = _basePos + new Vector3(Mathf.Sin(t * 55f) * 0.05f * k, 0f, 0f);
                nextPuff -= Time.deltaTime;
                if (nextPuff <= 0f) { StartCoroutine(PuffRoutine(2)); nextPuff = Mathf.Lerp(0.35f, 0.12f, k); }
                yield return null;
            }
            if (spriteRenderer != null) spriteRenderer.transform.position = _basePos;
        }

        IEnumerator PuffRoutine(int count)
        {
            if (dustSprite == null) yield break;
            var puffs = new SpriteRenderer[count];
            var vel = new Vector2[count];
            for (int i = 0; i < count; i++)
            {
                var go = new GameObject("Polvo");
                go.transform.SetParent(transform, false);
                go.transform.position = (Vector3)EmergePoint + new Vector3(Random.Range(-0.3f, 0.3f), Random.Range(0f, 0.25f), 0f);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = dustSprite;
                sr.sortingLayerName = "Characters";
                sr.sortingOrder = 50;
                sr.color = new Color(0.62f, 0.5f, 0.38f, 0.85f);
                puffs[i] = sr;
                vel[i] = new Vector2(Random.Range(-1.2f, 1.2f), Random.Range(0.6f, 1.6f));
            }
            float t = 0f;
            const float life = 0.6f;
            while (t < life)
            {
                t += Time.deltaTime;
                float k = t / life;
                for (int i = 0; i < count; i++)
                {
                    if (puffs[i] == null) continue;
                    puffs[i].transform.position += (Vector3)(vel[i] * Time.deltaTime);
                    puffs[i].transform.localScale = Vector3.one * Mathf.Lerp(0.6f, 1.4f, k);
                    var c = puffs[i].color; c.a = 0.85f * (1f - k); puffs[i].color = c;
                }
                yield return null;
            }
            for (int i = 0; i < count; i++) if (puffs[i] != null) Destroy(puffs[i].gameObject);
        }
    }
}
