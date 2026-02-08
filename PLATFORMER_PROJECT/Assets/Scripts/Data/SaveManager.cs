using Com.IsartDigital.RainbowRage.Other;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Login
{

    public class SaveManager : MonoBehaviour
    {
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES
        public static SaveManager Instance { get; private set; }

        public List<ISaveable> ValuesToSave { get; private set; } = new List<ISaveable>();
        public Dictionary<string, DataSave> UserSave { get; private set; } = new Dictionary<string, DataSave>();
        public Dictionary<string, Dictionary<string, DataSave>> SetupDicoJson { get; private set; } = new Dictionary<string, Dictionary<string, DataSave>>();

        private const string KEY_PLAYER = "Player";
        private const string PRINT_MESSAGE = "Player Position : ";

        private string _DataPath = Application.streamingAssetsPath + Utils.DATA_PATH;

        private LoginManager _LoginManager => LoginManager.Instance;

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
        }

        private void Start()
        {
            //Call HandleSave when you want to save all the ISaveable values
            //Invoke(nameof(HandleSave), 2f);
        }

        private void Update()
        {
            if(Input.GetKeyDown(KeyCode.Tab)) HandleSave();
        }

        private void CheckSave()
        {
            string lJson;

            if (File.Exists(_DataPath))
            {
                lJson = File.ReadAllText(_DataPath);
                UserSave = JsonConvert.DeserializeObject<Dictionary<string, DataSave>>(lJson);
                if (UserSave.TryGetValue(KEY_PLAYER, out DataSave lData)) Debug.Log(PRINT_MESSAGE + lData.Position);
            }
            else File.Create(_DataPath);
        }

        public void CheckCurrentUser()
        {
            if (!File.Exists(_DataPath)) return;
            string lExistingJson = File.ReadAllText(_DataPath);
            SetupDicoJson = JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, DataSave>>>(lExistingJson) ?? new Dictionary<string, Dictionary<string, DataSave>>();
        }

        private void Write(string pPath, string pValue) => File.WriteAllText(pPath, pValue);

        private void HandleSave()
        {
            string lKeyToWrite;
            string lUserSave = _LoginManager.CurrentUsername.Username;
            DataSave lDataToSave;

            CheckCurrentUser();
            if (!SetupDicoJson.ContainsKey(lUserSave)) SetupDicoJson[lUserSave] = new Dictionary<string, DataSave>();
            UserSave = SetupDicoJson[lUserSave];

            foreach (ISaveable pValueItem in ValuesToSave)
            {
                lKeyToWrite = pValueItem.SaveKey ?? pValueItem.GetType().Name;
                lDataToSave = pValueItem.GetSaveData();
                UserSave[lKeyToWrite] = lDataToSave;
            }

            Write(_DataPath, JsonConvert.SerializeObject(SetupDicoJson, Formatting.Indented));
            CheckSave();
        }
    }
}