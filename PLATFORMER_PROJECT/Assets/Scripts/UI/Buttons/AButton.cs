using Com.IsartDigital.RainbowRage.Manager;
using DG.Tweening;
using FMODUnity;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


// Author : Maïtson PIERRE

namespace Com.IsartDigital.RainbowRage.UI.Buttons
{
    public abstract class AButton : MonoBehaviour
    {
        private Button _Button;

        protected Manager.EventManager m_EventManager => Manager.EventManager.GetInstance();
        [SerializeField] protected EventReference m_ClickSound;
        private void Awake()
        {
            _Button = GetComponent<Button>();
            _Button.onClick.AddListener(OnClick);
        }

        protected abstract void OnClick();
    }
}
