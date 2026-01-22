using System;
using System.Xml.Linq;
using UnityEngine;

public class EventManager : MonoBehaviour
{
    private static EventManager _Instance;
    private const string NAME = "EventManager";
    private const string ERROR_MESSAGE = "Another EventManager instance has been detected and destroyed.";

    public Action<GameObject> onStartGameButtonPress;
    public Action<int> onLoadLevelButtonPress;
    public Action onSettingsButtonPress;
    public Action onExitMenuButtonPress;
    public Action onLevelRestartButtonPress;
    public Action onPause;
    public Action onPlayerLoggedIn;
    public Action onPlayerDestroyObstacle;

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
