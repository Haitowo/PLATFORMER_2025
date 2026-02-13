using Newtonsoft.Json;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Login
{

    public class DataUsername
    {
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES
        [JsonProperty] public string Username { get; private set; }
        [JsonProperty] public string Password { get; private set; }

        public DataUsername() { }

        public DataUsername(string pUsername, string pPassword)
        {
            Username = pUsername;
            Password = Hashing.HashString(pPassword);
        }
    }
}