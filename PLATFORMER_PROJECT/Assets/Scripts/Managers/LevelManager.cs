using Com.IsartDigital.RainbowRage.Manager;
using UnityEngine;
using UnityEngine.Rendering;

// Author : Maïtson PIERRE
public class LevelManager : MonoBehaviour
{
    [SerializeField] private int _LevelNumber;
    private EventManager _EventManager;

    private void Start()
    {
        ConnectEvents();
    }

    private void ConnectEvents()
    {
        _EventManager = EventManager.GetInstance();
        _EventManager.onLevelRestartButtonPress += OnLevelRestartButtonPress;
        _EventManager.onLevelFinished += IncreaseLevelIndex;
        _EventManager.onLevelStart?.Invoke(gameObject.GetComponent<LevelManager>());
    }

    private void SendLevelIndex()
    {
        _EventManager.onRestartLevelRequest?.Invoke(_LevelNumber);
    }

    private void OnLevelRestartButtonPress()
    {
        SendLevelIndex();
    }

    private void DisconnectEvents()
    {
        _EventManager.onLevelRestartButtonPress -= OnLevelRestartButtonPress;
    }

    private void OnDisable()
    {
        DisconnectEvents();
    }

    private void IncreaseLevelIndex() => _LevelNumber++;

}
