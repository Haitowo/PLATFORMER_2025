using Com.IsartDigital.RainbowRage.Other;
using System;
using System.Collections.Generic;
using System.Linq;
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

        private GameObject _Hud;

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
            _EventManager.onRestartLevelRequest += OnRestartLevelRequest;
            _EventManager.onReturnToMenuPress += OnReturnToMenuPress;
            _EventManager.onHudSpawn += OnHudSpawn;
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

            //Debug.Log("DICO: " + _AlreadyLoadedMenus.Count + "STACK: " + _InteractibleMenus.Count);
        }

        private void ShowMenu(GameObject pMenuPrefab)
        {
            GameObject lMenu;

            if (IsMenuAlreadyLoaded(pMenuPrefab))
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
            if (_AlreadyLoadedMenus.Count == 0) return;

            GameObject lMenu = _InteractibleMenus.Peek();
            lMenu.SetActive(false);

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
            GameObject lHud = GameObject.Find(Utils.PC_HUD);
            if (lHud == null) lHud = GameObject.Find(Utils.MOBILE_HUD);

            Destroy(lHud);
        }

        private void GetHudInstance(GameObject pHud)
        {
            _Hud = pHud;
            //Debug.Log("DICO: " + _AlreadyLoadedMenus.Count + "STACK: " + _InteractibleMenus.Count);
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

        private void OnRestartLevelRequest(GameObject pLevel, int pLevelNumber)
        {
            DestroyHud();
        }

        private void OnReturnToMenuPress(GameObject pLevel, GameObject pMenu)
        {
            HideAllMenus();
            DestroyHud();
            ShowMenu(pMenu);
        }

        private void OnHudSpawn(GameObject pHud)
        {
            GetHudInstance(pHud);
        }

        private void DisconnectEvents()
        {
            _EventManager.onShowMenuButtonPress -= OnShowMenuButtonPress;
            _EventManager.onExitMenuButtonPress -= OnExitMenuButtonPress;
            _EventManager.onLoadLevelButtonPress -= OnLoadLevelButtonPress;
            _EventManager.onPlayerLoggedIn -= OnPlayerLoggedIn;
            _EventManager.onRestartLevelRequest -= OnRestartLevelRequest;
            _EventManager.onReturnToMenuPress -= OnReturnToMenuPress;
            _EventManager.onHudSpawn -= OnHudSpawn;
        }

        private void OnDisable()
        {
            DisconnectEvents();
        }
    }
}
