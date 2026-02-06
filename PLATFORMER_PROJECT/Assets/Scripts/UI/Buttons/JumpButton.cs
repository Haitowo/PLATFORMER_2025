using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.UI.Buttons;
using UnityEngine;
using UnityEngine.EventSystems;

public class JumpButton : MonoBehaviour, IPointerUpHandler, IPointerDownHandler
{

    public void OnPointerDown(PointerEventData pEventData)
    {
        InputManager.IsJumping = true;
    }

    public void OnPointerUp(PointerEventData pEventData)
    {
        InputManager.IsJumping = false;
    }

    private void Update()
    {
        //if (InputManager.IsJumping) 
    }
}
