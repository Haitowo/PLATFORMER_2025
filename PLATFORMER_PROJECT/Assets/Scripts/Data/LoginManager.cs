using Com.IsartDigital.RainbowRage.Other;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Login
{

    public class LoginManager : MonoBehaviour
    {
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES
        public static LoginManager Instance { get; private set; }

        [SerializeField] private TextMeshProUGUI _Username;
        [SerializeField] private TextMeshProUGUI _Password;

        [SerializeField] private Button _ConfirmLoginButton;

        public Dictionary<string, DataUsername> LoginDico { get; private set; } = new Dictionary<string, DataUsername>();
        public DataUsername CurrentUsername { get; private set; }

        private List<DataUsername> _Users = new List<DataUsername>();

        private string _UsernamePath = Application.streamingAssetsPath + Utils.USERNAME_PATH;

        private const int MIN_NUMBER_OF_LETTERS = 8;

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

            _ConfirmLoginButton.onClick.AddListener(() => SelectUser(_Username.text, _Password.text));
        }

        private void Write(string pPath, string pValue) => File.WriteAllText(pPath, pValue);

        private void LoadExistingUsers()
        {
            if (!File.Exists(_UsernamePath)) return;

            string lJson = File.ReadAllText(Application.streamingAssetsPath + Utils.USERNAME_PATH);
            LoginDico = JsonConvert.DeserializeObject<Dictionary<string, DataUsername>>(lJson) ?? new Dictionary<string, DataUsername>();

            _Users = new List<DataUsername>(LoginDico.Values);
        }

        private void SelectUser(string pUsername, string pPassword)
        {
            if (LoginDico.ContainsKey(pUsername))
            {
                if (!CheckUsernameWithPassword(pUsername, pPassword))
                    return;

                return;
            }

            if (!ConditionConnection(pPassword))
            {
                Debug.LogError(Utils.ERR_PASSWORD_INCOMPLETE);
                return;
            }
            SaveUsers();
        }

        private void SaveUsers()
        {
            if (!File.Exists(_UsernamePath)) File.Create(_UsernamePath);

            string lValueJson = JsonConvert.SerializeObject(LoginDico, Formatting.Indented);
            string lPath = Application.streamingAssetsPath + Utils.USERNAME_PATH;
            Write(lPath, lValueJson);
        }

        //TODO : Dynamic response when player is missing a capital letter, a small letter or a specific character + Maybe don't use linq to check this.
        private bool ConditionConnection(string pPassword)
        {
            if (pPassword.Length < MIN_NUMBER_OF_LETTERS || !pPassword.Any(char.IsUpper) || !pPassword.Any(char.IsLower) ||
                !pPassword.Any(char.IsLetterOrDigit)) return false;
            else return true;
        }

        private bool CheckUsernameWithPassword(string pCheckUsername, string pCheckPassword)
        {
            if (!LoginDico.TryGetValue(pCheckUsername, out DataUsername lExistingUsername))
                return false;

            if (!lExistingUsername.Password.Equals(pCheckPassword))
            {
                Debug.LogError(Utils.ERR_WRONG_PASSWORD);
                return false;
            }

            CurrentUsername = lExistingUsername;
            return true;
        }

        //NOTE : Need to seperate Creation of a user, and selection of a user.
        private void CreateUser(string pUsername, string pPassword)
        {
            DataUsername lNewUser = new DataUsername(pUsername, pPassword);
            LoginDico[pUsername] = lNewUser;
            _Users.Add(lNewUser);
            CurrentUsername = lNewUser;
        }
    }
}