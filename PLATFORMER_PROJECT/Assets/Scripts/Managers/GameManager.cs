using Com.IsartDigital.RainbowRage.Controller;
using Com.IsartDigital.RainbowRage.Gameplay.Collidable;
using Com.IsartDigital.RainbowRage.Other;
using System.Collections.Generic;
using UnityEngine;

// Author : Florian MAJCHER & Maitson PIERRE - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Manager
{
    public class GameManager : MonoBehaviour
    {
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES
        [SerializeField] private GameObject[] _LevelsPrefab;
        [SerializeField] private List<CheckPoints> _CheckPointsList = new List<CheckPoints>();
        [SerializeField] private PlayerController _PlayerPrefab;

        [HideInInspector] public int currentCheckPointIndex = 0;

        private bool _Paused;
        private const float PAUSED_TIME_VALUE = .001f;
        private const float UNPAUSED_TIME_VALUE = 1f;

        private EventManager _EventManager => EventManager.GetInstance();

        public static GameManager Instance { get; private set; }

        LevelManager _CurrentLevel;

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // READY
        private void Awake() => Instance = this;

        private void Start()
        {
            InitCheckpointsIndex();
            ConnectEvents();
        }
        
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // PROCESS
        private void Update()
        {
  
        }

        private void TogglePause()
        {
            Time.timeScale = _Paused ? UNPAUSED_TIME_VALUE : PAUSED_TIME_VALUE;
            _Paused = !_Paused;
        }

        private void ConnectEvents()
        {
            _EventManager.onRestartLevelRequest += OnRestartLevelRequest;
            _EventManager.onPlayerCollideCheckpoints += SavePlayerPos;
            _EventManager.onPlayerDied += RespawnPlayer;
            _EventManager.onReturnToMenuPress += OnReturnToMenuPress;
            _EventManager.onLevelStart += OnLevelStart;
            _EventManager.onPause += OnPause;
        }

        private void RestartLevel(int pLevelNumber)
        {
            if (_CurrentLevel != null)
            {
                Destroy(_CurrentLevel.gameObject); 
            }

            Instantiate(_LevelsPrefab[pLevelNumber]);
        }

        private void OnRestartLevelRequest(int pLevelNumber)
        {
            RestartLevel(pLevelNumber);
        }

        private void OnReturnToMenuPress(GameObject pMenu)
        {
            if (_CurrentLevel != null)
            {
                Destroy(_CurrentLevel.gameObject);
            }
        }

        private void OnPause()
        {
            if (_CurrentLevel == null)
            {
                Debug.LogError("LEVEL INSTANCE INVALID! CAN'T PAUSE");
                return;
            }
            else TogglePause();

        }

        private void DisconnectEvents()
        {

            _EventManager.onRestartLevelRequest -= OnRestartLevelRequest;
            _EventManager.onPlayerCollideCheckpoints -= SavePlayerPos;
            _EventManager.onPlayerDied -= RespawnPlayer;
            _EventManager.onReturnToMenuPress -= OnReturnToMenuPress;
            _EventManager.onLevelStart -= OnLevelStart;
            _EventManager.onPause -= OnPause;
        }

        private void OnLevelStart(LevelManager pLevel)
        {
            _CurrentLevel = pLevel;
        }

        private void OnDisable()
        {
            DisconnectEvents();
        }

        private void SavePlayerPos(int pCheckpointIndex)
        {
            if (pCheckpointIndex < 0 || pCheckpointIndex >= _CheckPointsList.Count)
                return;

            currentCheckPointIndex = pCheckpointIndex;
            _EventManager.onSavingInfos?.Invoke();
            Debug.Log($"Checkpoint {currentCheckPointIndex} reached !");
        }

        private void InitCheckpointsIndex()
        {
            for (int i = 0; i < _CheckPointsList.Count; i++)
                _CheckPointsList[i].index = i;
        }

        private void RespawnPlayer()
        {
            Debug.Log("RESPAWN");
            if (_CheckPointsList == null || _CheckPointsList.Count == 0)
            {
                Debug.LogWarning(Utils.ERR_CHECKPOINTS);
                return;
            }

            Vector3 lSpawnPos = _CheckPointsList[currentCheckPointIndex].transform.position;
            _PlayerPrefab.Respawn(lSpawnPos);
        }
    }
}