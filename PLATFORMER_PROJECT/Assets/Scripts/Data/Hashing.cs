using Com.IsartDigital.ProjectName;
using Com.IsartDigital.RainbowRage.Other;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Login
{

    public static class Hashing
    {
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES

        public static string HashString(string pPassword)
        {
            string lHash;
            StringBuilder lBuilder;

            if (string.IsNullOrEmpty(pPassword)) return string.Empty;

            using (SHA256 lSHA256Hash = SHA256.Create())
            {
                byte[] lBytesToHash = lSHA256Hash.ComputeHash(Encoding.UTF8.GetBytes(pPassword));
                lBuilder = new StringBuilder();

                foreach (byte b in lBytesToHash)
                {
                    lBuilder.Append(b.ToString("x2"));
                }

                lHash = lBuilder.ToString();

                Debug.Log(Utils.DEBUG_PASSWORD + lBuilder.ToString());
                return lHash;
            }
        }
    }
}   