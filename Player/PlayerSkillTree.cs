using UnityEngine;

public class PlayerSkillTree : MonoBehaviour
{
    [Header("Skill Unlocks Status")]
    public bool hasPassiveSkill = false;   // ปลดล็อกเลเวล 5
    public bool hasActiveSkill1 = false;   // ปลดล็อกเลเวล 10
    public bool hasElementSystem = false;  // ปลดล็อกเลเวล 20 (ระบบธาตุ/สถานะผิดปกติ)
    public bool hasUltimateSkill = false;  // ปลดล็อกเลเวล 30

    // ฟังก์ชันนี้จะถูกเรียกทำงานอัตโนมัติจากไฟล์สเตตัสทุกครั้งที่เลเวลอัป (ตามเกณฑ์ข้อ 10)
    public void CheckAndUnlockSkills(int level)
    {
        // 1. เลเวล 5: ปลดล็อกสกิลติดตัว (Passive) เช่น ท่า Iron Will โล่แสงสีทอง หรือเพิ่มอัตราคริติคอล
        if (level >= 5 && !hasPassiveSkill)
        {
            hasPassiveSkill = true;
            Debug.Log("🔓 [Skill Tree] เลเวล 5: ปลดล็อกสกิลติดตัว (Passive Skill) ประจำอาชีพแล้ว!");
        }

        // 2. เลเวล 10: ปลดล็อก Active สกิลแรก เช่น ท่าฟันติดสถานะมึนงง Stun 1.5 วิ หรือปล่อย Fireball
        if (level >= 10 && !hasActiveSkill1)
        {
            hasActiveSkill1 = true;
            Debug.Log("🔓 [Skill Tree] เลเวล 10: ปลดล็อก Active Skill ท่าโจมตีแรกประจำสายอาชีพ!");
        }

        // 3. เลเวล 20: ปลดล็อกระบบธาตุ (Fire/Ice/Poison) และสถานะผิดปกติ (แช่แข็ง/ติดพิษ)
        if (level >= 20 && !hasElementSystem)
        {
            hasElementSystem = true;
            Debug.Log("🔓 [Skill Tree] เลเวล 20: เปิดใช้งานระบบธาตุ บัฟ/เดบัฟ สเตตัสแช่แข็งและติดพิษเต็มรูปแบบ");
        }

        // 4. เลเวล 30 ขึ้นไป: เปิดใช้งานสกิลไม้ตายใหญ่ (Ultimate) เพื่อรับมือกับกลไกบอสที่ซับซ้อน
        if (level >= 30 && !hasUltimateSkill)
        {
            hasUltimateSkill = true;
            Debug.Log("🔓 [Skill Tree] เลเวล 30: ปลดล็อกสกิลไม้ตายสูงสุด (Ultimate Skill) ห่าฝนธนูหรือหมัดรัวร้อยนัด!");
        }
    }

    // ตัวอย่างลอจิกการใช้มานาและคูลดาวน์ในการรันสกิล (ไอเดียข้อ 3.1)
    public void CastActiveSkill1(ref float playerMana)
    {
        if (!hasActiveSkill1) return;
        
        float manaCost = 20f;
        if (playerMana >= manaCost)
        {
            playerMana -= manaCost;
            Debug.Log("🔥 [Skill Cast] รันสคริปต์ปล่อยสกิล Active ดักโจมตีศัตรูพร้อมคำนวณคูลดาวน์หลังบ้าน!");
        }
        else
        {
            Debug.LogWarning("❌ มานาไม่เพียงพอสำหรับใช้งานสกิล");
        }
    }
}
