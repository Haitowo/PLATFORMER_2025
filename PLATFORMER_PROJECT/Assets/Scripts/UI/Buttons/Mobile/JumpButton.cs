using Com.IsartDigital.RainbowRage.Controller;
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
        
    }

    private void OnGround(bool pIsGrounded)
    {
        bCanGroundSmash = pIsGrounded;

        if (bCanGroundSmash && !PlayerController.CanJump)
        {
            gameObject.gameObject.SetActive(true);
        }
        else if (!bCanGroundSmash) gameObject.SetActive(false);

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

    private void OnDisable()
    {
        m_EventManager.onJumpScreenButtonPress?.Invoke(false);
    }

    private void OnDestroy()
    {
        m_EventManager.onGround -= OnGround;
    }
}
