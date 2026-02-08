using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Login
{

    public class DataSave
    {
        [JsonProperty] public int Score { get; private set; }
        [JsonProperty] public int Time { get; private set; }
        [JsonProperty] public int Collectibles { get; private set; }

        public DataSave(int pScore, int pTime, int pCollectibles)
        {
            Score = pScore;
            Time = pTime;
            Collectibles = pCollectibles;
        }
    }

    public abstract class ObjectData : DataSave //If you want to save other thing that gameobject doesn't have on every object (colors, component, materials etc ...)
    {
        public ObjectData(int pScore, int pTime, int pCollectibles) : base(pScore, pTime, pCollectibles)
        {

        }
    }

}