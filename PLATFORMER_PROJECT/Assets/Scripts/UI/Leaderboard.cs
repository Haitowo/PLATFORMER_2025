using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Com.IsartDigital.RainbowRage.Login;
using Newtonsoft.Json;
using Com.IsartDigital.RainbowRage.Other;

// Author : Florian MAJCHER - Isart DIGITAL
// DATE : 00/00/0000 - Beginning of the class

namespace Com.IsartDigital.RainbowRage.UI
{
    
    public class Leaderboard : MonoBehaviour
    {
        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // VARIABLES
        [SerializeField] private List<TMP_Text> _AllNames;
        private List<UserScore> _Ranking = new();

        private Dictionary<string, Dictionary<string, DataSave>> _AllUsers;

        private SaveManager _SaveManager => SaveManager.Instance;

        private const string ZERO_TIME = "00";
        private const int MINUTES_SECONDS = 60;

        // ----------------~~~~~~~~~~~~~~~~~~~==========================# // READY
        private void Start()
        {
            SortLeaderboard();
            SetOnScoreboard();
        }

        private void SortLeaderboard()
        {
            _Ranking.Clear();
            _SaveManager.CheckCurrentUser();
            _AllUsers = _SaveManager.SetupDicoJson;

            if (_AllUsers == null || _AllUsers.Count == 0)
                return;

            string lUsername;
            Dictionary<string, DataSave> lData;

            foreach (KeyValuePair<string, Dictionary<string, DataSave>> lUsers in _AllUsers)
            {
                lUsername = lUsers.Key;
                lData = lUsers.Value;

                if (lUsers.Value.TryGetValue(Utils.DATAMANAGER_KEY, out DataSave lValue))
                {
                    UserScore lEntry = new UserScore();
                    lEntry.Score = lValue.Score;
                    lEntry.Username = lUsername;
                    lEntry.Time = lValue.Time;
                    _Ranking.Add(lEntry);
                }
            }

            _Ranking.Sort(CompareScores);
        }

        //TODO : Put current username in yellow
        private void SetOnScoreboard()
        {
            for (int i = 0; i < _AllNames.Count; i++)
            {
                if (i < _Ranking.Count)
                    _AllNames[i].text = $"{i + 1}. {_Ranking[i].Username} - {_Ranking[i].Score} - {FormatTime(_Ranking[i].Time)}";
                else
                    _AllNames[i].text = "";
            }
        }

        private int CompareScores(UserScore lFirst, UserScore lSecond)
        {
            if (lFirst.Score > lSecond.Score) return -1;
            if (lFirst.Score < lSecond.Score) return 1;
            return 0;
        }

        private string FormatTime(float pTimeInSeconds)
        {
            int lMinutes = Mathf.FloorToInt(pTimeInSeconds / MINUTES_SECONDS);
            int lSeconds = Mathf.FloorToInt(pTimeInSeconds % MINUTES_SECONDS);

            return lMinutes.ToString(ZERO_TIME) + ":" + lSeconds.ToString(ZERO_TIME);
        }
    }
}