using UnityEngine;
using System;
using System.IO;

[System.Serializable]
public class PlayerSaveData
{
    public int playerLevel = 1;
    public float playerGold = 0f;
    public string lastSavedTime; // เก็บเวลาโลกล่าสุดที่ปิดเกมไป
}

public class GameSaveManager : MonoBehaviour
{
    private string saveFilePath;
    public PlayerStats playerStats; // เชื่อมกับระบบสเตตัสที่เราเขียนไว้

    void Awake()
    {
        // กำหนดพาธเซฟไฟล์ลงในเครื่องคอมพิวเตอร์อัตโนมัติ
        saveFilePath = Path.Combine(Application.persistentDataPath, "player_save.json");
    }

    void Start()
    {
        if (playerStats != null)
        {
            LoadGameAndCalculateOffline();
        }
        else
        {
            Debug.LogWarning("Player stats is not assigned; save data was not loaded.");
        }
    }

    // ฟังก์ชันเซฟเกม (เรียกใช้ตอนปิดเกม หรือกดปุ่ม Save)
    public void SaveGameData()
    {
        if (playerStats == null) return;

        PlayerSaveData data = new PlayerSaveData();
        data.playerLevel = playerStats.currentLevel;
        data.playerGold = playerStats.currentGold;
        data.lastSavedTime = DateTime.UtcNow.ToString(); // บันทึกเวลามาตรฐานสากลป้องกันคนโกงเวลาเครื่อง

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(saveFilePath, json);
        Debug.Log($"💾 [Save System] บันทึกข้อมูลสำเร็จไว้ที่: {saveFilePath}");
    }

    // ฟังก์ชันโหลดเกม + คำนวณแจกของฟาร์มออฟไลน์ย้อนหลัง (ตามไอเดียข้อ 13)
    public void LoadGameAndCalculateOffline()
    {
        if (!File.Exists(saveFilePath))
        {
            Debug.Log("🆕 [Save System] ไม่พบไฟล์เซฟเดิม ดำเนินการสร้างตัวละครใหม่เลเวล 1");
            return;
        }

        string json = File.ReadAllText(saveFilePath);
        PlayerSaveData data;
        try
        {
            data = JsonUtility.FromJson<PlayerSaveData>(json);
        }
        catch (ArgumentException exception)
        {
            Debug.LogError($"[Save System] Cannot read save data: {exception.Message}");
            return;
        }

        if (data == null)
        {
            Debug.LogError("[Save System] Save data is empty or invalid.");
            return;
        }

        // 1. โหลดค่าคืนกลับไปที่ตัวละคร
        playerStats.currentLevel = data.playerLevel;
        playerStats.currentGold = data.playerGold;

        // 2. คำนวณเวลาระบบฟาร์มออฟไลน์ (Offline Progress Logic)
        if (!string.IsNullOrEmpty(data.lastSavedTime))
        {
            if (!DateTime.TryParse(data.lastSavedTime, null, System.Globalization.DateTimeStyles.RoundtripKind, out DateTime lastInGameTime))
            {
                Debug.LogWarning("[Save System] Saved timestamp is invalid; offline rewards were skipped.");
                return;
            }
            DateTime currentTime = DateTime.UtcNow;

            TimeSpan timeOffline = currentTime - lastInGameTime;
            double totalSecondsOffline = Math.Max(0d, timeOffline.TotalSeconds);

            // จำกัดเพดานสูงสุดไม่เกิน 24 ชั่วโมง (86,400 วินาที) ตามไอเดียข้อ 13
            if (totalSecondsOffline > 86400) totalSecondsOffline = 86400;

            if (totalSecondsOffline >= 60) // ออฟไลน์ไปมากกว่า 1 นาที ถึงจะคำนวณแจกรางวัล
            {
                CalculateOfflineRewards(totalSecondsOffline);
            }
        }
    }

    private void CalculateOfflineRewards(double seconds)
    {
        // สมมติว่าใน 1 นาที (60 วินาที) บอทจะฟาร์มได้ 50 EXP และ 20 ทอง
        float ratePerSecondEXP = 50f / 60f;
        float ratePerSecondGold = 20f / 60f;

        float earnedEXP = (float)(seconds * ratePerSecondEXP);
        float earnedGold = (float)(seconds * ratePerSecondGold);

        // จ่ายของรางวัลย้อนหลังให้ตัวละครผู้เล่นทันทีเมื่อล็อกอินเข้าเกม
        playerStats.GainExperience(earnedEXP);
        playerStats.currentGold += earnedGold;

        Debug.Log($"⏳ [Offline Progress] คุณออฟไลน์ไปทั้งสิ้น {TimeSpan.FromSeconds(seconds).Hours} ชั่วโมง! " +
                  $"ระบบแจกของรางวัลย้อนหลังเต็มจอ: รับรวมอนุมัติ {earnedEXP} EXP และ {earnedGold} Gold!");
    }

    void OnApplicationQuit()
    {
        SaveGameData(); // บันทึกข้อมูลให้อัตโนมัติเมื่อผู้เล่นกดปิดเกมส์
    }
}
