using Com.IsartDigital.RainbowRage.Manager;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject[] _LevelsPrefab;
    [SerializeField] private GameObject _Level;
    private EventManager _EventManager;

    private void Start()
    {
        ConnectEvents();
    }

    
    private void Update()
    {
        
    }


    private void ConnectEvents()
    {
        _EventManager = EventManager.GetInstance();
        _EventManager.onLevelRestartButtonPress += OnLevelRestartButtonPress;
    }

    private void RestartLevel(GameObject pLevel, int pLevelNumber)
    {
        Destroy(pLevel);
        Instantiate(_LevelsPrefab[pLevelNumber]);
    }

    private void OnLevelRestartButtonPress(GameObject pLevel, int pLevelNumber)
    {
        RestartLevel(pLevel, pLevelNumber);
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
