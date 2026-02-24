using Com.IsartDigital.RainbowRage.Controller;
using Com.IsartDigital.RainbowRage.Gameplay.Collidable;
using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.Other;
using System.Collections.Generic;
using UnityEngine;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Manager
{
    
    public class CheckpointManager : MonoBehaviour
    {
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES
        [SerializeField] private List<CheckPoints> _CheckPointsList = new List<CheckPoints>();
        [SerializeField] private PlayerController _PlayerPrefab;

        [HideInInspector] public int currentCheckPointIndex = 0;

        private EventManager _EventManager => EventManager.GetInstance();

        public static CheckpointManager Instance { get; private set; }

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // READY
        private void Start()
        {
            InitCheckpointsIndex();

            _EventManager.onPlayerCollideCheckpoints += SavePlayerPos;
            _EventManager.onPlayerDied += RespawnPlayer;

            Instance = this;
        }

        private void OnEnable() => EventManager.GetInstance().onLevelLoaded += ResetCheckpoint;

        private void ResetCheckpoint()
        {
            currentCheckPointIndex = 0;
        }

        private void SavePlayerPos(int pCheckpointIndex)
        {
            if (pCheckpointIndex < 0 || pCheckpointIndex >= _CheckPointsList.Count)
                return;

            currentCheckPointIndex = pCheckpointIndex;
            _EventManager.onSavingInfos?.Invoke();
        }

        private void InitCheckpointsIndex()
        {
            for (int i = 0; i < _CheckPointsList.Count; i++)
                _CheckPointsList[i].index = i;
        }

        private void RespawnPlayer()
        {
            if (_CheckPointsList == null || _CheckPointsList.Count == 0)
            {
                Debug.LogWarning(Utils.ERR_CHECKPOINTS);
                return;
            }

            Vector3 lSpawnPos = _CheckPointsList[currentCheckPointIndex].transform.position;
            _PlayerPrefab.Respawn(lSpawnPos);
            _EventManager.onPlayerRespawn?.Invoke();
        }

        private void OnDestroy()
        {
            Instance = null;
            _CheckPointsList.Clear();
        }

        private void OnDisable() => EventManager.GetInstance().onLevelLoaded -= ResetCheckpoint;
        
    }
}