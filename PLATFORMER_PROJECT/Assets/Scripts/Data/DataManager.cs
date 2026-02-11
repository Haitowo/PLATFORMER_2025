using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Runtime.CompilerServices;
using UnityEngine.UI;
using Com.IsartDigital.RainbowRage.Login;
using Com.IsartDigital.RainbowRage.Manager;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Data
{
    
    public class DataManager : MonoBehaviour, ISaveable
    {
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES
        [SerializeField] private Text _TimeText;
        [SerializeField] private Text _ScoreText;

        private int _Score;

        private float _CountTime;

        public string SaveKey => GetType().Name;

        private const int MINUTES_SECONDS = 60;
        private const string ZERO_TIME = "00";

        private int CheckPointIndex => _GameManager.currentCheckPointIndex;

        private SaveManager _SaveManager => SaveManager.Instance;
        private GameManager _GameManager => GameManager.Instance;

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // READY
        private void Start()
        {
            _SaveManager.ValuesToSave.Add(this);
        }

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // PROCESS
        private void Update()
        {
            Timer();
        }

        private void Timer()
        {
            _CountTime += Time.deltaTime;
            int lMinutes = Mathf.FloorToInt(_CountTime / MINUTES_SECONDS);
            int lSeconds = Mathf.FloorToInt(_CountTime % MINUTES_SECONDS);
            _TimeText.text = lMinutes.ToString(ZERO_TIME) + ":" + lSeconds.ToString(ZERO_TIME);
        }

        public DataSave GetSaveData()
        {
            int lTimeInSeconds = Mathf.FloorToInt(_CountTime);
            int lCollectibles = 0;

            return new DataSave(_Score, lTimeInSeconds, lCollectibles, CheckPointIndex);
        }
    }
}