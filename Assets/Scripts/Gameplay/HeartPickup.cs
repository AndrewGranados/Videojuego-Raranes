using System.Collections;
using UnityEngine;

namespace Raranes
{
    /// <summary>Corazón extra (secreto de la madriguera): suma una vida hasta el máximo.</summary>
    [RequireComponent(typeof(Collider2D))]
    public class HeartPickup : MonoBehaviour
    {
        public SpriteRenderer spriteRenderer;
        public string message = "¡Un corazón extra! Ahora Nico aguanta un golpe más.";

        Vector3 _base;
        bool _taken;

        void Awake()
        {
            if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            _base = transform.position;
        }

        void Update()
        {
            if (_taken) return;
            transform.position = _base + Vector3.up * Mathf.Sin(Time.time * 2.6f) * 0.1f;
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (_taken || other.GetComponent<PlayerController>() == null) return;
            var gm = GameManager.Instance;
            if (gm == null) return;
            _taken = true;
            gm.GainLife();
            AudioManager.Instance?.PlayHeart();
            FindFirstObjectByType<UIManager>()?.ShowMessage(message, 3f);
            StartCoroutine(Collect());
        }

        IEnumerator Collect()
        {
            Vector3 s0 = transform.localScale;
            float t = 0f;
            while (t < 0.3f)
            {
                t += Time.deltaTime;
                transform.localScale = s0 * (1f + t * 3f);
                if (spriteRenderer != null) spriteRenderer.color = new Color(1f, 1f, 1f, 1f - t / 0.3f);
                yield return null;
            }
            gameObject.SetActive(false);
        }
    }
}
