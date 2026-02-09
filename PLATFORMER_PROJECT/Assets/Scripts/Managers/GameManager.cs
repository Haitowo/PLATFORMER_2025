using Com.IsartDigital.RainbowRage.Manager;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

// Author : Florian MAJCHER, Maïtson PIERRE - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Manager
{
    public class GameManager : MonoBehaviour
    {
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES
        [SerializeField] private GameObject[] _LevelsPrefab;

        private Vector2 _CheckPointLastPositionSaved;

        private EventManager _EventManager => EventManager.GetInstance();

        private bool _Paused;
        private const float PAUSED_TIME_VALUE = 0.001f;
        private const float UNPAUSED_TIME_VALUE = 1f;

        LevelManager _CurrentLevel;

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // READY
        private void Start()
        {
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

        private void SavePlayerPos(Vector2 pCurrentPlayerPosition)
        {
            if(_CheckPointLastPositionSaved != null)
                _CheckPointLastPositionSaved = pCurrentPlayerPosition;

            Debug.Log($"Position saved : {_CheckPointLastPositionSaved}");
        }
    }
}