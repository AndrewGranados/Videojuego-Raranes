using System.Collections;
using UnityEngine;

namespace Raranes
{
    /// <summary>
    /// Servicio de audio persistente. Volúmenes independientes de música y efectos,
    /// cambio de música con mezcla gradual (crossfade) y una capa de tensión sincronizada
    /// con la música del bosque que sube cuando Ssspencer está cerca.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Música")]
        public AudioClip menuMusic;
        public AudioClip forestMusic;
        public AudioClip gameOverMusic;
        public AudioClip victoryMusic;
        [Tooltip("Capa de tensión (mismo tempo y duración que forestMusic)")]
        public AudioClip tensionMusic;
        public AudioClip burrowMusic;
        [Tooltip("Nivel 2: música del bosque profundo y su capa de tensión (mismo tempo y duración)")]
        public AudioClip deepForestMusic;
        public AudioClip deepTensionMusic;
        [Tooltip("Nivel 4: música del territorio de Ssspencer y su capa de tensión (mismo tempo y duración)")]
        public AudioClip territoryMusic;
        public AudioClip territoryTension;
        [Tooltip("Nivel 3 — El pantano")] public AudioClip swampMusic;
        public AudioClip swampTension;
        [Tooltip("Nivel 5 — La gran manzana")] public AudioClip finalMusic;
        public AudioClip finalTension;

        [Header("Efectos")]
        public AudioClip jumpSfx;
        public AudioClip landSfx;
        public AudioClip appleSfx;
        public AudioClip detectSfx;
        public AudioClip captureSfx;
        public AudioClip winSfx;
        public AudioClip clickSfx;
        public AudioClip hurtSfx;
        public AudioClip heartSfx;
        public AudioClip fallSfx;
        public AudioClip burrowSfx;

        [Header("Ssspencer")]
        public AudioClip snakeAlertSfx;
        public AudioClip snakeChaseSfx;
        public AudioClip snakeMoveSfx;
        public AudioClip snakeCaptureSfx;
        public AudioClip snakeAmbientSfx;

        [Range(0f, 1f)] public float masterVolume = 1f;
        [Range(0f, 1f)] public float musicVolume = 0.6f;
        [Range(0f, 1f)] public float sfxVolume = 0.8f;
        public float crossfadeTime = 0.9f;

        AudioSource _musicA, _musicB, _tension, _sfx;
        AudioSource _active;
        float _activeGain = 1f, _otherGain;
        float _tensionTarget, _tensionLevel;
        Coroutine _fade;

        public float MasterVolume => masterVolume;
        public float MusicVolume => musicVolume;
        public float SfxVolume => sfxVolume;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            if (Application.isPlaying) DontDestroyOnLoad(gameObject);

            _musicA = NewSource(true);
            _musicB = NewSource(true);
            _tension = NewSource(true);
            _sfx = NewSource(false);
            _active = _musicA;

