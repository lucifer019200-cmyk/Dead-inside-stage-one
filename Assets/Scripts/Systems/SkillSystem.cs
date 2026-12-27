using UnityEngine;
public class SkillSystem : MonoBehaviour
{
    public float skillDamage = 45f;
    public float radius = 4f;
    public float cooldown = 8f;
    public AudioSource audioSource;
    public AudioClip skillClip;
    float readyAt;
    public bool IsReady => Time.time >= readyAt;
    public void UseSkill()
    {
        if (!IsReady) return;
        readyAt = Time.time + cooldown;
        if (audioSource && skillClip) audioSource.PlayOneShot(skillClip);
        foreach (var e in Physics.OverlapSphere(transform.position, radius))
        {
            var enemy = e.GetComponentInParent<EnemyAI>();
            if (enemy) enemy.TakeDamage(skillDamage);
        }
    }
}
