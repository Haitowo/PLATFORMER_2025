using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.UI.Buttons;
using UnityEngine;
using UnityEngine.EventSystems;


// Author : Ma�tson PIERRE 

public class JumpButton : AButton, IPointerUpHandler, IPointerDownHandler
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
            m_EventManager.onJumpScreenButtonPress?.Invoke(false);
            bClickButton = false;
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if(bClickButton)
        {
            m_EventManager.onJumpScreenButtonPress?.Invoke(true);
        }
    }
}
