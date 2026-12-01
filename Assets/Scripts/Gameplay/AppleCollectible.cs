using System.Collections;
using UnityEngine;

namespace Raranes
{
    public class AppleCollectible : MonoBehaviour
    {
        public SpriteRenderer spriteRenderer;
        public Collider2D trigger;
        public float bobAmplitude = 0.08f;
        public float bobSpeed = 2.2f;

        Vector3 _basePosition;
        float _phase;
        bool _collected;

        public bool Collected => _collected;

        void Awake()
        {
            if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            if (trigger == null) trigger = GetComponent<Collider2D>();
            _basePosition = transform.position;
            _phase = (transform.position.x * 0.7f) % (Mathf.PI * 2f);
        }

        void Update()
        {
            if (_collected) return;
            transform.position = _basePosition + Vector3.up * (Mathf.Sin(Time.time * bobSpeed + _phase) * bobAmplitude);
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (_collected) return;
            if (other.GetComponent<PlayerController>() == null) return;

            GameManager gm = GameManager.Instance;
            if (gm == null || !gm.CollectApple()) return;

            _collected = true;
            if (trigger != null) trigger.enabled = false;
            AudioManager.Instance?.PlayApple();
            StartCoroutine(CollectRoutine());
        }

        IEnumerator CollectRoutine()
        {
            Vector3 startScale = transform.localScale;
            float t = 0f;

            while (t < 0.18f)
            {
                t += Time.deltaTime;
                transform.localScale = startScale * (1f + t * 3f);
                if (spriteRenderer != null)
                    spriteRenderer.color = new Color(1f, 1f, 1f, Mathf.Clamp01(1f - t * 4f));
                yield return null;
            }

            transform.localScale = startScale;
            if (spriteRenderer != null) spriteRenderer.color = Color.white;
            gameObject.SetActive(false);
        }

        public void ResetApple()
        {
            StopAllCoroutines();
            gameObject.SetActive(true);
            transform.position = _basePosition;
            transform.localScale = Vector3.one;
            if (spriteRenderer != null) spriteRenderer.color = Color.white;
            if (trigger != null) trigger.enabled = true;
            _collected = false;
        }
    }
}
