using Com.IsartDigital.RainbowRage.Controller;
using Com.IsartDigital.RainbowRage.Gameplay.ModularCam;
using System;
using System.Xml.Linq;
using UnityEngine;
using UnityEngine.UI;


// Author : Ma�tson PIERRE

namespace Com.IsartDigital.RainbowRage.Manager
{
    public class EventManager : MonoBehaviour
    {
        private static EventManager _Instance;
        private const string NAME = "EventManager";
        private const string ERROR_MESSAGE = "Another EventManager instance has been detected and destroyed.";

        public Action<GameObject> onShowMenuButtonPress;
        public Action<int> onLoadLevelButtonPress;
        public Action onLevelLoaded;
        public Action onSettingsButtonPress;
        public Action onExitMenuButtonPress;
        public Action<GameObject> onReturnToMenuPress;
        public Action onLevelRestartButtonPress;
        public Action onShowLeaderboardButtonPress;
        public Action<GameObject> onLevelStart;
        public Action<int> onRestartLevelRequest;
        public Action<GameObject> onHudSpawn;
        public Action<bool> onJumpScreenButtonPress;
        public Action<bool> onChargeScreenButtonPress;
        public Action onGroundSmashScreenButtonPress;
        public Action<bool> onGround;
        public Action onPause;
        public Action onPlayerLoggedIn;
        public Action onCollectibleCollected;
        public Action onGraphicTrigger;
        public Action<Collider2D> onPlayerDestroyObstacle;
        public Action onActivateCombo;
        public Action onPlayerDied;
        public Action<int> onPlayerCollideCheckpoints;
        public Action onSavingInfos;
        public Action onActivateParticles;
        public Action onDisableParticles;
        public Action<GameObject> onPlayerBounce;
        public Action onLevelFinished;
        public Action<int> onSwitchLevel;
        public Action<float, float, float, Action, float, Texture2D> onTransitionCalled;
        public Action onTransitionFinished;
        public Action<PlayerController> onPlayerSpawned;
        public Action onPlayerRespawn;
        public Action<int> onCallLevelToLoad;
        public Action onSplashBlood;
        public Action onGameOver;
        public Action<ModularCamera> onCameraSpawn;

        public Action onHeartExplosion;
        public Action onOutroEnd;

        private void Awake()
        {
            CheckInstance();
        }

        private void CheckInstance()
        {
            if (_Instance != null && _Instance == this)
            {
                Destroy(gameObject);
                Debug.LogError(ERROR_MESSAGE);
            }
            else _Instance = this;
        }

        public static EventManager GetInstance()

        {
            if (_Instance == null) _Instance = new GameObject(NAME).AddComponent<EventManager>();
            return _Instance;
        }

        private void OnDisable()
        {
            _Instance = null;
        }
    }
}
