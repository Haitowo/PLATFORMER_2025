using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.Other;
using Com.IsartDigital.RainbowRage.UI.Buttons;
using UnityEngine;
using UnityEngine.Rendering;

public class ReturnToMenuButton : ShowMenuButton
{
    private GameObject _CurrentLevel;

    private void OnEnable()
    {
        GetLevelInstance();
    }

    protected override void OnClick()
    {
        EventManager lEventManager = EventManager.GetInstance();
        lEventManager.onReturnToMenuPress?.Invoke(_CurrentLevel, _MenuPrefab);
    }

    private void GetLevelInstance()
    {
        _CurrentLevel = GameObject.Find(Utils.LEVEL_ONE_NAME);
        if (_CurrentLevel == null) _CurrentLevel = GameObject.Find(Utils.LEVEL_TWO_NAME);
    }

}