            Load();
            Apply();
        }

        AudioSource NewSource(bool loop)
        {
            var s = gameObject.AddComponent<AudioSource>();
            s.loop = loop; s.playOnAwake = false; s.spatialBlend = 0f;
            return s;
        }

        void Load()
        {
            masterVolume = PlayerPrefs.GetFloat("raranes_master", masterVolume);
            musicVolume = PlayerPrefs.GetFloat("raranes_music", musicVolume);
            sfxVolume = PlayerPrefs.GetFloat("raranes_sfx", sfxVolume);
        }

        void Save()
        {
            PlayerPrefs.SetFloat("raranes_master", masterVolume);
            PlayerPrefs.SetFloat("raranes_music", musicVolume);
            PlayerPrefs.SetFloat("raranes_sfx", sfxVolume);
            PlayerPrefs.Save();
        }

        float MusicBase => masterVolume * musicVolume;

        void Apply()
        {
            AudioSource other = _active == _musicA ? _musicB : _musicA;
            if (_active != null) _active.volume = MusicBase * _activeGain * (1f - 0.55f * _tensionLevel);
            if (other != null) other.volume = MusicBase * _otherGain;
            if (_tension != null) _tension.volume = MusicBase * _tensionLevel * 0.9f;
            if (_sfx != null) _sfx.volume = masterVolume * sfxVolume;
        }

        void Update()
        {
            _tensionLevel = Mathf.MoveTowards(_tensionLevel, _tensionTarget, Time.unscaledDeltaTime * 0.8f);
            Apply();
        }

        public void SetMasterVolume(float v) { masterVolume = Mathf.Clamp01(v); Apply(); Save(); }
        public void SetMusicVolume(float v) { musicVolume = Mathf.Clamp01(v); Apply(); Save(); }
        public void SetSfxVolume(float v) { sfxVolume = Mathf.Clamp01(v); Apply(); Save(); }

        /// <summary>0 = tranquilo, 1 = Ssspencer encima. Solo suena con la música del bosque.</summary>
        public void SetTension(float t) => _tensionTarget = Mathf.Clamp01(t);

        public void PlayMusic(AudioClip clip)
        {
            if (clip == null || _active == null) return;
            if (_active.clip == clip && _active.isPlaying) return;

            AudioSource next = _active == _musicA ? _musicB : _musicA;
            next.clip = clip;
            next.time = 0f;
            next.Play();

            // La capa de tensión acompaña a la música de cada bosque, sincronizada.
            AudioClip layer = clip == forestMusic ? tensionMusic
                : clip == deepForestMusic ? deepTensionMusic
                : clip != null && clip == territoryMusic ? territoryTension
                : clip != null && clip == finalMusic ? finalTension
                : clip != null && clip == swampMusic ? swampTension : null;
            if (layer != null)
            {
                _tension.clip = layer;
                _tension.timeSamples = 0;
                _tension.Play();
            }
            else
            {
                _tension.Stop();
                _tensionTarget = 0f; _tensionLevel = 0f;
            }

            if (_fade != null) StopCoroutine(_fade);
            _fade = StartCoroutine(Crossfade(next));
        }

        IEnumerator Crossfade(AudioSource next)
        {
            AudioSource prev = _active;
            _active = next;
            float t = 0f;
            while (t < crossfadeTime)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / crossfadeTime);
                _activeGain = k; _otherGain = 1f - k;
                yield return null;
            }
            _activeGain = 1f; _otherGain = 0f;
            if (prev != null && prev != _active) { prev.Stop(); prev.clip = null; }
            _fade = null;
        }

        public void StopMusic()
        {
            if (_fade != null) { StopCoroutine(_fade); _fade = null; }
            _musicA.Stop(); _musicB.Stop(); _tension.Stop();
            _musicA.clip = null; _musicB.clip = null;
            _tensionTarget = 0f; _tensionLevel = 0f;
        }

        void Play(AudioClip clip, float scale = 1f)
        {
            if (clip == null || _sfx == null) return;
            _sfx.PlayOneShot(clip, Mathf.Clamp01(scale));
        }

        public void PlayJump() => Play(jumpSfx, 0.8f);
        public void PlayLand() => Play(landSfx, 0.6f);
        public void PlayApple() => Play(appleSfx);
        public void PlayDetect() => Play(detectSfx, 0.8f);
        public void PlayCapture() => Play(captureSfx);
        public void PlayWin() => Play(winSfx);
        public void PlayClick() => Play(clickSfx, 0.9f);
        public void PlayHurt() => Play(hurtSfx);
        public void PlayHeart() => Play(heartSfx);
        public void PlayFall() => Play(fallSfx);
        public void PlayBurrow() => Play(burrowSfx);

        public void PlaySnakeAlert(float volume = 1f) => Play(snakeAlertSfx, 0.95f * volume);
        public void PlaySnakeChase(float volume = 1f) => Play(snakeChaseSfx, 0.85f * volume);
        public void PlaySnakeMove(float volume = 1f) => Play(snakeMoveSfx, 0.45f * volume);
        public void PlaySnakeCapture(float volume = 1f) => Play(snakeCaptureSfx, 0.95f * volume);
        public void PlaySnakeAmbient(float volume = 1f) => Play(snakeAmbientSfx, 0.4f * volume);
    }
}
