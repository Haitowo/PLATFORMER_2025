using Com.IsartDigital.RainbowRage.Manager;
using System.Collections.Generic;
using UnityEngine;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Manager
{
    public class GameManager : MonoBehaviour
    {
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES
        [SerializeField] private GameObject[] _LevelsPrefab;

        private Vector2 _CheckPointLastPositionSaved;

        private EventManager _EventManager => EventManager.GetInstance();


        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // READY
        private void Start()
        {
            ConnectEvents();
        }

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // PROCESS
        private void Update()
        {

        }

        private void ConnectEvents()
        {
            _EventManager.onRestartLevelRequest += OnRestartLevelRequest;
            _EventManager.onPlayerCollideCheckpoints += SavePlayerPos;
            _EventManager.onReturnToMenuPress += OnReturnToMenuPress;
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
            Destroy(pLevel);
        }

        private void DisconnectEvents()
        {
            _EventManager.onRestartLevelRequest -= OnRestartLevelRequest;
            _EventManager.onPlayerCollideCheckpoints -= SavePlayerPos;
            _EventManager.onReturnToMenuPress -= OnReturnToMenuPress;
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