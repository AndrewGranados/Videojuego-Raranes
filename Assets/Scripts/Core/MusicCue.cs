using UnityEngine;

namespace Raranes
{
    /// <summary>Indica que musica debe sonar al entrar en una escena.</summary>
    public class MusicCue : MonoBehaviour
    {
        public AudioClip clip;
        public bool stopMusic;

        void Start()
        {
            if (stopMusic)
            {
                AudioManager.Instance?.StopMusic();
                return;
            }

            if (clip != null) AudioManager.Instance?.PlayMusic(clip);
        }
    }
}
