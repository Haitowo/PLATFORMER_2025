using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.UI.Buttons;
using UnityEngine;
using UnityEngine.Rendering;

public class ReturnToMenuButton : ShowMenuButton
{
    private GameObject _CurrentLevel;
    private void Start()
    {
        _CurrentLevel = GameObject.Find("LVL1_PROTO(Clone)");
    }

    protected override void OnClick()
    {
        EventManager lEventManager = EventManager.GetInstance();
        lEventManager.onReturnToMenuPress?.Invoke(_CurrentLevel, _MenuPrefab);
    }

}
