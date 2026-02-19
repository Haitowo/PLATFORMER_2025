using Com.IsartDigital.RainbowRage.Login;
using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Burst.Intrinsics;
using Unity.VisualScripting;
using UnityEngine;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.UI
{
    
    public class SwitchInputs : MonoBehaviour
    {
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES
        [SerializeField] private List<TMP_InputField> _TextFieldsList;
        private int _CurrentIndex;

        private LoginManager _LoginManager => LoginManager.Instance;

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // READY
        private void Awake()
        {
            if (_TextFieldsList.Count > 0)
                _TextFieldsList[_CurrentIndex].Select();
        }

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // PROCESS
        private void Update()
        {
            if(Input.GetKeyDown(KeyCode.Tab)) SelectNextField();
        }

        private void SelectNextField()
        {
            if (_TextFieldsList.Count == 0) return;

            _CurrentIndex++;
            _CurrentIndex %= _TextFieldsList.Count;

            _TextFieldsList[_CurrentIndex].Select();
        }
    }
}