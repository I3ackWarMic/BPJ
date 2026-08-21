using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class GameItem
{
    public string itemName;
    public string rarity;
    public float mainStatPower;
}

public class InventorySalvageSystem : MonoBehaviour
{
    public List<GameItem> itemsInBag = new List<GameItem>();
    public int bagSlotLimit = 50;
    public float upgradeDustAmount;

    public bool AddItemToInventory(string itemName, string rarity, float power)
    {
        if (itemsInBag.Count >= bagSlotLimit) return false;
        itemsInBag.Add(new GameItem { itemName = itemName, rarity = rarity, mainStatPower = power });
        return true;
    }

    public void TriggerAutoSalvage()
    {
        for (int index = itemsInBag.Count - 1; index >= 0; index--)
        {
            if (itemsInBag[index].rarity == "White")
            {
                itemsInBag.RemoveAt(index);
                upgradeDustAmount += 10f;
            }
        }
    }
}
