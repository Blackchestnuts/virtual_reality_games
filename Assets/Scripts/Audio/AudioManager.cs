/// <summary>
/// 音频管理器
/// 管理背景音乐和音效播放
/// </summary>

using UnityEngine;
using System.Collections.Generic;

namespace PixelAdventure.Audio
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("=== 音频设置 ===")]
        [SerializeField] private AudioSource bgmSource;
        [SerializeField] private int sfxPoolSize = 10;
        [SerializeField] [Range(0f, 1f)] private float masterVolume = 1f;
        [SerializeField] [Range(0f, 1f)] private float bgmVolume = 0.5f;
        [SerializeField] [Range(0f, 1f)] private float sfxVolume = 0.7f;

        [Header("=== 音效库 ===")]
        [SerializeField] private List<NamedAudioClip> sfxClips = new List<NamedAudioClip>();

        private Dictionary<string, AudioClip> _sfxDictionary;
        private List<AudioSource> _sfxPool;
        private int _sfxPoolIndex;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            InitializeSFXPool();
            BuildSFXDictionary();
        }

        private void InitializeSFXPool()
        {
            _sfxPool = new List<AudioSource>();
            for (int i = 0; i < sfxPoolSize; i++)
            {
                GameObject sfxObj = new GameObject($"SFX_{i}");
                sfxObj.transform.SetParent(transform);
                AudioSource source = sfxObj.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.volume = sfxVolume * masterVolume;
                _sfxPool.Add(source);
            }
        }

        private void BuildSFXDictionary()
        {
            _sfxDictionary = new Dictionary<string, AudioClip>();
            foreach (NamedAudioClip namedClip in sfxClips)
            {
                if (!_sfxDictionary.ContainsKey(namedClip.name))
                {
                    _sfxDictionary.Add(namedClip.name, namedClip.clip);
                }
            }
        }

        /// <summary>
        /// 播放背景音乐
        /// </summary>
        public void PlayBGM(AudioClip clip, bool loop = true)
        {
            if (bgmSource == null) return;

            bgmSource.clip = clip;
            bgmSource.loop = loop;
            bgmSource.volume = bgmVolume * masterVolume;
            bgmSource.Play();
        }

        /// <summary>
        /// 停止背景音乐
        /// </summary>
        public void StopBGM()
        {
            if (bgmSource != null) bgmSource.Stop();
        }

        /// <summary>
        /// 播放音效
        /// </summary>
        public void PlaySFX(string clipName, float volumeMultiplier = 1f)
        {
            if (_sfxDictionary == null || !_sfxDictionary.ContainsKey(clipName)) return;

            AudioClip clip = _sfxDictionary[clipName];
            PlaySFX(clip, volumeMultiplier);
        }

        /// <summary>
        /// 播放音效（直接传入AudioClip）
        /// </summary>
        public void PlaySFX(AudioClip clip, float volumeMultiplier = 1f)
        {
            if (clip == null) return;

            AudioSource source = _sfxPool[_sfxPoolIndex];
            source.clip = clip;
            source.volume = sfxVolume * masterVolume * volumeMultiplier;
            source.Play();

            _sfxPoolIndex = (_sfxPoolIndex + 1) % _sfxPool.Count;
        }

        /// <summary>
        /// 设置主音量
        /// </summary>
        public void SetMasterVolume(float volume)
        {
            masterVolume = Mathf.Clamp01(volume);
            UpdateVolumes();
        }

        /// <summary>
        /// 设置BGM音量
        /// </summary>
        public void SetBGMVolume(float volume)
        {
            bgmVolume = Mathf.Clamp01(volume);
            UpdateVolumes();
        }

        /// <summary>
        /// 设置SFX音量
        /// </summary>
        public void SetSFXVolume(float volume)
        {
            sfxVolume = Mathf.Clamp01(volume);
            UpdateVolumes();
        }

        private void UpdateVolumes()
        {
            if (bgmSource != null)
            {
                bgmSource.volume = bgmVolume * masterVolume;
            }
            foreach (AudioSource source in _sfxPool)
            {
                source.volume = sfxVolume * masterVolume;
            }
        }
    }

    [System.Serializable]
    public class NamedAudioClip
    {
        public string name;
        public AudioClip clip;
    }
}
