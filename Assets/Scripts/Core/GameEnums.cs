namespace IteraQuest
{
    public enum HeroClass
    {
        Warrior,
        Mage,
        Monk,
        Archer
    }

    public enum HeroGender
    {
        Male,
        Female
    }

    public enum ItemRarity
    {
        Common,
        Uncommon,
        Rare,
        Epic,
        Legendary
    }

    public enum EquipSlot
    {
        Weapon,
        Helmet,
        Armor,
        Boots,
        Ring,
        Necklace
    }

    public enum GameLanguage
    {
        EN,
        TH,
        CN,
        KR,
        DE,
        JP
    }

    public enum StatusEffect
    {
        None,
        Burn,
        Freeze,
        Poison,
        Stun
    }

    public enum DifficultyTier
    {
        Normal,
        Nightmare,
        Hell
    }

    public enum PlayState
    {
        CharacterSelect,
        Farming,
        BossReady,
        BossFight,
        DefeatChoice
    }
}
