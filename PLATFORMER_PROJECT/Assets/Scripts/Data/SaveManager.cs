using Com.IsartDigital.RainbowRage.Manager;
using Com.IsartDigital.RainbowRage.Other;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.Login
{

    public class SaveManager : MonoBehaviour
    {
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES
        public static SaveManager Instance { get; private set; }

        public List<ISaveable> ValuesToSave { get; private set; } = new List<ISaveable>();
        public Dictionary<string, DataSave> UserSave { get; private set; } = new();
        public Dictionary<string, Dictionary<string, Dictionary<string, DataSave>>> SetupDicoJson = new();

        private string _DataPath = Application.streamingAssetsPath + Utils.DATA_PATH;

        private LoginManager _LoginManager => LoginManager.Instance;
        private EventManager _EventManager => EventManager.GetInstance();

        public string CurrentLevel { get; set; }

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

#if UNITY_ANDROID
            Application.targetFrameRate = 60;
#else
            Application.targetFrameRate = -1;
#endif
        }

        private void Start() => _EventManager.onSavingInfos += HandleSave;

        private void CheckSave()
        {
            if (!File.Exists(_DataPath))
            {
                string lDirectory = Path.GetDirectoryName(_DataPath);

                if (!Directory.Exists(lDirectory))
                    Directory.CreateDirectory(lDirectory);

                File.WriteAllText(_DataPath, "{}");
            }

            string lJson = File.ReadAllText(_DataPath);

            if (string.IsNullOrWhiteSpace(lJson))
            {
                SetupDicoJson = new();
                return;
            }

            SetupDicoJson = JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, Dictionary<string, DataSave>>>>(lJson) ?? new();
        }

        public void CheckCurrentUser()
        {
            if (!File.Exists(_DataPath)) return;
            string lExistingJson = File.ReadAllText(_DataPath);
            SetupDicoJson = JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, Dictionary<string, DataSave>>>>(lExistingJson) ?? new();
        }

        private void Write(string pPath, string pValue) => File.WriteAllText(pPath, pValue);

        private void HandleSave()
        {
            CheckSave();

            if (string.IsNullOrEmpty(CurrentLevel))
            {
                Debug.LogError(Utils.ERR_CURRENTLEVEL);
                return;
            }

            string lUsername = _LoginManager.CurrentUsername != null ? _LoginManager.CurrentUsername.Username : "Guest";
            string lLevelName = CurrentLevel;

            CheckCurrentUser();

            if (!SetupDicoJson.ContainsKey(lUsername))
                SetupDicoJson[lUsername] = new();

            if (!SetupDicoJson[lUsername].ContainsKey(lLevelName))
                SetupDicoJson[lUsername][lLevelName] = new();

            Dictionary<string, DataSave> lLevelData = SetupDicoJson[lUsername][lLevelName];

            foreach (ISaveable lItem in ValuesToSave)
            {
                string lKey = lItem.SaveKey ?? lItem.GetType().Name;
                lLevelData[lKey] = lItem.GetSaveData();
            }

            Write(_DataPath, JsonConvert.SerializeObject(SetupDicoJson, Formatting.Indented));
        }
    }
}