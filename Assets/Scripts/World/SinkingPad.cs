using System.Collections;
using UnityEngine;

namespace Raranes
{
    /// <summary>
    /// Nenúfar viejo (Nivel 3): aguanta a Nico solo un momento. Si se queda parado encima,
    /// tiembla, se oscurece y se hunde; un rato después vuelve a flotar.
    /// Va junto a un <see cref="CanopyDeck"/>: al hundirse, su collider se apaga y el agua
    /// (<see cref="WaterZone"/>) ya no lo cuenta como lugar seguro.
    /// </summary>
    [RequireComponent(typeof(CanopyDeck))]
    public class SinkingPad : MonoBehaviour
    {
        public SpriteRenderer spriteRenderer;
        [Tooltip("Segundos que aguanta a Nico parado encima")]
        public float sinkDelay = 0.9f;
        [Tooltip("Segundos que pasa bajo el agua antes de volver a flotar")]
        public float sunkTime = 2.6f;

        Collider2D _col;
        PlayerController _pc;
        float _standing;
        bool _sunk;
        Vector3 _baseScale;
        Color _baseColor = Color.white;

        public bool IsSunk => _sunk;

        void Awake()
        {
            _col = GetComponent<Collider2D>();
            if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                _baseScale = spriteRenderer.transform.localScale;
                _baseColor = spriteRenderer.color;
            }
        }

        void Update()
        {
            if (_sunk) return;
            if (_pc == null) { _pc = FindFirstObjectByType<PlayerController>(); if (_pc == null) return; }

            bool on = !_pc.IsHopping && !_pc.IsCaptured && _col.OverlapPoint(_pc.transform.position);
            _standing = on ? _standing + Time.deltaTime : Mathf.Max(0f, _standing - Time.deltaTime * 0.5f);

            if (spriteRenderer != null)
            {
                // aviso: tiembla y se oscurece mientras Nico está encima
                float k = Mathf.Clamp01(_standing / sinkDelay);
                float wobble = k > 0f ? Mathf.Sin(Time.time * 38f) * 0.05f * k : 0f;
                spriteRenderer.transform.localScale = _baseScale * (1f - 0.08f * k + wobble);
                spriteRenderer.color = Color.Lerp(_baseColor, new Color(0.45f, 0.5f, 0.35f, _baseColor.a), k);
            }
            if (_standing >= sinkDelay) StartCoroutine(SinkRoutine());
        }

        /// <summary>Lo hunde ya (también lo usan las pruebas).</summary>
        public void SinkNow()
        {
            if (!_sunk) StartCoroutine(SinkRoutine());
        }

        IEnumerator SinkRoutine()
        {
            _sunk = true;
            _standing = 0f;
            _col.enabled = false;
            float t = 0f;
            while (t < 0.35f)
            {
                t += Time.deltaTime;
                if (spriteRenderer != null)
                {
                    float k = t / 0.35f;
                    spriteRenderer.transform.localScale = _baseScale * Mathf.Lerp(0.92f, 0.6f, k);
                    spriteRenderer.color = new Color(0.35f, 0.42f, 0.32f, Mathf.Lerp(_baseColor.a, 0.12f, k));
                }
                yield return null;
            }
            yield return new WaitForSeconds(sunkTime);
            t = 0f;
            while (t < 0.5f)
            {
                t += Time.deltaTime;
                if (spriteRenderer != null)
                {
                    float k = t / 0.5f;
                    spriteRenderer.transform.localScale = _baseScale * Mathf.Lerp(0.6f, 1f, k);
                    spriteRenderer.color = Color.Lerp(new Color(0.35f, 0.42f, 0.32f, 0.12f), _baseColor, k);
                }
                yield return null;
            }
            _col.enabled = true;
            _sunk = false;
        }
    }
}
