using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.UI.Buttons;
using UnityEngine;
using UnityEngine.EventSystems;


// Author : Ma�tson PIERRE 

public class JumpButton : AButton, IPointerUpHandler, IPointerDownHandler
{
    bool bClickButton = true;

    bool bCanGroundSmash = false;

    void Start()
    {
        m_EventManager.onGround += OnGround;
    }

    protected override void OnClick()
    {

        bClickButton = true;


        Debug.Log(bCanGroundSmash);
        
    }

    private void OnGround(bool pIsGrounded)
    {
        bCanGroundSmash = pIsGrounded;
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
            bCanGroundSmash = true;
        }


        if (bCanGroundSmash)
        {
            m_EventManager.onGroundSmashScreenButtonPress?.Invoke();
            bCanGroundSmash = false;
        }
    }
}
