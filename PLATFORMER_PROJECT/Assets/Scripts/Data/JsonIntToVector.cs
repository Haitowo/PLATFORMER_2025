using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using UnityEngine;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Login
{

    public class JsonIntToVector : JsonConverter<Vector3>
    {

        public override void WriteJson(JsonWriter writer, Vector3 value, JsonSerializer serializer)
        {
            writer.WriteRawValue(JsonConvert.SerializeObject(new float[] { value.x, value.y, value.z }, Formatting.None));
        }

        public override Vector3 ReadJson(JsonReader reader, Type objectType, Vector3 existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            List<float> lValues = JsonConvert.DeserializeObject<List<float>>(JRaw.Load(reader).ToString());

            return new Vector3(lValues[0], lValues[1], lValues[2]);
        }
    }
}