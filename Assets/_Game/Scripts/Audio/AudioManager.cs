using System.Collections.Generic;
using UnityEngine;
using CarRoutePuzzle.Core;
using CarRoutePuzzle.Save;

namespace CarRoutePuzzle.Audio
{
    /// <summary>
    /// Centralized event-driven audio manager for background music and throttled SFX playback.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [SerializeField] private AudioLibrary library;
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;

        private readonly Dictionary<SfxType, float> _lastPlayedTime = new Dictionary<SfxType, float>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            if (musicSource == null)
            {
                musicSource = gameObject.AddComponent<AudioSource>();
                musicSource.loop = true;
                musicSource.playOnAwake = false;
            }

            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
                sfxSource.loop = false;
                sfxSource.playOnAwake = false;
            }
        }

        private void OnEnable()
        {
            EventManager.OnPlaySfx += HandlePlaySfx;
            EventManager.OnSettingsChanged += ApplySavedSettings;
        }

        private void OnDisable()
        {
            EventManager.OnPlaySfx -= HandlePlaySfx;
            EventManager.OnSettingsChanged -= ApplySavedSettings;
        }

        public void ApplySavedSettings()
        {
            var data = SaveManager.Data;
            if (musicSource != null)
            {
                musicSource.volume = data.musicVolume;
                musicSource.mute = data.musicMuted;
            }
            if (sfxSource != null)
            {
                sfxSource.volume = data.sfxVolume;
                sfxSource.mute = data.sfxMuted;
            }
        }

        public void PlayBackgroundMusic()
        {
            if (library == null || library.bgmPuzzleTheme == null || musicSource == null) return;
            if (musicSource.clip == library.bgmPuzzleTheme && musicSource.isPlaying) return;

            musicSource.clip = library.bgmPuzzleTheme;
            musicSource.loop = true;
            ApplySavedSettings();
            musicSource.Play();
        }

        public void PlaySfx(SfxType type)
        {
            if (library == null || sfxSource == null) return;
            if (SaveManager.Data.sfxMuted || SaveManager.Data.sfxVolume <= 0.001f) return;

            float minCooldown = GetCooldownForSfx(type);
            float now = Time.unscaledTime;
            if (_lastPlayedTime.TryGetValue(type, out float last) && (now - last) < minCooldown)
            {
                return;
            }

            AudioClip clip = library.GetSfxClip(type);
            if (clip == null) return;

            _lastPlayedTime[type] = now;
            sfxSource.PlayOneShot(clip, SaveManager.Data.sfxVolume);
        }

        private void HandlePlaySfx(SfxType type)
        {
            PlaySfx(type);
        }

        private static float GetCooldownForSfx(SfxType type)
        {
            switch (type)
            {
                case SfxType.BlockMove: return 0.12f;
                case SfxType.InvalidMove: return 0.20f;
                case SfxType.CarDrive: return 0.55f;
                case SfxType.StarReward: return 0.08f;
                default: return 0.05f;
            }
        }
    }
}
