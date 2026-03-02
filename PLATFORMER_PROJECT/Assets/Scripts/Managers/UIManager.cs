using Com.IsartDigital.RainbowRage.Gameplay.ModularCam;
using Com.IsartDigital.RainbowRage.Other;
using Com.IsartDigital.RainbowRage.UI.Buttons;
using DG.Tweening;
using FMOD.Studio;
using FMODUnity;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


// Author : Maïtson PIERRE

namespace Com.IsartDigital.RainbowRage.Manager
{ 
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private GameObject _LoginMenu;
        [SerializeField] private GameObject _CreateAccountMenu;
        [SerializeField] private GameObject _SettingsMenu;

        [SerializeField] private GameObject _Titlecard;
        [SerializeField] private GameObject _UICamera;

        [SerializeField] private GameObject _IntroPrefab;
        [SerializeField] private GameObject _OutroPrefab;
        [SerializeField] private GameObject[] _Levels;

        [SerializeField] private EventReference _SFXClick;
        [SerializeField] private EventReference _MenuMusic;

        [SerializeField] private Texture2D _TransitionTexture;

        [SerializeField] private GameObject _Credits;

        private EventInstance _MenuMusicInstance;
        private GameObject _Hud;
        private GameObject _CurrentLevel;

        private Dictionary<string, GameObject> _AlreadyLoadedMenus = new Dictionary<string, GameObject>();
        private Stack<GameObject> _InteractibleMenus = new Stack<GameObject>();

        private EventManager _EventManager;

        private ModularCamera _CurrentCameraLevel;

        private float _DurationTransition = 1f;
        private const float CUTOFF_VALUE_MIN = -1;
        private const float CUTOFF_VALUE_MAX = 2;

        private int _CurrentLevelIndex = 0;

        private SoundManager _SoundManager => SoundManager.Instance;

        private void Start()
        {
            ConnectEvents();
            GetLoginMenus();


            _MenuMusicInstance = RuntimeManager.CreateInstance(_MenuMusic);
            _MenuMusicInstance.start();
            SetupSettingsMenu();
        }

        private void ConnectEvents()
        {
            _EventManager = EventManager.GetInstance();

            _EventManager.onShowMenuButtonPress += OnShowMenuButtonPress;
            _EventManager.onExitMenuButtonPress += OnExitMenuButtonPress;
            _EventManager.onLoadLevelButtonPress += OnTransitionCalled;
            _EventManager.onSwitchLevel += OnTransitionCalled;
            _EventManager.onPlayerLoggedIn += OnPlayerLoggedIn;
            _EventManager.onLevelRestartButtonPress += OnRestartLevelPress;
            _EventManager.onReturnToMenuPress += OnReturnToMenuPress;
            _EventManager.onHudSpawn += OnHudSpawn;
            _EventManager.onOutroEnd += ActivateCredits;

            LoadLevelButton.onLoadIntro += OnLoadIntro;
            EventManager.GetInstance().onHeartExplosion += OnHeartExplosion;
        }

        private void SetupSettingsMenu()
        {
            ShowMenu(_SettingsMenu);
            ExitCurrentMenu();
        }

        private void GetLoginMenus()
        {
            GetAndLogExistingMenu(_CreateAccountMenu);
            GetAndLogExistingMenu(_LoginMenu);
        }

        private bool IsMenuAlreadyLoaded(GameObject pMenuPrefab)
        {
            return _AlreadyLoadedMenus.ContainsKey(pMenuPrefab.name);
        }

        private void GetAndLogExistingMenu(GameObject pMenuPrefab)
        {
            if (!IsMenuAlreadyLoaded(pMenuPrefab))
            {
                _AlreadyLoadedMenus.Add(pMenuPrefab.name, pMenuPrefab);
            }

            GameObject lMenu = _AlreadyLoadedMenus[pMenuPrefab.name].gameObject;
            _InteractibleMenus.Push(lMenu);
        }

        private void ShowMenu(GameObject pMenuPrefab)
        {
            GameObject lMenu;

            if (IsMenuAlreadyLoaded(pMenuPrefab))
            {
                lMenu = _AlreadyLoadedMenus[pMenuPrefab.name].gameObject;
            }
            else
            {
                lMenu = Instantiate(pMenuPrefab);
                _AlreadyLoadedMenus.Add(pMenuPrefab.name, lMenu);
            }

            _InteractibleMenus.Push(lMenu);
            AnimateShowMenu(lMenu);
        }

        private void ExitCurrentMenu()
        {
            if (_AlreadyLoadedMenus.Count == 0) return;

            GameObject lMenu = _InteractibleMenus.Peek();
            AnimateHideMenu(lMenu);

            _InteractibleMenus.Pop();
        }

        private void HideAllMenus()
        {
            bool lIsStackAndDictionnaryEmpty = _InteractibleMenus.Count == 0 && _AlreadyLoadedMenus.Count == 0;
            if (lIsStackAndDictionnaryEmpty) return;

            int lLength = _InteractibleMenus.Count - 1; 
            for (int i = 0; i < lLength; i++)
            {
                ExitCurrentMenu();
            }
        }

