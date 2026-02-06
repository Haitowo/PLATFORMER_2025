using Com.IsartDigital.RainbowRage.Manager;
using UnityEngine;
using UnityEngine.Rendering;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private int _LevelNumber;
    private EventManager _EventManager;

    private void Awake()
    {

    }

    private void Start()
    {
        ConnectEvents();
    }


    private void Update()
    {
        //if (Input.GetKeyUp(KeyCode.Escape)) EventManager.GetInstance().onLevelRestartButtonPress?.Invoke(gameObject, _LevelNumber);
    }

    private void ConnectEvents()
    {
        _EventManager = EventManager.GetInstance();
        _EventManager.onLevelRestartButtonPress += OnLevelRestartButtonPress;
    }

    private void RequestLevelRestart()
    {
        _EventManager.onRestartLevelRequest?.Invoke(gameObject, _LevelNumber);
    }


    private void OnLevelRestartButtonPress()
    {
        RequestLevelRestart();
    }

    private void DisconnectEvents()
    {
        _EventManager.onLevelRestartButtonPress -= OnLevelRestartButtonPress;
    }

    private void OnDisable()
    {
        DisconnectEvents();
    }

}
