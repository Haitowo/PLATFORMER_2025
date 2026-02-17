using Com.IsartDigital.RainbowRage.UI.Buttons;
using UnityEngine;
using UnityEngine.EventSystems;

public class GroundSmashButton : AButton, IPointerDownHandler
{

    protected override void OnClick()
    {
       
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        m_EventManager.onGroundSmashScreenButtonPress?.Invoke();
    }

}
