using System;
using System.Globalization;
using System.IO;
using UnityEngine;

[Serializable]
public class PlayerSaveData
{
    public int playerLevel = 1;
    public float playerGold;
    public string lastSavedTime;
}

public class GameSaveManager : MonoBehaviour
{
    public PlayerStats playerStats;
    private string saveFilePath;

    private void Awake()
    {
        saveFilePath = Path.Combine(Application.persistentDataPath, "player_save.json");
    }

    private void Start()
    {
        LoadGameAndCalculateOffline();
    }

    public void SaveGameData()
    {
        if (playerStats == null) return;
        PlayerSaveData data = new PlayerSaveData
        {
            playerLevel = playerStats.currentLevel,
            playerGold = playerStats.currentGold,
            lastSavedTime = DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture)
        };
        File.WriteAllText(saveFilePath, JsonUtility.ToJson(data, true));
    }

    public void LoadGameAndCalculateOffline()
    {
        if (playerStats == null || !File.Exists(saveFilePath)) return;
        try
        {
            PlayerSaveData data = JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(saveFilePath));
            if (data == null) return;
            playerStats.currentLevel = Mathf.Clamp(data.playerLevel, 1, playerStats.maxLevelCap);
            playerStats.currentGold = Mathf.Max(0f, data.playerGold);
            if (DateTime.TryParse(data.lastSavedTime, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTime lastSaved))
            {
                CalculateOfflineRewards(Mathf.Clamp((float)(DateTime.UtcNow - lastSaved).TotalSeconds, 0f, 86400f));
            }
        }
        catch (Exception exception)
        {
            Debug.LogError($"Could not load save data: {exception.Message}");
        }
    }

    private void CalculateOfflineRewards(double seconds)
    {
        if (seconds < 60d) return;
        playerStats.GainExperience((float)(seconds * 50d / 60d));
        playerStats.currentGold += (float)(seconds * 20d / 60d);
    }

    private void OnApplicationQuit()
    {
        SaveGameData();
    }
}
