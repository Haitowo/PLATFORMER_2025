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
        [JsonConverter(typeof(JsonIntToVector))]
        [JsonProperty] public Vector3 Position { get; private set; }
        [JsonProperty] public int Score { get; private set; }

        public DataSave(Vector3 pPosition, int pScore)
        {
            Position = pPosition;
            Score = pScore;
        }
    }

    public abstract class ObjectData : DataSave //If you want to save other thing that gameobject doesn't have on every object (colors, component, materials etc ...)
    {
        public ObjectData(Vector3 pPosition, int pScore) : base(pPosition, pScore)
        {

        }
    }

}