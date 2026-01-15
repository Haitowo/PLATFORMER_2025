using System;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject _LoginMenu;
    [SerializeField] private GameObject[] _Levels;

    private Dictionary<string, GameObject> _AlreadyLoadedMenus = new Dictionary<string, GameObject>();
    private Stack<GameObject> _InteractibleMenus = new Stack<GameObject>();

    private EventManager _EventManager;

    private void Start()
    {
        ConnectEvents();
        ShowLoginMenu();
    }

    private void ConnectEvents()
    {
        _EventManager = EventManager.GetInstance();
        _EventManager.onStartGameButtonPress += OnStartGameButtonPress;
        _EventManager.onExitMenuButtonPress += OnExitMenuButtonPress;
        _EventManager.onLoadLevelButtonPress += OnLoadLevelButtonPress;
    }


    private void Update()
    {
 
    }

    private void ShowLoginMenu() 
    {
        ShowMenu(_LoginMenu);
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

    private void OnStartGameButtonPress(GameObject pMenuPrefab)
    {
        ShowMenu(pMenuPrefab);
    }

    private void OnExitMenuButtonPress()
    {
        ExitCurrentMenu();
    }

    private void OnLoadLevelButtonPress(int pLevelNumber)
    {
        Instantiate(_Levels[pLevelNumber]);
        HideAllMenus();
    }

    private void DisconnectEvents()
    {
        _EventManager.onStartGameButtonPress -= OnStartGameButtonPress;
        _EventManager.onExitMenuButtonPress -= OnExitMenuButtonPress;
        _EventManager.onLoadLevelButtonPress -= OnLoadLevelButtonPress;
    }

    private void OnDisable()
    {
        DisconnectEvents();
    }
}
