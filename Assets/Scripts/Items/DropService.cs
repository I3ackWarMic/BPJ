using UnityEngine;

namespace IteraQuest
{
    public static class DropService
    {
        private static readonly string[] WeaponNames =
        {
            "Iron Blade", "Ash Staff", "Monk Wraps", "Hunter Bow"
        };

        public static ItemRarity RollRarity(bool fromBoss)
        {
            float roll = Random.value;
            float legendary = fromBoss ? 0.025f : 0.005f;
            float epic = fromBoss ? 0.08f : 0.025f;
            float rare = fromBoss ? 0.15f : 0.07f;
            float uncommon = fromBoss ? 0.30f : 0.20f;
            if (roll < legendary) return ItemRarity.Legendary;
            if (roll < legendary + epic) return ItemRarity.Epic;
            if (roll < legendary + epic + rare) return ItemRarity.Rare;
            if (roll < legendary + epic + rare + uncommon) return ItemRarity.Uncommon;
            return ItemRarity.Common;
        }

        public static EquipmentItem RollItem(int stage, DifficultyTier difficulty, HeroClass heroClass, bool fromBoss)
        {
            ItemRarity rarity = RollRarity(fromBoss);
            EquipSlot slot = (EquipSlot)Random.Range(0, 6);
            int itemLevel = stage * 5 + (fromBoss ? 5 : 0);
            float power = (20f + itemLevel * 4f) * RarityMult(rarity) * (fromBoss ? 1.35f : 1f);
            if (slot != EquipSlot.Weapon) power *= 0.45f;

            var item = new EquipmentItem
            {
                itemName = NameFor(slot, heroClass, rarity),
                rarity = rarity,
                slot = slot,
                setName = rarity >= ItemRarity.Epic ? "Dawnbound" : "Wanderer",
                itemLevel = itemLevel,
                mainPower = power,
                socketCount = rarity == ItemRarity.Legendary ? 2 : rarity == ItemRarity.Epic ? 1 : 0
            };

            int extraSubs = ExtraSubCount(rarity) + (difficulty == DifficultyTier.Hell ? 1 : difficulty == DifficultyTier.Nightmare ? 0 : 0);
            if (difficulty != DifficultyTier.Normal && extraSubs < ExtraSubCount(rarity) + 1 && rarity >= ItemRarity.Rare)
                extraSubs++;
            AddSubStats(item, extraSubs);
            return item;
        }

        public static int GoldDrop(int stage, bool fromBoss)
        {
            int baseGold = 8 + stage * 4;
            return fromBoss ? baseGold * 8 : baseGold + Random.Range(0, 6);
        }

        public static float ExpDrop(int stage, bool fromBoss)
        {
            float value = 18f + stage * 6f;
            return fromBoss ? value * 12f : value;
        }

        private static float RarityMult(ItemRarity rarity)
        {
            switch (rarity)
            {
                case ItemRarity.Uncommon: return 1.2f;
                case ItemRarity.Rare: return 1.5f;
                case ItemRarity.Epic: return 2.1f;
                case ItemRarity.Legendary: return 3.2f;
                default: return 1f;
            }
        }

        private static int ExtraSubCount(ItemRarity rarity)
        {
            switch (rarity)
            {
                case ItemRarity.Rare: return 1;
                case ItemRarity.Epic: return 2;
                case ItemRarity.Legendary: return 3;
                default: return 0;
            }
        }

        private static void AddSubStats(EquipmentItem item, int count)
        {
            string[] ids = { "atkSpeed", "critRate", "critDamage", "lifeSteal" };
            for (int i = 0; i < count; i++)
            {
                string id = ids[Random.Range(0, ids.Length)];
                float value = id == "lifeSteal" ? Random.Range(0.02f, 0.06f) : Random.Range(0.03f, 0.12f);
                item.subStats.Add(new SubStat(id, value));
            }
        }

        private static string NameFor(EquipSlot slot, HeroClass heroClass, ItemRarity rarity)
        {
            if (slot == EquipSlot.Weapon)
                return $"{rarity} {WeaponNames[(int)heroClass]}";
            return $"{rarity} {slot}";
        }
    }
}
