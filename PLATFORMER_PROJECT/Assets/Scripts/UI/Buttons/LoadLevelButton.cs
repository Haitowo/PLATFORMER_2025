using Com.IsartDigital.RainbowRage.Manager;
using FMODUnity;
using Unity.VisualScripting.Dependencies.Sqlite;
using UnityEngine;
using UnityEngine.UIElements;



// Author : Maïtson PIERRE

namespace Com.IsartDigital.RainbowRage.UI.Buttons
{
    public class LoadLevelButton : AButton
    {
        [SerializeField] private int _LevelNumber;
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


            m_EventManager.onLoadLevelButtonPress?.Invoke(_LevelNumber);
            SoundManager.Instance.PlaySound(m_ClickSound, transform.position);
            _Clickable = false;

        }

        private void OnReturnToMenuPress(GameObject pMenu)
        {
            _Clickable = true;
        }

    }
}