        private void DestroyHud()
        {
            Destroy(_Hud);
        }

        private void GetHudInstance(GameObject pHud)
        {
            _Hud = pHud;
        }

        private void OnShowMenuButtonPress(GameObject pMenuPrefab)
        {
            ShowMenu(pMenuPrefab);
        }

        private void OnExitMenuButtonPress()
        {
            ExitCurrentMenu();
        }

        private void OnTransitionCalled(int pLevelNumber)
        {
            _CurrentLevelIndex = pLevelNumber;
            _EventManager.onTransitionCalled?.Invoke(CUTOFF_VALUE_MAX, CUTOFF_VALUE_MIN, _DurationTransition, LoadPendingLevel, 0f, _TransitionTexture);
        }

        private void LoadPendingLevel()
        {
            _SoundManager.StopAllSFX();
            _UICamera.SetActive(false);
            LoadLevel(_CurrentLevelIndex);
        }

        private void LoadLevel(int pLevelNumber)
        {
            if (_CurrentLevel != null)
                GeneralReset();

            _MenuMusicInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            _EventManager.onTransitionCalled?.Invoke(CUTOFF_VALUE_MIN, CUTOFF_VALUE_MAX, _DurationTransition, null, 0f, _TransitionTexture);
            _CurrentLevel = Instantiate(_Levels[pLevelNumber]);
            _EventManager.onLevelLoaded?.Invoke();
            HideAllMenus();
            _SoundManager.PlayLevelMusic(pLevelNumber);
            _SettingsMenu.SetActive(false);
        }

        private void OnPlayerLoggedIn()
        {
            _SoundManager.PlaySound(_SFXClick, transform.position);
            ShowMenu(_Titlecard);
        }

        private void OnRestartLevelPress()
        {
            GeneralReset();
            _CurrentLevel = Instantiate(_Levels[_CurrentLevelIndex]);
        }

        private void OnReturnToMenuPress(GameObject pMenu)
        {
            _CurrentLevel = null;
            _CurrentCameraLevel = null;
            _UICamera.SetActive(true);
            HideAllMenus();
            DestroyHud();
            ShowMenu(pMenu);
            _MenuMusicInstance.start();
        }

        private void OnHudSpawn(GameObject pHud)
        {
            GetHudInstance(pHud);
        }


        private void OnLoadIntro()
        {
            HideAllMenus();
            ShowMenu(_IntroPrefab);
            _MenuMusicInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        }

        private void OnHeartExplosion()
        {
            Debug.Log("EXPLODE");
            ShowMenu(_OutroPrefab);
        }

        private void GeneralReset()
        {
            DestroyHud();
            Destroy(_CurrentLevel);
            _SoundManager.StopAllSFX();
            Destroy(_CurrentCameraLevel);
            _CurrentLevel = null;
            _CurrentCameraLevel = null;
        }

        private void DisconnectEvents()
        {
            _EventManager.onShowMenuButtonPress -= OnShowMenuButtonPress;
            _EventManager.onExitMenuButtonPress -= OnExitMenuButtonPress;
            _EventManager.onLoadLevelButtonPress -= OnTransitionCalled;
            _EventManager.onPlayerLoggedIn -= OnPlayerLoggedIn;
            _EventManager.onLevelRestartButtonPress -= OnRestartLevelPress;
            _EventManager.onReturnToMenuPress -= OnReturnToMenuPress;
            _EventManager.onHudSpawn -= OnHudSpawn;

            LoadLevelButton.onLoadIntro -= OnLoadIntro;
        }

        private void AnimateShowMenu(GameObject pMenu)
        {
            pMenu.SetActive(true);

            foreach (Transform lChild in pMenu.transform)
            {
                if (lChild.name == "Background")
                    continue;

                lChild.localScale = Vector3.zero;

                Sequence lSequence = DOTween.Sequence().SetUpdate(true);
                lSequence.Append(lChild.DOScale(1.1f, 0.25f).SetEase(Ease.OutBack));
                lSequence.Append(lChild.DOScale(1f, 0.1f));
            }
        }

        private void AnimateHideMenu(GameObject pMenu)
        {
            foreach (Transform lChild in pMenu.transform)
            {
                if (lChild.name == "Background")
                    continue;

                Sequence lSequence = DOTween.Sequence().SetUpdate(true);
                lSequence.Append(lChild.DOScale(0f, 0.2f).SetEase(Ease.InBack));
                lSequence.OnComplete(() =>
                {
                    pMenu.SetActive(false);
                    foreach (Transform c in pMenu.transform)
                        c.localScale = Vector3.one;
                });
            }
        }

        private void ActivateCredits() => _Credits.gameObject.SetActive(true);

        private void OnDisable()
        {
            DisconnectEvents();
        }
    }
}
