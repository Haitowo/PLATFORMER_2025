using System;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private Dictionary<string, GameObject> _AlreadyLoadedMenus = new Dictionary<string, GameObject>();

    private Stack<GameObject> _InteractibleMenus = new Stack<GameObject>();
    private EventManager _EventManager;

    private void Start()
    {
        ConnectEvents();
    }

    private void ConnectEvents()
    {
        _EventManager = EventManager.GetInstance();
        _EventManager.onStartGameButtonPress += OnStartGameButtonPress;
    }


    private void Update()
    {
        //if (Input.GetMouseButtonDown(0)) ExitMenu();
    }

    private void ShowMenu(GameObject pMenuPrefab)
    {
        GameObject lMenu;
        bool lIsAlreadyOnDictionnary = _AlreadyLoadedMenus.ContainsKey(pMenuPrefab.name);

        if (lIsAlreadyOnDictionnary)
        {
            lMenu = _AlreadyLoadedMenus[pMenuPrefab.name].gameObject;
            lMenu.SetActive(true);
        }
        else
        {
            lMenu = Instantiate(pMenuPrefab); 
            _AlreadyLoadedMenus.Add(pMenuPrefab.name, lMenu);
        }

        _InteractibleMenus.Push(pMenuPrefab);
    }

    private void ExitMenu()
    {
        GameObject lMenu = _InteractibleMenus.Peek();
        lMenu.SetActive(false);

        _InteractibleMenus.Pop();
    }

    private void OnStartGameButtonPress(GameObject pMenuPrefab)
    {
        ShowMenu(pMenuPrefab);

        Debug.Log("SPAWN");
    }

    private void DisconnectEvents()
    {
        _EventManager.onStartGameButtonPress -= OnStartGameButtonPress;
    }

}
