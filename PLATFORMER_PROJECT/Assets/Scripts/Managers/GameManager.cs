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
        [SerializeField] private GameObject _GameOverPrefab;

        private bool _Paused;
        public bool gameOver;
        private const float PAUSED_TIME_VALUE = .00001f;
        private const float UNPAUSED_TIME_VALUE = 1f;

        private EventManager _EventManager => EventManager.GetInstance();

        private ModularCamera _CurrentCameraLevel;

        public static GameManager Instance { get; private set; }

        private GameObject _CurrentLevel;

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
            Screen.orientation = ScreenOrientation.LandscapeRight;
        }

        private void TogglePause()
        {
            Time.timeScale = _Paused ? UNPAUSED_TIME_VALUE : PAUSED_TIME_VALUE;

            RuntimeManager.StudioSystem.setParameterByName("PAUSE", _Paused ? Mathf.Round(PAUSED_TIME_VALUE) : Mathf.Round(UNPAUSED_TIME_VALUE));

            _Paused = !_Paused;
        }

        private void ConnectEvents()
        {
            _EventManager.onRestartLevelRequest += OnRestartLevelRequest;
            _EventManager.onReturnToMenuPress += OnReturnToMenuPress;
            _EventManager.onLevelStart += OnLevelStart;
            _EventManager.onGameOver += OnGameOver;
            _EventManager.onPause += OnPause;

            //_EventManager.onHeartExplosion += OnHeartExplosion;
        }

        private void RestartLevel(int pLevelNumber)
        {
            if (_CurrentLevel != null)
            {
                Destroy(_CurrentLevel.gameObject);
                _CurrentLevel = null;
                _CurrentCameraLevel = null;
            }
        }

        private void OnRestartLevelRequest(int pLevelNumber) => RestartLevel(pLevelNumber);
        
        private void OnReturnToMenuPress(GameObject pMenu)
        {
            if (_CurrentLevel != null)
            {
                gameOver = false;
                Destroy(_CurrentLevel.gameObject);
                _CurrentLevel = null;
            }
        }

        private void OnGameOver()
        {
            _EventManager.onShowMenuButtonPress?.Invoke(_GameOverPrefab);
            gameOver = true;
        }

        private void OnPause()
        {
            TogglePause();
        }

        private void OnHeartExplosion()
        {
            Destroy(_CurrentLevel);
        }

        private void DisconnectEvents()
        {
            _EventManager.onRestartLevelRequest -= OnRestartLevelRequest;
            _EventManager.onReturnToMenuPress -= OnReturnToMenuPress;
            _EventManager.onLevelStart -= OnLevelStart;
            _EventManager.onGameOver -= OnGameOver;
            _EventManager.onPause -= OnPause;
        }

        private void OnLevelStart(GameObject pLevel) => _CurrentLevel = pLevel;
        
        private void OnDisable() => DisconnectEvents();
    }
}