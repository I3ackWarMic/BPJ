using UnityEngine;
using UnityEngine.UI; // ต้องระบุเพื่อใช้งานระบบ UI Slider
using TMPro;        // สำหรับควบคุมตัวหนังสือแสดงสถานะ

public class _3DWeaponSystem : MonoBehaviour
{
    [Header("Weapon Stats")]
    public string weaponName = "ดาบยักษ์ผู้ทำลายล้าง";
    public float baseDamage = 150f;
    public float maxDurability = 100f;
    public float currentDurability = 100f;

    [Header("UX/UI Elements Connection")]
    public Slider durabilitySlider;   // ลากหลอด UI Slider ใน Unity มาใส่ช่องนี้
    public Image sliderFillImage;     // ลากตัวเนื้อหลอดด้านใน (Fill) มาใส่ช่องนี้เพื่อคุมสี
    public TextMeshProUGUI alertText; // ลากตัวหนังสือแจ้งเตือนมาใส่ช่องนี้

    [Header("UI Color Settings")]
    public Color normalColor = Color.green;
    public Color warningColor = Color.yellow;
    public Color brokenColor = Color.red;

    void Start()
    {
        UpdateWeaponUI(); // สั่งให้อัปเดตหน้าจอตั้งแต่เริ่มเกม
    }

    // คำนวณพลังโจมตีจริงอิงตามเกณฑ์สีและความทนทาน (ตามไอเดียข้อ 12)
    public float CalculateCurrentDamage()
    {
        float durabilityPercent = (currentDurability / maxDurability) * 100f;

        if (durabilityPercent >= 90f)
        {
            return baseDamage * 1.1f; // สภาพสมบูรณ์รับโบนัสพลังโจมตี 10%
        }
        else if (durabilityPercent > 30f)
        {
            return baseDamage; // สภาพปกติ
        }
        else if (durabilityPercent > 0f)
        {
            return baseDamage * 0.5f; // สภาพชำรุด ดาเมจหายวับไป 50%
        }
        else
        {
            return 1f; // สภาพแตกสลาย ดาเมจเหลือ 1 และโบนัส Option หายทั้งหมด
        }
    }

    // ฟังก์ชันหักความทนทานเมื่อตัวละครผู้เล่นตาย (หักครั้งละ 10% ตามไอเดียข้อ 12)
    public void HandlePlayerDeath()
    {
        currentDurability -= 10f; 
        if (currentDurability < 0f) currentDurability = 0f;
        
        UpdateWeaponUI(); // อัปเดตหน้าจอทันทีเมื่อเกิดการเปลี่ยนแปลง
        Debug.Log($"📉 [Weapon] สภาพอาวุธหลังตัวละครตายคงเหลือ: {currentDurability}%");
    }

    // ฟังก์ชันซ่อมแซมอาวุธ (รองรับเงื่อนไขผลึกวิญญาณจากบอสตามไอเดียข้อ 12)
    public void ExecuteRepair(bool isSoulCrystalMaterial)
    {
        if (currentDurability <= 0f)
        {
            if (!isSoulCrystalMaterial)
            {
                Debug.LogError("🚨 [UI Alert] อาวุธแตกเหลือ 0% ต้องใช้ 'ผลึกวิญญาณ' ซ่อมเท่านั้น!");
                return;
            }
            currentDurability = maxDurability;
            Debug.Log("🔧 [Repair] ชุบชีวิตอาวุธแตกสลายด้วยผลึกวิญญาณสำเร็จ!");
        }
        else
        {
            currentDurability = maxDurability;
            Debug.Log("🔧 [Repair] ซ่อมบำรุงรักษาอาวุธทั่วไปเรียบร้อย!");
        }
        UpdateWeaponUI();
    }

    // ฟังก์ชันควบคุมสีของหลอด UI และข้อความเตือนหน้าจออัตโนมัติ (UX/UI Logic)
    private void UpdateWeaponUI()
    {
        if (maxDurability <= 0f)
        {
            maxDurability = 1f;
        }

        currentDurability = Mathf.Clamp(currentDurability, 0f, maxDurability);

        if (durabilitySlider == null || sliderFillImage == null) return;

        // อัปเดตค่าความทนทานลงบนหลอดสไลด์บนหน้าจอ
        durabilitySlider.maxValue = maxDurability;
        durabilitySlider.value = currentDurability;

        float percent = (currentDurability / maxDurability) * 100f;

        // เปลี่ยนสีหลอดตามเกณฑ์และแสดงข้อความแจ้งเตือนกลางจอตามระบบของคุณ
        if (percent > 30f)
        {
            sliderFillImage.color = normalColor;
            if (alertText != null) alertText.text = "อาวุธปกติ (ดาเมจ 100%)";
        }
        else if (percent > 0f)
        {
            sliderFillImage.color = warningColor;
            if (alertText != null) alertText.text = "⚠️ คำเตือนสีเหลือง: อาวุธชำรุด ดาเมจลดลง 50%!";
        }
        else
        {
            sliderFillImage.color = brokenColor;
            if (alertText != null) alertText.text = "🚨 คำเตือนสีแดง: อาวุธแตกสลาย! พลังโจมตีเหลือ 1";
        }
    }
}
