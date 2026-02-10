using Com.IsartDigital.RainbowRage.UI.Buttons;
using UnityEngine;
using UnityEngine.EventSystems;

// Author : Ma�tson PIERRE
public class ChargeButton : AButton, IPointerUpHandler, IPointerDownHandler
{
    bool bClickButton = true;
    
    protected override void OnClick()
    {
        bClickButton = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if(bClickButton)
        {
            m_EventManager.onChargeScreenButtonPress?.Invoke(false);
            bClickButton = false;
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if(bClickButton)
        {
            m_EventManager.onChargeScreenButtonPress?.Invoke(true);
        }
    }
}
