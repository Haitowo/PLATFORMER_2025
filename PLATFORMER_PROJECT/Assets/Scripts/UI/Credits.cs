using Com.IsartDigital.RainbowRage.Manager;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.UI
{
    
    public class Credits : MonoBehaviour
    {
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES
        [SerializeField] private Text _CreditsText;
        [SerializeField] private GameObject _TitleCardPrfab;
        private float _SpeedMovement = 100f;

        private RectTransform _RectTransform;
        private RectTransform _CanvasRect;

        private bool _HasFinished = false;

        private Vector3[] _Corners = new Vector3[4];

        private EventManager _EventManager => EventManager.GetInstance();

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // READY
        private void Awake()
        {
            _RectTransform = _CreditsText.rectTransform;
            _CanvasRect = GetComponentInParent<Canvas>().GetComponent<RectTransform>();

            gameObject.SetActive(false);
        }

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // PROCESS
        private void Update()
        {
            if (_HasFinished) return;

            _RectTransform.anchoredPosition += Vector2.up * _SpeedMovement * Time.deltaTime;

            LayoutRebuilder.ForceRebuildLayoutImmediate(_RectTransform);
            _RectTransform.GetWorldCorners(_Corners);

            float lTextBottomWorld = _Corners[0].y;   // coin bas-gauche
            float lCanvasTopWorld = _CanvasRect.TransformPoint(_CanvasRect.rect.max).y;

            if (lTextBottomWorld >= lCanvasTopWorld)
            {
                _HasFinished = true;
                _EventManager.onReturnToMenuPress?.Invoke(_TitleCardPrfab);
                gameObject.SetActive(false);
                IntroManager._IsIntro = true;
                IntroManager._IsOutro = false;
            }
        }
    }
}