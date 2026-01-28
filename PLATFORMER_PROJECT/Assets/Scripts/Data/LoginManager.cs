using Com.IsartDigital.RainbowRage.Other;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Com.IsartDigital.RainbowRage.Manager;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Login
{

    public class LoginManager : MonoBehaviour
    {
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES
        public static LoginManager Instance { get; private set; }

        [SerializeField] private TMP_InputField _Username, _CreateUsername;
        [SerializeField] private TMP_InputField _Password, _CreatePassword, _ConfirmPassword;

        [Header("Buttons")]
        [SerializeField] private Button _ConfirmLoginButton;
        [SerializeField] private Button _ConfirmCreationButton;
        [SerializeField] private Button _SkipLoginButton;

        public Dictionary<string, DataUsername> LoginDico { get; private set; } = new Dictionary<string, DataUsername>();
        public DataUsername CurrentUsername { get; private set; }

        private List<DataUsername> _Users = new List<DataUsername>();

        private string _UsernamePath = Application.streamingAssetsPath + Utils.USERNAME_PATH;

        private const int MIN_NUMBER_OF_LETTERS = 8;
        
        private EventManager _EventManager => EventManager.GetInstance();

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
            _ConfirmCreationButton.onClick.AddListener(() => CreateUser(_CreateUsername.text, _CreatePassword.text));
            _SkipLoginButton.onClick.AddListener(() => _EventManager.onPlayerLoggedIn?.Invoke());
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

                Debug.Log($"Utilisateur connecté : {CurrentUsername.Username}");
                _EventManager.onPlayerLoggedIn?.Invoke();
                return;
            }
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

            string lInputHash = Hashing.HashString(pCheckPassword);

            if (!lExistingUsername.Password.Equals(lInputHash))
            {
                Debug.LogError(Utils.ERR_CONNEXION);
                return false;
            } 

            CurrentUsername = lExistingUsername;
            return true;
        }

        private void CreateUser(string pUsername, string pPassword)
        {
            if (!ConditionConnection(pPassword))
            {
                Debug.LogError(Utils.ERR_PASSWORD_INCOMPLETE);
                return;
            }
            else if (_CreatePassword.text != _ConfirmPassword.text)
            {
                Debug.LogError(Utils.ERR_PASSWORD_CONFIRM);
                return;
            }

            DataUsername lNewUser = new DataUsername(pUsername, pPassword);
            LoginDico[pUsername] = lNewUser;
            _Users.Add(lNewUser);
            CurrentUsername = lNewUser;
            Debug.Log($"Utilisateur créé : {pUsername}");
            SaveUsers();
        }
    }
}