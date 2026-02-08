using Com.IsartDigital.RainbowRage.Login;
using UnityEngine;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.ProjectName
{
    
    public class Triangle : MonoBehaviour, ISaveable
    {

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES
        public string SaveKey => GetType().Name;

        private int _Score = 1000;

        private SaveManager _SaveManager => SaveManager.Instance;

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // READY
        private void Awake()
        {
            _SaveManager.ValuesToSave.Add(this);
        }

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // PROCESS
        private void Update()
        {

        }

        public DataSave GetSaveData()
        {
            DataSave lData = new DataSave(transform.position, _Score);
            return lData;
        }
    }
}