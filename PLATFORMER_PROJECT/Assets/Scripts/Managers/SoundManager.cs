using Com.IsartDigital.RainbowRage.Other;
using FMOD.Studio;
using FMODUnity;
using System.Collections.Generic;
using UnityEngine;
using STOP_MODE = FMOD.Studio.STOP_MODE;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Manager
{
    
    public class SoundManager : MonoBehaviour
    {
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES
        [SerializeField] private EventReference[] _LevelMusics;
        [SerializeField] private EventReference[] _Snapshots;

        private const float MAX_SOUND_VALUE = 1f;
        private const float MIN_SOUND_VALUE = 0f;

        private Bus _MusicVCA;
        private Bus _SFXVCA;

        private EventInstance _MusicInstance;

        private Dictionary<int, EventReference> _MusicByLevel = new();
        private Dictionary<string, EventInstance> _ActiveSnapshots = new();

        public static SoundManager Instance { get; private set; }

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // READY
        private void Awake()
        {
            #region SINGLETON
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            #endregion

            _MusicVCA = RuntimeManager.GetBus(Utils.BUS_MUSIC_PATH);
            _SFXVCA = RuntimeManager.GetBus(Utils.BUS_SFX_PATH);

            SetupMusicLevels();
        }

        private void SetupMusicLevels()
        {
            for (int i = 0; i < _LevelMusics.Length; i++)
                _MusicByLevel.Add(i, _LevelMusics[i]);
        }

        public void PlayMusic(EventReference pEventPath)
        {
            StopMusic();

            _MusicInstance = RuntimeManager.CreateInstance(pEventPath);
            _MusicInstance.start();
        }

        public void PlayLevelMusic(int pLevelIndex)
        {
            if (_MusicByLevel.TryGetValue(pLevelIndex, out var lMusic))
                PlayMusic(lMusic);
        }

        public void PlaySnapshot(EventReference pSnapshot)
        {
            if (_ActiveSnapshots.ContainsKey(pSnapshot.Path))
                return;

            EventInstance lInstance = RuntimeManager.CreateInstance(pSnapshot);
            lInstance.start();

            _ActiveSnapshots.Add(pSnapshot.Path, lInstance);
        }

        public void StopSnapshot(EventReference pSnapshot)
        {
            if (_ActiveSnapshots.TryGetValue(pSnapshot.Path, out EventInstance lInstance))
            {
                lInstance.stop(STOP_MODE.ALLOWFADEOUT);
                lInstance.release();
                _ActiveSnapshots.Remove(pSnapshot.Path);
            }
        }

        public void StopMusic()
        {
            if (_MusicInstance.isValid())
            {
                _MusicInstance.stop(STOP_MODE.IMMEDIATE);
                _MusicInstance.release();
                _MusicInstance.clearHandle();
            }
        }

        public void PlaySound(EventReference pSound, Vector3 pPosition) => RuntimeManager.PlayOneShot(pSound, pPosition);

        public void PlayRandomSound(EventReference[] pEventPaths, Vector3 pPosition)
        {
            if (pEventPaths == null || pEventPaths.Length == 0) return;

            int lRandomIndex = Random.Range(0, pEventPaths.Length);
            PlaySound(pEventPaths[lRandomIndex], pPosition);
        }

        public void ChangeMusicVolume(float pValue) => _MusicVCA.setVolume(Mathf.Lerp(MIN_SOUND_VALUE, MAX_SOUND_VALUE, pValue));
        
        public void ChangeSFXVolume(float pValue) => _SFXVCA.setVolume(Mathf.Lerp(MIN_SOUND_VALUE, MAX_SOUND_VALUE, pValue));
        
    }
}