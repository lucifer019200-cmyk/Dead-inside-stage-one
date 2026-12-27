using UnityEngine;
[RequireComponent(typeof(Health))]
public class EnemyAI : MonoBehaviour
{
    public float detectRange = 10f;
    public float attackRange = 1.7f;
    public float moveSpeed = 2.4f;
    public float damage = 10f;
    public float attackDelay = 1.4f;
    Transform player;
    Health health;
    float nextAttack;
    void Awake() { health = GetComponent<Health>(); health.Died += Die; }
    void Start()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p) player = p.transform;
    }
    void Update()
    {
        if (!player || health.Current <= 0) return;
        float d = Vector3.Distance(transform.position, player.position);
        if (d > detectRange) return;
        Vector3 dir = player.position - transform.position; dir.y = 0;
        if (dir.sqrMagnitude > 0.01f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 6 * Time.deltaTime);
        if (d > attackRange) transform.position += transform.forward * moveSpeed * Time.deltaTime;
        else if (Time.time >= nextAttack)
        {
            nextAttack = Time.time + attackDelay;
            var h = player.GetComponent<Health>();
            if (h) h.Damage(damage);
        }
    }
    public void TakeDamage(float amount) { health.Damage(amount); }
    void Die() { Destroy(gameObject, 0.15f); }
}
