using UnityEngine;

public class PlayerSkillTree : MonoBehaviour
{
    public bool hasPassiveSkill;
    public bool hasActiveSkill1;
    public bool hasElementSystem;
    public bool hasUltimateSkill;

    public void CheckAndUnlockSkills(int level)
    {
        hasPassiveSkill |= level >= 5;
        hasActiveSkill1 |= level >= 10;
        hasElementSystem |= level >= 20;
        hasUltimateSkill |= level >= 30;
    }

    public void CastActiveSkill1(ref float playerMana)
    {
        const float manaCost = 20f;
        if (hasActiveSkill1 && playerMana >= manaCost)
        {
            playerMana -= manaCost;
        }
    }
}
