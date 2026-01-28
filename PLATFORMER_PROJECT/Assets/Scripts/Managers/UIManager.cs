using Com.IsartDigital.RainbowRage.Other;
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;


// Author : Maïtson PIERRE

namespace Com.IsartDigital.RainbowRage.Manager
{ 
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private GameObject _LoginMenu;
        [SerializeField] private GameObject _CreateAccountMenu;

        [SerializeField] private GameObject _Titlecard;

        [SerializeField] private GameObject[] _Levels;

        private Dictionary<string, GameObject> _AlreadyLoadedMenus = new Dictionary<string, GameObject>();
        private Stack<GameObject> _InteractibleMenus = new Stack<GameObject>();

        private EventManager _EventManager;


        private void Awake()
        {
            ConnectEvents();
            GetLoginMenus();
        }

        private void ConnectEvents()
        {
            _EventManager = EventManager.GetInstance();

            _EventManager.onShowMenuButtonPress += OnShowMenuButtonPress;
            _EventManager.onExitMenuButtonPress += OnExitMenuButtonPress;
            _EventManager.onLoadLevelButtonPress += OnLoadLevelButtonPress;
            _EventManager.onPlayerLoggedIn += OnPlayerLoggedIn;
            _EventManager.onLevelRestartButtonPress += OnLevelRestartButtonPress;
        }

        private void GetLoginMenus()
        {
            GetAndLogExistingMenu(_CreateAccountMenu);
            GetAndLogExistingMenu(_LoginMenu);
        }

        private void GetAndLogExistingMenu(GameObject pMenuPrefab)
        {
            _AlreadyLoadedMenus.Add(pMenuPrefab.name, pMenuPrefab);
            GameObject lMenu = _AlreadyLoadedMenus[pMenuPrefab.name].gameObject;
            _InteractibleMenus.Push(lMenu);
        }

        private void ShowMenu(GameObject pMenuPrefab)
        {
            GameObject lMenu;
            bool lHasMenuAlreadyBeenLoaded = _AlreadyLoadedMenus.ContainsKey(pMenuPrefab.name);

            if (lHasMenuAlreadyBeenLoaded)
            {
                lMenu = _AlreadyLoadedMenus[pMenuPrefab.name].gameObject;
                lMenu.SetActive(true);
            }
            else
            {
                lMenu = Instantiate(pMenuPrefab);
                _AlreadyLoadedMenus.Add(pMenuPrefab.name, lMenu);
            }

            _InteractibleMenus.Push(lMenu);
        }

        private void ExitCurrentMenu()
        {
            GameObject lMenu = _InteractibleMenus.Peek();
            lMenu.SetActive(false);

            _InteractibleMenus.Pop();
        }

        private void HideAllMenus()
        {
            while (_AlreadyLoadedMenus.Count > 0)
            {
                ExitCurrentMenu();
            }
        }

        private void OnShowMenuButtonPress(GameObject pMenuPrefab)
        {
            ShowMenu(pMenuPrefab);
        }

        private void OnExitMenuButtonPress()
        {
            ExitCurrentMenu();
        }

        private void OnLoadLevelButtonPress(int pLevelNumber)
        {
            //SceneManager.LoadScene("LVL1_PROTO"); // J'ai add ca pour test mais voila
            Instantiate(_Levels[pLevelNumber]);
            HideAllMenus();
        }

        private void OnPlayerLoggedIn()
        {
            ShowMenu(_Titlecard);
        }

        private void OnLevelRestartButtonPress(GameObject pLevel, int pLevelNumber)
        {
            GameObject lHud = GameObject.Find(Utils.PC_HUD);
            if (lHud == null) lHud = GameObject.Find(Utils.MOBILE_HUD);

            Destroy(lHud);
        }

        private void DisconnectEvents()
        {
            _EventManager.onShowMenuButtonPress -= OnShowMenuButtonPress;
            _EventManager.onExitMenuButtonPress -= OnExitMenuButtonPress;
            _EventManager.onLoadLevelButtonPress -= OnLoadLevelButtonPress;
            _EventManager.onPlayerLoggedIn -= OnPlayerLoggedIn;
            _EventManager.onLevelRestartButtonPress -= OnLevelRestartButtonPress;
        }

        private void OnDisable()
        {
            DisconnectEvents();
        }
    }
}
