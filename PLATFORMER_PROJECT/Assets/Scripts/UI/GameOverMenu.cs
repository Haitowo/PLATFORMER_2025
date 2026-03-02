using Com.IsartDigital.RainbowRage.Manager;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.ProjectName
{
    
    public class GameOverMenu : MonoBehaviour
    {
        private void OnDisable()
        {
            EventManager.GetInstance().onGameOver?.Invoke();
        }
    }
}