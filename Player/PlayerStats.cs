using Unity.Netcode;
using UnityEngine;

public class PlayerStats : NetworkBehaviour
{
    [Header("Player Identity")]
    public string className = "Warrior"; // นักดาบ, นักเวทย์, พระหมัด, นักธนู

    [Header("Core Stats")]
    public int currentLevel = 1;
    public int maxLevelCap = 100; // เพดานเลเวลสูงสุดที่ 100 ตามไอเดีย
    public float currentEXP = 0f;
    public float currentGold = 0f;
    
    public float maxMana = 100f;
    public float currentMana = 100f;

    void Start()
    {
        currentMana = maxMana;
    }

    // ฟังก์ชันรับ EXP (คำนวณสูตรไต่ระดับช่วงแรกไว 1-20 ตามข้อ 9)
    public void GainExperience(float amount)
    {
        if (currentLevel >= maxLevelCap) return;

        currentEXP += amount;
        float requiredEXP = CalculateRequiredEXP();

        while (currentEXP >= requiredEXP && currentLevel < maxLevelCap)
        {
            currentEXP -= requiredEXP;
            LevelUp();
            requiredEXP = CalculateRequiredEXP(); // คำนวณ EXP ด่านถัดไป
        }
    }

    // สูตรคณิตศาสตร์แบ่งเกณฑ์ EXP ตามช่วงเลเวลของคุณ (ไอเดียข้อ 9)
    private float CalculateRequiredEXP()
    {
        // เลเวล 1-20 แรกใช้ EXP น้อยมากเพื่อให้ผ่านไวใน 15-30 นาทีแรก
        if (currentLevel <= 20)
        {
            return 100f; 
        }
        // เลเวล 21 ขึ้นไป จะเริ่มใช้สูตรทวีคูณความยากตามมาตรฐานเกม RPG
        else
        {
            return currentLevel * 50f; 
        }
    }

    private void LevelUp()
    {
        currentLevel++;
        maxMana += 10f; // เลเวลอัปแล้วมานาเพิ่มขึ้น
        currentMana = maxMana;
        Debug.Log($"🎉 [Level Up!] ตัวละครเลเวลอัปเป็นระดับ: {currentLevel} (ปลดล็อกขีดจำกัดสกิลใหม่)");
        
        // ส่งคำสั่งเช็คไปยังระบบปลดล็อกสกิลเมื่อเลเวลถึงเกณฑ์
        PlayerSkillTree skillTree = GetComponent<PlayerSkillTree>();
        if (skillTree != null)
        {
            skillTree.CheckAndUnlockSkills(currentLevel);
        }
    }
}
