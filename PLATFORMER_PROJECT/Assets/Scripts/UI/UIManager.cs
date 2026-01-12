using System;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject _PausePrefab;
    [SerializeField] private GameObject _TitlecardPrefab;
    [SerializeField] private GameObject _SettingsPrefab;
    [SerializeField] private GameObject _LevelSelectorPrefab;
    [SerializeField] private GameObject _WinScreenPrefab;
    [SerializeField] private GameObject _GameOverPrefab;

    private Stack<GameObject> _ExistingMenus;

    private void Start()
    {
        _ExistingMenus = new Stack<GameObject>();

        _ExistingMenus.Push(Instantiate(_TitlecardPrefab));
        _ExistingMenus.Push(Instantiate(_PausePrefab));

    }


    private void Update()
    {
        if (Input.GetMouseButtonDown(0)) ExitMenu();
    }

    private void ExitMenu()
    {
        Destroy(_ExistingMenus.Peek());
        _ExistingMenus.Pop();
    }


}
