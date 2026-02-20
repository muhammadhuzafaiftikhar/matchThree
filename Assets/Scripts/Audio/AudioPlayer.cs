using Match3.ScriptableObjects;
using Match3.Utility;
using UnityEngine;

namespace Match3.Audio
{
    public class AudioPlayer : Singleton<AudioPlayer>
    {
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioSource musicSource;

        private AudioConfig _config;

        protected override void Awake()
        {
            base.Awake();
            EnsureAudioSources();
        }

        private void EnsureAudioSources()
        {
            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
                sfxSource.playOnAwake = false;
            }
            if (musicSource == null)
            {
                musicSource = gameObject.AddComponent<AudioSource>();
                musicSource.playOnAwake = false;
                musicSource.loop = true;
                musicSource.volume = 0.5f;
            }
        }

        public void Initialize(AudioConfig config)
        {
            _config = config;
            EnsureAudioSources();
        }

        public void PlayClip(AudioClip clip)
        {
            if (clip == null || sfxSource == null) return;
            sfxSource.PlayOneShot(clip);
        }

        public void PlaySwap() => PlayClip(_config?.swapSound);
        public void PlayMatch() => PlayClip(_config?.matchSound);
        public void PlayCascade() => PlayClip(_config?.cascadeSound);
        public void PlaySpecialActivate() => PlayClip(_config?.specialActivateSound);
        public void PlayButtonClick() => PlayClip(_config?.buttonClickSound);
        public void PlayGameOver() => PlayClip(_config?.gameOverSound);
        public void PlayLevelComplete() => PlayClip(_config?.levelCompleteSound);

        public void SetSFXVolume(float volume)
        {
            if (sfxSource != null)
                sfxSource.volume = Mathf.Clamp01(volume);
        }

        public void SetMusicVolume(float volume)
        {
            if (musicSource != null)
                musicSource.volume = Mathf.Clamp01(volume);
        }
    }
}
