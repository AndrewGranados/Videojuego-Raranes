using UnityEngine;

namespace Raranes
{
    /// <summary>
    /// Servicio de audio persistente. Volumenes independientes de musica y efectos.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Musica")]
        public AudioClip menuMusic;
        public AudioClip forestMusic;
        public AudioClip gameOverMusic;
        public AudioClip victoryMusic;

        [Header("Efectos")]
        public AudioClip jumpSfx;
        public AudioClip landSfx;
        public AudioClip appleSfx;
        public AudioClip detectSfx;
        public AudioClip captureSfx;
        public AudioClip winSfx;
        public AudioClip clickSfx;
        public AudioClip hurtSfx;

        [Header("Ssspencer")]
        public AudioClip snakeAlertSfx;
        public AudioClip snakeChaseSfx;
        public AudioClip snakeMoveSfx;
        public AudioClip snakeCaptureSfx;
        public AudioClip snakeAmbientSfx;

        [Range(0f, 1f)] public float masterVolume = 1f;
        [Range(0f, 1f)] public float musicVolume = 0.6f;
        [Range(0f, 1f)] public float sfxVolume = 0.8f;

        AudioSource _music;
        AudioSource _sfx;

        public float MasterVolume => masterVolume;
        public float MusicVolume => musicVolume;
        public float SfxVolume => sfxVolume;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            if (Application.isPlaying) DontDestroyOnLoad(gameObject);

            _music = gameObject.AddComponent<AudioSource>();
            _music.loop = true;
            _music.playOnAwake = false;
            _music.spatialBlend = 0f;

            _sfx = gameObject.AddComponent<AudioSource>();
            _sfx.loop = false;
            _sfx.playOnAwake = false;
            _sfx.spatialBlend = 0f;

            Load();
            Apply();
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

        void Apply()
        {
            if (_music != null) _music.volume = masterVolume * musicVolume;
            if (_sfx != null) _sfx.volume = masterVolume * sfxVolume;
        }

        public void SetMasterVolume(float v) { masterVolume = Mathf.Clamp01(v); Apply(); Save(); }
        public void SetMusicVolume(float v) { musicVolume = Mathf.Clamp01(v); Apply(); Save(); }
        public void SetSfxVolume(float v) { sfxVolume = Mathf.Clamp01(v); Apply(); Save(); }

        public void PlayMusic(AudioClip clip)
        {
            if (clip == null || _music == null) return;
            if (_music.clip == clip && _music.isPlaying) return;

            _music.clip = clip;
            _music.loop = true;
            _music.volume = masterVolume * musicVolume;
            _music.Play();
        }

        public void StopMusic()
        {
            if (_music == null) return;
            _music.Stop();
            _music.clip = null;
        }

        void Play(AudioClip clip, float scale = 1f)
        {
            if (clip == null || _sfx == null) return;
            _sfx.PlayOneShot(clip, Mathf.Clamp01(masterVolume * sfxVolume * scale));
        }

        public void PlayJump() => Play(jumpSfx);
        public void PlayLand() => Play(landSfx, 0.8f);
        public void PlayApple() => Play(appleSfx);
        public void PlayDetect() => Play(detectSfx);
        public void PlayCapture() => Play(captureSfx);
        public void PlayWin() => Play(winSfx);
        public void PlayClick() => Play(clickSfx, 0.9f);
        public void PlayHurt() => Play(hurtSfx);

        public void PlaySnakeAlert(float volume = 1f) => Play(snakeAlertSfx, 0.95f * volume);
        public void PlaySnakeChase(float volume = 1f) => Play(snakeChaseSfx, 0.85f * volume);
        public void PlaySnakeMove(float volume = 1f) => Play(snakeMoveSfx, 0.55f * volume);
        public void PlaySnakeCapture(float volume = 1f) => Play(snakeCaptureSfx, 0.95f * volume);
        public void PlaySnakeAmbient(float volume = 1f) => Play(snakeAmbientSfx, 0.45f * volume);
    }
}
