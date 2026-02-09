using Com.IsartDigital.RainbowRage.UI.Buttons;
using UnityEngine;

// Author : Maïtson PIERRE
public class ChargeButton : AButton
{
    protected override void OnClick()
    {
        m_EventManager.onChargeScreenButtonPress?.Invoke();
        Debug.Log("CHARGE");
    }

}
