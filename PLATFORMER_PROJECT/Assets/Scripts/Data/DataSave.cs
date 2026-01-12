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
        [JsonProperty] public float Speed { get; private set; }

        public DataSave(Vector3 pPosition, float pSpeed)
        {
            Position = pPosition;
            Speed = pSpeed;
        }
    }

    public abstract class ObjectData : DataSave //If you want to save other thing that gameobject doesn't have on every obejct (colors, component, materials etc ...)
    {
        public ObjectData(Vector3 pPosition, float pSpeed) : base(pPosition, pSpeed)
        {

        }
    }

}