using Com.IsartDigital.RainbowRage.Controller;
using Com.IsartDigital.RainbowRage.Gameplay.Collidable;
using Com.IsartDigital.RainbowRage.Gameplay.ModularCam;
using Com.IsartDigital.RainbowRage.Other;
using FMODUnity;
using System.Collections.Generic;
using UnityEngine;

// Author : Florian MAJCHER & Maïtson PIERRE - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Manager
{
    public class GameManager : MonoBehaviour
    {
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES
        [SerializeField] private GameObject[] _LevelsPrefab;
        [SerializeField] private GameObject _PauseMenuPrefab;

        private bool _Paused;
        private const float PAUSED_TIME_VALUE = .00001f;
        private const float UNPAUSED_TIME_VALUE = 1f;

        private EventManager _EventManager => EventManager.GetInstance();

        private ModularCamera _CurrentCameraLevel;

        public static GameManager Instance { get; private set; }

        private LevelManager _CurrentLevel;
        private PlayerController _CurrentPlayer;

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // READY
        private void Awake() => Instance = this;

        private void Start()
        {
            ConnectEvents();
            LockScreenToLandscapeOnly();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                _EventManager.onShowMenuButtonPress?.Invoke(_PauseMenuPrefab);
                _EventManager.onPause?.Invoke();
            }
        }

        private void LockScreenToLandscapeOnly()
        {
            Screen.orientation = ScreenOrientation.AutoRotation;
            Screen.autorotateToPortrait = Screen.autorotateToPortrait = false;
        }

        private void TogglePause()
        {
            Time.timeScale = _Paused ? UNPAUSED_TIME_VALUE : PAUSED_TIME_VALUE;
            _Paused = !_Paused;
        }

        private void ConnectEvents()
        {
            _EventManager.onRestartLevelRequest += OnRestartLevelRequest;
            _EventManager.onReturnToMenuPress += OnReturnToMenuPress;
            _EventManager.onLevelStart += OnLevelStart;
            _EventManager.onPause += OnPause;
        }

        private void RestartLevel(int pLevelNumber)
        {
            if (_CurrentLevel != null)
            {
                Destroy(_CurrentLevel.gameObject);
                _CurrentLevel = null;
                _CurrentCameraLevel = null;
            }

            GameObject lLevelGO = Instantiate(_LevelsPrefab[pLevelNumber]);
            _CurrentLevel = lLevelGO.GetComponent<LevelManager>();
            _CurrentCameraLevel = lLevelGO.GetComponentInChildren<ModularCamera>();
            _CurrentPlayer = lLevelGO.GetComponentInChildren<PlayerController>();
            _CurrentCameraLevel.SetTarget(_CurrentPlayer.transform);
        }

        private void OnRestartLevelRequest(int pLevelNumber) => RestartLevel(pLevelNumber);
        
        private void OnReturnToMenuPress(GameObject pMenu)
        {
            if (_CurrentLevel != null)
            {
                Destroy(_CurrentLevel.gameObject);
                Time.timeScale = UNPAUSED_TIME_VALUE;
                _CurrentLevel = null;
            }
        }

        private void OnPause()
        {
            TogglePause();
        }

        private void DisconnectEvents()
        {
            _EventManager.onRestartLevelRequest -= OnRestartLevelRequest;
            _EventManager.onReturnToMenuPress -= OnReturnToMenuPress;
            _EventManager.onLevelStart -= OnLevelStart;
            _EventManager.onPause -= OnPause;
        }

        private void OnLevelStart(LevelManager pLevel) => _CurrentLevel = pLevel;
        
        private void OnDisable() => DisconnectEvents();
    }
}