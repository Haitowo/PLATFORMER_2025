using Com.IsartDigital.RainbowRage.UI.Buttons;
using UnityEngine;
using UnityEngine.EventSystems;

// Author : Ma�tson PIERRE
public class ChargeButton : AButton, IPointerUpHandler, IPointerDownHandler
{
    bool bClickButton = true;
    bool bIsCharging = false;

    void Start()
    {
        
    }
    protected override void OnClick()
    {
        bClickButton = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {

    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (bClickButton)
        {
            bIsCharging = !bIsCharging;
            bClickButton = false;
        }
        m_EventManager.onChargeScreenButtonPress?.Invoke(bIsCharging);
    }
}
