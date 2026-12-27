using UnityEngine;
public class PlayerCombat : MonoBehaviour
{
    public float damage = 25f;
    public float range = 2.2f;
    public float attackCooldown = 0.55f;
    public Transform attackOrigin;
    public AudioSource audioSource;
    public AudioClip swordClip;
    float nextAttack;
    public void Attack()
    {
        if (Time.time < nextAttack) return;
        nextAttack = Time.time + attackCooldown;
        if (audioSource && swordClip) audioSource.PlayOneShot(swordClip);
        Vector3 origin = attackOrigin ? attackOrigin.position : transform.position + transform.forward;
        foreach (var hit in Physics.OverlapSphere(origin, range))
        {
            if (hit.transform.root == transform.root) continue;
            EnemyAI enemy = hit.GetComponentInParent<EnemyAI>();
            if (enemy) enemy.TakeDamage(damage);
        }
    }
}
