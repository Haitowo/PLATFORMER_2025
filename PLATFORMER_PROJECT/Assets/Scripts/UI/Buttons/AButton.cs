using UnityEngine;
using UnityEngine.UI;


// Author : Maïtson PIERRE

namespace Com.IsartDigital.RainbowRage.UI.Buttons
{
    public abstract class AButton : MonoBehaviour
    {
        private Button _Button;
        private void Awake()
        {
            _Button = GetComponent<Button>();
            _Button.onClick.AddListener(OnClick);
        }

        protected abstract void OnClick();
    }
}
