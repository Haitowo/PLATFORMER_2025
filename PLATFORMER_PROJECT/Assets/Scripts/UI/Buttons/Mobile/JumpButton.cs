using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.UI.Buttons;
using UnityEngine;
using UnityEngine.EventSystems;


// Author : Ma�tson PIERRE 

public class JumpButton : AButton, IPointerUpHandler, IPointerDownHandler
{
    [SerializeField] GroundSmashButton _GroundSmashButton;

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

    private void OnGround()
    {
        bCanGroundSmash = false;
        //_GroundSmashButton.gameObject.SetActive(false);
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
            _GroundSmashButton.gameObject.SetActive(true);
            bCanGroundSmash = true;
        }
   
    }
}
