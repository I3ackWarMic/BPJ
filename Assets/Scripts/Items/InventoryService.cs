using System.Collections.Generic;
using UnityEngine;

namespace IteraQuest
{
    public class InventoryService : MonoBehaviour
    {
        public readonly List<EquipmentItem> Items = new List<EquipmentItem>();
        public readonly Dictionary<EquipSlot, EquipmentItem> Equipped = new Dictionary<EquipSlot, EquipmentItem>();
        public int BagLimit = 50;
        public bool AutoSalvageCommon = true;

        public bool TryAdd(EquipmentItem item)
        {
            if (Items.Count >= BagLimit)
            {
                Salvage(item);
                return true;
            }

            if (AutoSalvageCommon && item.rarity == ItemRarity.Common)
            {
                Salvage(item);
                return true;
            }

            Items.Add(item);
            MaybeAutoEquip(item);
            return true;
        }

        public void Salvage(EquipmentItem item)
        {
            if (GameSession.HasInstance)
                GameSession.Instance.UpgradeDust += DustFor(item.rarity);
            Items.Remove(item);
        }

        public void SalvageAllCommon()
        {
            for (int i = Items.Count - 1; i >= 0; i--)
            {
                if (Items[i].rarity == ItemRarity.Common)
                    Salvage(Items[i]);
            }
        }

        public void Equip(EquipmentItem item)
        {
            Equipped[item.slot] = item;
            GameSession.Instance?.Player?.RefreshPaperdoll();
        }

        public float GearPower
        {
            get
            {
                float total = 0f;
                foreach (KeyValuePair<EquipSlot, EquipmentItem> pair in Equipped)
                    total += pair.Value.mainPower * pair.Value.DamageMultiplier;
                return total;
            }
        }

        public float SubStat(string id)
        {
            float total = 0f;
            foreach (KeyValuePair<EquipSlot, EquipmentItem> pair in Equipped)
            {
                foreach (SubStat stat in pair.Value.subStats)
                {
                    if (stat.id == id)
                        total += stat.value;
                }
            }
            return total;
        }

        public int SetPieces(string setName)
        {
            int count = 0;
            foreach (KeyValuePair<EquipSlot, EquipmentItem> pair in Equipped)
            {
                if (pair.Value.setName == setName) count++;
            }
            return count;
        }

        public EquipmentItem Weapon
        {
            get
            {
                Equipped.TryGetValue(EquipSlot.Weapon, out EquipmentItem weapon);
                return weapon;
            }
        }

        private void MaybeAutoEquip(EquipmentItem item)
        {
            if (!Equipped.TryGetValue(item.slot, out EquipmentItem current) || item.mainPower > current.mainPower)
                Equip(item);
        }

        private static float DustFor(ItemRarity rarity)
        {
            switch (rarity)
            {
                case ItemRarity.Uncommon: return 18f;
                case ItemRarity.Rare: return 40f;
                case ItemRarity.Epic: return 90f;
                case ItemRarity.Legendary: return 180f;
                default: return 10f;
            }
        }
    }
}
