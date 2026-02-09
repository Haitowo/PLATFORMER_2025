using Com.IsartDigital.RainbowRage.Gameplay.Collidable;
using Com.IsartDigital.RainbowRage.Login;
using Com.IsartDigital.RainbowRage.Manager;
using System.Collections.Generic;
using Unity.VisualScripting;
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

        [HideInInspector] public int currentCheckPointIndex = 0;

        private bool _Paused;
        private const float PAUSED_TIME_VALUE = .001f;
        private const float UNPAUSED_TIME_VALUE = 1f;

        private EventManager _EventManager => EventManager.GetInstance();

        public static GameManager Instance { get; private set; }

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
            if (Input.GetKeyUp(KeyCode.Escape)) _EventManager.onPause?.Invoke();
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
            _EventManager.onReturnToMenuPress += OnReturnToMenuPress;
            _EventManager.onPause += OnPause;
        }

        private void RestartLevel(GameObject pLevel, int pLevelNumber)
        {
            Destroy(pLevel);
            Instantiate(_LevelsPrefab[pLevelNumber]);
        }

        private void OnRestartLevelRequest(GameObject pLevel, int pLevelNumber)
        {
            RestartLevel(pLevel, pLevelNumber);
        }

        private void OnReturnToMenuPress(GameObject pLevel, GameObject pMenu)
        {
            if (pLevel != null) Destroy(pLevel);
        }

        private void OnPause()
        {
            TogglePause();
        }

        private void DisconnectEvents()
        {
            _EventManager.onRestartLevelRequest -= OnRestartLevelRequest;
            _EventManager.onPlayerCollideCheckpoints -= SavePlayerPos;
            _EventManager.onReturnToMenuPress -= OnReturnToMenuPress;
            _EventManager.onPause -= OnPause;

            TogglePause();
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
    }
}