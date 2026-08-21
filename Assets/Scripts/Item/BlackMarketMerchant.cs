using System.Collections.Generic;
using UnityEngine;

public class BlackMarketMerchant : MonoBehaviour
{
    public List<GameItem> itemsForSale = new List<GameItem>();
    public int bossSoulCrystals;

    public void RollBlackMarketItems(int currentStageLevel)
    {
        itemsForSale.Clear();
        int advancedLevel = currentStageLevel * 10 + 5;
        itemsForSale.Add(new GameItem { itemName = $"Destruction Sword Lv.{advancedLevel}", rarity = "Purple", mainStatPower = advancedLevel * 15f });
        itemsForSale.Add(new GameItem { itemName = $"Future Armor Lv.{advancedLevel}", rarity = "Orange", mainStatPower = advancedLevel * 25f });
    }

    public bool BuyAdvancedItem(int itemIndex)
    {
        const int costPrice = 3;
        if (itemIndex < 0 || itemIndex >= itemsForSale.Count || bossSoulCrystals < costPrice) return false;
        InventorySalvageSystem inventory = FindFirstObjectByType<InventorySalvageSystem>();
        if (inventory == null || !inventory.AddItemToInventory(itemsForSale[itemIndex].itemName, itemsForSale[itemIndex].rarity, itemsForSale[itemIndex].mainStatPower)) return false;
        bossSoulCrystals -= costPrice;
        itemsForSale.RemoveAt(itemIndex);
        return true;
    }
}
