using System;
using UnityEngine;

namespace Raranes
{
    [Serializable]
    public class SpriteAnimation
    {
        public string name;
        public Sprite[] frames;
        public float fps = 10f;
        public bool loop = true;
    }

    /// <summary>
    /// Reproductor de animaciones por sprites. Sustituye al Animator para mantener
    /// los clips generados por el proyecto bajo control y evitar estados rotos.
    /// </summary>
    public class SpriteAnimator : MonoBehaviour
    {
        public SpriteRenderer target;
        public SpriteAnimation[] animations;
        public string defaultState = "Idle";

        SpriteAnimation _current;
        int _frame;
        float _timer;

        void Awake()
        {
            if (target == null) target = GetComponent<SpriteRenderer>();
        }

        void Start()
        {
            if (_current == null && animations != null && animations.Length > 0)
                Play(defaultState, true);
        }

        public void Play(string state, bool restart = false)
        {
            SpriteAnimation a = Find(state);
            if (a == null) return;
            if (!restart && a == _current) return;

            _current = a;
            _frame = 0;
            _timer = 0f;
            ApplyFrame();
        }

        void Update()
        {
            if (_current == null || _current.frames == null || _current.frames.Length == 0) return;

            _timer += Time.deltaTime;
            float step = 1f / Mathf.Max(0.01f, _current.fps);

            while (_timer >= step)
            {
                _timer -= step;
                _frame++;
                if (_frame >= _current.frames.Length)
                    _frame = _current.loop ? 0 : _current.frames.Length - 1;
            }

            ApplyFrame();
        }

        void ApplyFrame()
        {
            if (target == null || _current == null || _current.frames == null || _current.frames.Length == 0) return;
            target.sprite = _current.frames[Mathf.Clamp(_frame, 0, _current.frames.Length - 1)];
        }

        public SpriteAnimation Find(string state)
        {
            if (animations == null) return null;
            for (int i = 0; i < animations.Length; i++)
                if (animations[i] != null && animations[i].name == state) return animations[i];
            return null;
        }
    }
}
