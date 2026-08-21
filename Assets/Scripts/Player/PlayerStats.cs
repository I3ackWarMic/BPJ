using Unity.Netcode;
using UnityEngine;

public class PlayerStats : NetworkBehaviour
{
    [Header("Player Identity")]
    public string className = "Warrior";

    [Header("Core Stats")]
    public int currentLevel = 1;
    public int maxLevelCap = 100;
    public float currentEXP;
    public float currentGold;
    public float maxMana = 100f;
    public float currentMana = 100f;

    private void Start()
    {
        currentMana = maxMana;
    }

    public void GainExperience(float amount)
    {
        if (amount <= 0f || currentLevel >= maxLevelCap) return;

        currentEXP += amount;
        while (currentEXP >= CalculateRequiredEXP() && currentLevel < maxLevelCap)
        {
            currentEXP -= CalculateRequiredEXP();
            LevelUp();
        }
    }

    private float CalculateRequiredEXP()
    {
        return currentLevel <= 20 ? 100f : currentLevel * 50f;
    }

    private void LevelUp()
    {
        currentLevel++;
        maxMana += 10f;
        currentMana = maxMana;

        PlayerSkillTree skillTree = GetComponent<PlayerSkillTree>();
        if (skillTree != null)
        {
            skillTree.CheckAndUnlockSkills(currentLevel);
        }
    }
}
