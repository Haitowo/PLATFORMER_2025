using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Login
{
    
    public interface ISaveable
    {
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES
        public DataSave GetSaveData();

        public string SaveKey { get; }
    }
}