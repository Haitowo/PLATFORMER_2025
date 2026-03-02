using Com.IsartDigital.RainbowRage.Manager;
using FMODUnity;
using System;
using UnityEngine;
using UnityEngine.UIElements;



// Author : Maïtson PIERRE

namespace Com.IsartDigital.RainbowRage.UI.Buttons
{
    public class LoadLevelButton : AButton
    {
        public static event Action onLoadIntro;

        [SerializeField] private int _LevelNumber;
        [SerializeField] GameObject _IntroPrefab;
        [SerializeField] private bool _LoadsIntro = true;

        private bool _Clickable = true;

        private void Start()
        {
            m_EventManager.onReturnToMenuPress += OnReturnToMenuPress;
        }

        protected override void OnClick()
        {
            if (!_Clickable)
            {
                Debug.Log("ddeedee");
                return;
            }

            if (_LoadsIntro)
            {
                onLoadIntro?.Invoke();
                SoundManager.Instance.PlaySound(m_ClickSound, transform.position);
                //_LoadsIntro = false;
            }
            else
            {
                m_EventManager.onLoadLevelButtonPress?.Invoke(_LevelNumber);
                SoundManager.Instance.PlaySound(m_ClickSound, transform.position);
            }
            
            _Clickable = false;
        }

        private void OnReturnToMenuPress(GameObject pMenu)
        {
            _Clickable = true;
        }

    }
}
