using Com.IsartDigital.RainbowRage.Controller;
using Com.IsartDigital.RainbowRage.Gameplay.ModularCam;
using Com.IsartDigital.RainbowRage.Login;
using Com.IsartDigital.RainbowRage.Manager;
using FMODUnity;
using UnityEngine;
using UnityEngine.Rendering;
using CustomSignals = Com.IsartDigital.RainbowRage.Manager.EventManager;

// Author : Maïtson PIERRE
public class LevelManager : MonoBehaviour
{
    [SerializeField] private int _LevelNumber;

    private CustomSignals _EventManager;

    private SoundManager _SoundManager => SoundManager.Instance;
    private SaveManager _SaveManager => SaveManager.Instance;

    private void Start()
    {
        ConnectEvents();
        SetCurrentLevelForSave();
        SetLevelMusic(_LevelNumber);
    }

    private void ConnectEvents()
    {
        _EventManager = CustomSignals.GetInstance();

        _EventManager.onLevelRestartButtonPress += OnLevelRestartButtonPress;
        _EventManager.onLevelFinished += IncreaseLevelIndex;
        _EventManager.onLevelStart?.Invoke(gameObject);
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
        _EventManager.onLevelFinished -= IncreaseLevelIndex;
    }

    private void OnDisable()
    {
        DisconnectEvents();
    }

    private void IncreaseLevelIndex()
    {
        _LevelNumber++;
        SetCurrentLevelForSave();
        _EventManager.onSwitchLevel?.Invoke(_LevelNumber);
    }

    private void SetLevelMusic(int pLevelIndex) => _SoundManager.PlayLevelMusic(pLevelIndex);

    private void SetCurrentLevelForSave()
    {
        if (_SaveManager == null) return;

        _SaveManager.CurrentLevel = $"LEVEL {_LevelNumber + 1}";
    }

}
