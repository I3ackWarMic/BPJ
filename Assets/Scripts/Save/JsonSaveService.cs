using System;
using System.IO;
using UnityEngine;

namespace IteraQuest
{
    [Serializable]
    public class SaveBlob
    {
        public int level = 1;
        public float exp;
        public int gold;
        public int stage = 1;
        public int ngPlus;
        public int prestige;
        public int scraps;
        public int crystals;
        public float dust;
        public int heroClass;
        public int gender;
        public int language;
        public string savedUtc;
    }

    public class JsonSaveService : MonoBehaviour
    {
        private string Path => System.IO.Path.Combine(Application.persistentDataPath, "iteraquest_save.json");

        private void Start()
        {
            Load();
        }

        private void OnApplicationQuit() => Save();
        private void OnApplicationPause(bool pause)
        {
            if (pause) Save();
        }

        public void Save()
        {
            GameSession session = GameSession.Instance;
            if (session == null || session.Player == null) return;
            var blob = new SaveBlob
            {
                level = session.Player.Level,
                exp = session.Player.Exp,
                gold = session.Gold,
                stage = session.Stage,
                ngPlus = session.NewGamePlus,
                prestige = session.PrestigePoints,
                scraps = session.IronScraps,
                crystals = session.SoulCrystals,
                dust = session.UpgradeDust,
                heroClass = (int)session.SelectedClass,
                gender = (int)session.SelectedGender,
                language = (int)session.Language,
                savedUtc = DateTime.UtcNow.ToString("O")
            };
            File.WriteAllText(Path, JsonUtility.ToJson(blob, true));
        }

        public void Load()
        {
            if (!File.Exists(Path)) return;
            try
            {
                SaveBlob blob = JsonUtility.FromJson<SaveBlob>(File.ReadAllText(Path));
                GameSession session = GameSession.Instance;
                session.Gold = blob.gold;
                session.Stage = Mathf.Clamp(blob.stage, 1, 10);
                session.NewGamePlus = blob.ngPlus;
                session.PrestigePoints = blob.prestige;
                session.IronScraps = blob.scraps;
                session.SoulCrystals = blob.crystals;
                session.UpgradeDust = blob.dust;
                session.SelectedClass = (HeroClass)blob.heroClass;
                session.SelectedGender = (HeroGender)blob.gender;
                session.Language = (GameLanguage)blob.language;
                session.LoadedLevel = Mathf.Clamp(blob.level, 1, 100);
                session.LoadedExp = blob.exp;
                GrantOffline(blob.savedUtc);
            }
            catch (Exception exception)
            {
                Debug.LogWarning(exception.Message);
            }
        }

        private void GrantOffline(string savedUtc)
        {
            if (!DateTime.TryParse(savedUtc, null, System.Globalization.DateTimeStyles.RoundtripKind, out DateTime last))
                return;
            float hours = Mathf.Clamp((float)(DateTime.UtcNow - last).TotalHours, 0f, 12f);
            if (hours < 0.05f) return;
            GameSession session = GameSession.Instance;
            int gold = Mathf.RoundToInt(hours * 80f * (1f + session.Stage * 0.2f));
            float exp = hours * 120f;
            session.Gold += gold;
            Debug.Log($"{Localization.T("ui.offline")}: +{gold} gold, +{exp:0} EXP over {hours:0.0}h");
        }
    }
}
