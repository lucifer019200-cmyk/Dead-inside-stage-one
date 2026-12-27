using UnityEngine;
public class PotionInventory : MonoBehaviour
{
    public int healthPotions = 3;
    public int energyPotions = 2;
    public Health health;
    public float healAmount = 40f;
    public void UseHealthPotion()
    {
        if (healthPotions <= 0 || !health) return;
        healthPotions--;
        health.Heal(healAmount);
    }
    public void UseEnergyPotion()
    {
        if (energyPotions <= 0) return;
        energyPotions--;
        var skills = GetComponent<SkillSystem>();
        if (skills) skills.SendMessage("RefreshSkill", SendMessageOptions.DontRequireReceiver);
    }
}
