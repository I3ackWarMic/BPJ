using UnityEngine;
using System.Collections.Generic;

public class BlackMarketMerchant : MonoBehaviour
{
    [Header("Black Market Stock")]
    public List<GameItem> itemsForSale = new List<GameItem>();
    
    [Header("Currency Verification")]
    public int bossSoulCrystals = 0; // ผลึกวิญญาณที่ผู้เล่นครอบครอง (ได้จากบอสเท่านั้น)

    // สั่งให้ร้านค้าทำการสุ่มของล่วงหน้า (The Black Market System ตามไอเดียข้อ 11)
    public void RollBlackMarketItems(int currentStageLevel)
    {
        itemsForSale.Clear();
        Debug.Log("🎲 [Black Market] พ่อค้าตลาดมืดแรนด้อมสินค้าข้ามขั้นล่วงหน้ามาวางขาย...");

        // จำลองการเสกของข้ามขั้นล่วงหน้า (เอาความยาวด่านปัจจุบัน + 5 เลเวลข้างหน้ามาขายล่อใจผู้เล่น)
        int advancedLevel = (currentStageLevel * 10) + 5; 

        itemsForSale.Add(new GameItem { itemName = $"ดาบทำลายล้างล่วงหน้า Lv.{advancedLevel}", rarity = "Purple", mainStatPower = advancedLevel * 15 });
        itemsForSale.Add(new GameItem { itemName = $"เกราะมหาเทพอนาคต Lv.{advancedLevel}", rarity = "Orange", mainStatPower = advancedLevel * 25 });

        foreach (var item in itemsForSale)
        {
            Debug.Log($"🛒 [ตลาดมืดมีของมาโชว์]: [{item.rarity}] {item.itemName} (พลัง: {item.mainStatPower})");
        }
    }

    // ฟังก์ชันระบบซื้อของข้ามขั้น (ต้องใช้ผลึกวิญญาณบอสซื้อเท่านั้นตามข้อ 11)
    public void BuyAdvancedItem(int itemIndex)
    {
        if (itemIndex < 0 || itemIndex >= itemsForSale.Count) return;

        int costPrice = 3; // กำหนดราคาค่าตัวใช้ ผลึกวิญญาณบอส 3 ชิ้นในการซื้อ

        if (bossSoulCrystals >= costPrice)
        {
            bossSoulCrystals -= costPrice;
            GameItem purchasedItem = itemsForSale[itemIndex];

            // ส่งไอเทมที่ซื้อข้ามขั้นได้เข้าสู่ระบบกระเป๋าผู้เล่นทันที
            InventorySalvageSystem inventory = FindFirstObjectByType<InventorySalvageSystem>();
            if (inventory != null)
            {
                inventory.AddItemToInventory(purchasedItem.itemName, purchasedItem.rarity, purchasedItem.mainStatPower);
            }

            itemsForSale.RemoveAt(itemIndex);
            Debug.Log($"🎉 [Black Market] ซื้อสำเร็จ! ตัวละครแข็งแกร่งก้าวกระโดดเพื่อไปทะลวงบอสตัวที่เคยแพ้ได้ทันที!");
        }
        else
        {
            Debug.LogWarning($"❌ [Black Market] ผลึกวิญญาณบอสไม่พอ! ต้องมีอย่างน้อย {costPrice} ชิ้น (คุณมี {bossSoulCrystals} ชิ้น)");
        }
    }
}
