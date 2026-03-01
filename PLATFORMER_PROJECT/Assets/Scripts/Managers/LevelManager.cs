using Com.IsartDigital.RainbowRage.Controller;
using Com.IsartDigital.RainbowRage.Gameplay.ModularCam;
using Com.IsartDigital.RainbowRage.Login;
using Com.IsartDigital.RainbowRage.Manager;
using FMODUnity;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEditor.Experimental.GraphView.GraphView;
using CustomSignals = Com.IsartDigital.RainbowRage.Manager.EventManager;

// Author : Maïtson PIERRE
public class LevelManager : MonoBehaviour
{
    [SerializeField] private int _LevelNumber;

    private float _DurationTransition = 1f;
    private const float CUTOFF_VALUE_MIN = -1;
    private const float CUTOFF_VALUE_MAX = 2;

    private CustomSignals _EventManager;

    private ModularCamera _CurrentCameraLevel;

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
        _EventManager.onLevelStart?.Invoke(gameObject.GetComponent<LevelManager>());
    }

    private void SendLevelIndex()
    {
        _EventManager.onRestartLevelRequest?.Invoke(_LevelNumber);
    }

    private void OnLevelRestartButtonPress()
    {
        SendLevelIndex();
        Debug.Log("RESTART REQUEST");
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
