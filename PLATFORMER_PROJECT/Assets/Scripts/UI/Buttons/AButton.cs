using Com.IsartDigital.RainbowRage.Manager;
using DG.Tweening;
using FMODUnity;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using CustomEventManager = Com.IsartDigital.RainbowRage.Manager.EventManager;


// Author : Maïtson PIERRE

namespace Com.IsartDigital.RainbowRage.UI.Buttons
{
    public abstract class AButton : MonoBehaviour
    {
        private Button _Button;

        protected CustomEventManager m_EventManager => CustomEventManager.GetInstance();
        [SerializeField] protected EventReference m_ClickSound;
        private void Awake()
        {
            _Button = GetComponent<Button>();
            _Button.onClick.AddListener(OnClick);
        }

        protected abstract void OnClick();
    }
}
