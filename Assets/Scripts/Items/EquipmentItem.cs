using System;
using System.Collections.Generic;
using UnityEngine;

namespace IteraQuest
{
    [Serializable]
    public class SubStat
    {
        public string id;
        public float value;

        public SubStat(string id, float value)
        {
            this.id = id;
            this.value = value;
        }
    }

    [Serializable]
    public class EquipmentItem
    {
        public string itemName;
        public ItemRarity rarity;
        public EquipSlot slot;
        public string setName;
        public int itemLevel;
        public float mainPower;
        public int socketCount;
        public float durability = 100f;
        public float maxDurability = 100f;
        public List<SubStat> subStats = new List<SubStat>();

        public Color FrameColor
        {
            get
            {
                switch (rarity)
                {
                    case ItemRarity.Uncommon: return new Color(0.25f, 0.85f, 0.35f);
                    case ItemRarity.Rare: return new Color(0.25f, 0.55f, 1f);
                    case ItemRarity.Epic: return new Color(0.72f, 0.28f, 0.95f);
                    case ItemRarity.Legendary: return new Color(1f, 0.55f, 0.12f);
                    default: return new Color(0.85f, 0.85f, 0.85f);
                }
            }
        }

        public float DurabilityPercent => maxDurability <= 0f ? 0f : durability / maxDurability * 100f;

        public float DamageMultiplier
        {
            get
            {
                float percent = DurabilityPercent;
                if (percent >= 90f) return 1.1f;
                if (percent > 30f) return 1f;
                if (percent > 0f) return 0.5f;
                return 0.01f;
            }
        }
    }
}
