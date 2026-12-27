using UnityEngine;
public class MobileActionButton : MonoBehaviour
{
    public PlayerCombat combat;
    public SkillSystem skills;
    public PotionInventory potions;
    public void Attack() { if (combat) combat.Attack(); }
    public void Skill() { if (skills) skills.UseSkill(); }
    public void Heal() { if (potions) potions.UseHealthPotion(); }
    public void Jump() { var motor = FindObjectOfType<ThirdPersonMotor>(); if (motor) motor.QueueJump(); }
}
