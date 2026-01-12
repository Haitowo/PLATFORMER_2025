using Com.IsartDigital.RainbowRage.Login;
using Com.IsartDigital.RainbowRage.Other;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.ProjectName
{

    public class LoginManager : MonoBehaviour
    {
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES
        public static LoginManager Instance { get; private set; }

        [SerializeField] private string _Username;
        [SerializeField] private string _Password;

        public Dictionary<string, DataUsername> LoggingDico { get; private set; } = new Dictionary<string, DataUsername>();
        public DataUsername CurrentUsername { get; private set; }

        private List<DataUsername> _Users = new List<DataUsername>();

        private string _UsernamePath = Application.streamingAssetsPath + Utils.USERNAME_PATH;

        private const int MIN_NUMBER_OF_LETTERS = 8;

        private const string ERR_PASSWORD = "The password isn't complete. Try to add a capital letter, a lower letter, or a special character.";

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // READY
        private void Awake()
        {
            #region SINGLETON
            if (Instance != this && Instance != null)
            {
                Destroy(this);
                Debug.LogError(nameof(Instance) + "Instance already exists. Destroying the current instance.");
                return;
            }

            Instance = this;
            DontDestroyOnLoad(this);
            #endregion

            LoadExistingUsers();
            CreateOrSelectUser(_Username, _Password);
            SaveUsers();
        }

        private void Write(string pPath, string pValue) => File.WriteAllText(pPath, pValue);

        private void LoadExistingUsers()
        {
            if (!File.Exists(_UsernamePath)) return;

            string lJson = File.ReadAllText(Application.streamingAssetsPath + Utils.USERNAME_PATH);
            LoggingDico = JsonConvert.DeserializeObject<Dictionary<string, DataUsername>>(lJson) ?? new Dictionary<string, DataUsername>();

            _Users = new List<DataUsername>(LoggingDico.Values);
        }

        private void CreateOrSelectUser(string pUsername, string pPassword)
        {
            if (LoggingDico.ContainsKey(pUsername)) CurrentUsername = LoggingDico[pUsername];
            else
            {
                if (!ConditionConnection(pPassword))
                {
                    Debug.LogError(ERR_PASSWORD);
                    return;
                }
                DataUsername lNewUser = new DataUsername(pUsername, pPassword);
                LoggingDico[pUsername] = lNewUser;
                _Users.Add(lNewUser);
                CurrentUsername = lNewUser;
            }
        }

        private void SaveUsers()
        {
            if (!File.Exists(_UsernamePath)) File.Create(_UsernamePath);

            string lValueJson = JsonConvert.SerializeObject(LoggingDico, Formatting.Indented);
            string lPath = Application.streamingAssetsPath + Utils.USERNAME_PATH;
            Write(lPath, lValueJson);
        }

        private bool ConditionConnection(string pPassword)
        {
            if (pPassword.Length < MIN_NUMBER_OF_LETTERS || !pPassword.Any(char.IsUpper) || !pPassword.Any(char.IsLower) ||
                !pPassword.Any(char.IsLetterOrDigit)) return false;
            else return true;
        }
    }
}