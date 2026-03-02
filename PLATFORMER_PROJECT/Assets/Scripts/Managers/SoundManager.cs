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
        [SerializeField] public EventReference[] _LevelMusics;
        [SerializeField] private EventReference[] _Snapshots;

        private List<EventInstance> _ActiveSFX = new List<EventInstance>();

        private Bus _MasterBus;
        private Bus _SFXBus;

        public EventInstance _MusicInstance;

        private Dictionary<int, EventReference> _MusicByLevel = new();
        private Dictionary<EventReference, EventInstance> _ActiveSnapshots = new();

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

            _MasterBus = RuntimeManager.GetBus(Utils.BUS_MATER_PATH);
            EventManager.GetInstance().onGameOver += () => StopAllSFX(STOP_MODE.IMMEDIATE);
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

        public EventInstance PlaySound(EventReference pSound, Vector3 pPosition)
        {
            EventInstance lInstance = RuntimeManager.CreateInstance(pSound);
            lInstance.set3DAttributes(RuntimeUtils.To3DAttributes(pPosition));
            lInstance.start();
            _ActiveSFX.Add(lInstance);
            return lInstance;
        }

        public void PlayOneShotSound(EventReference pSound, Vector3 pPosition) => RuntimeManager.PlayOneShot(pSound, pPosition);

        public void PlayLevelMusic(int pLevelIndex)
        {
            if (_MusicByLevel.TryGetValue(pLevelIndex, out var lMusic))
                PlayMusic(lMusic);
        }

        public void PlaySnapshot(EventReference pSnapshot)
        {
            if (_ActiveSnapshots.ContainsKey(pSnapshot))
                return;

            EventInstance lInstance = RuntimeManager.CreateInstance(pSnapshot);
            lInstance.start();

            _ActiveSnapshots.Add(pSnapshot, lInstance);
        }

        public void StopSnapshot(EventReference pSnapshot)
        {
            if (_ActiveSnapshots.TryGetValue(pSnapshot, out EventInstance lInstance))
            {
                lInstance.stop(STOP_MODE.ALLOWFADEOUT);
                lInstance.release();
                _ActiveSnapshots.Remove(pSnapshot);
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

        public void StopSound(EventInstance pInstance, STOP_MODE pStopMode = STOP_MODE.ALLOWFADEOUT)
        {
            if (pInstance.isValid())
            {
                pInstance.stop(pStopMode);
                pInstance.release();
                _ActiveSFX.Remove(pInstance);
            }
        }

        public void StopAllSFX(STOP_MODE pStopMode = STOP_MODE.ALLOWFADEOUT)
        {
            for (int i = _ActiveSFX.Count - 1; i >= 0; i--)
            {
                if (_ActiveSFX[i].isValid())
                {
                    _ActiveSFX[i].stop(pStopMode);
                    _ActiveSFX[i].release();
                }
                _ActiveSFX.RemoveAt(i);
            }
        }

        public void PlayRandomSound(EventReference[] pEventPaths, Vector3 pPosition)
        {
            if (pEventPaths == null || pEventPaths.Length == 0) return;

            int lRandomIndex = Random.Range(0, pEventPaths.Length);
            PlaySound(pEventPaths[lRandomIndex], pPosition);
        }

        public void ChangeMusicVolume(float pValue) => RuntimeManager.StudioSystem.setParameterByName(Utils.GLOBAL_PARAM_MUSIC_VOLUME, pValue);

        public void ChangeSFXVolume(float pValue) => RuntimeManager.StudioSystem.setParameterByName(Utils.GLOBAL_PARAM_SFX_VOLUME, pValue);

        public void ChangeMasterVolume(float pValue) => _MasterBus.setVolume(pValue);

        private void ModifyGlobalParameter(string pName, float pValue)
        {
            RuntimeManager.StudioSystem.setParameterByName(pName, pValue);
        }

    }
}