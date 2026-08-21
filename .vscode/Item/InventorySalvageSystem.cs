using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class GameItem
{
    public string itemName;
    public string rarity; // White, Green, Blue, Purple, Orange
    public float mainStatPower;
}

public class InventorySalvageSystem : MonoBehaviour
{
    [Header("Inventory Inventory")]
    public List<GameItem> itemsInBag = new List<GameItem>();
    public int bagSlotLimit = 50;

    [Header("Upgrade Materials Progress")]
    public float upgradeDustAmount = 0f; // ผงตีบวกที่ได้จากการย่อยของขยะ

    // ฟังก์ชันกดรับของเข้ากระเป๋าเมื่อผู้เล่นหรือบอทวิ่งฟาร์มเก็บมาได้
    public void AddItemToInventory(string name, string rarity, float power)
    {
        if (itemsInBag.Count >= bagSlotLimit)
        {
            Debug.LogWarning("❌ [Inventory] กระเป๋าเต็มแล้ว! ของดร็อปล้นกรุณากดสลายไอเทมขยะ");
            return;
        }

        GameItem newItem = new GameItem { itemName = name, rarity = rarity, mainStatPower = power };
        itemsInBag.Add(newItem);
        Debug.Log($"🎒 [Inventory] ได้รับไอเทมใหม่: [{rarity}] {name} ใส่ลงกระเป๋าแล้ว");
    }

    // ปุ่มกดคลิกเดียวสลายขยะออโต้ทั้งกระเป๋า (Auto Salvage System ตามไอเดียข้อ 6-8)
    public void TriggerAutoSalvage()
    {
        int salvageCount = 0;

        // วนลูปตรวจสอบไอเทมทั้งหมดในกระเป๋าจากหลังไปหน้า
        for (int i = itemsInBag.Count - 1; i >= 0; i--)
        {
            // ดักจับทำลายเฉพาะของเกรดสีขาว (Common) ตามกฎไอเดียหน้า 2
            if (itemsInBag[i].rarity == "White")
            {
                itemsInBag.RemoveAt(i); // ลบออกจากกระเป๋า
                upgradeDustAmount += 10f; // เปลี่ยนของขาว 1 ชิ้นให้กลายเป็นผงตีบวก 10 ชิ้น
                salvageCount++;
            }
        }

        Debug.Log($"♻️ [Auto-Salvage] สลายไอเทมขยะสีขาวสำเร็จ {salvageCount} ชิ้น! คืนรูปกลับมาเป็น ผงตีบวกสะสมรวม: {upgradeDustAmount} ผง");
    }
}
