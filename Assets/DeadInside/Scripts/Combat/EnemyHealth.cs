using UnityEngine;
using UnityEngine.Events;

namespace DeadInside
{
    [RequireComponent(typeof(Collider))]
    public class EnemyHealth : MonoBehaviour, IDamageable
    {
        public float maxHealth = 80f;
        public UnityEvent onDeath;
        public float Health { get; private set; }

        private Rigidbody body;
        private bool dead;

        private void Awake()
        {
            Health = maxHealth;
            body = GetComponent<Rigidbody>();
        }

        public void TakeDamage(float amount, Vector3 hitPoint, Vector3 impulse)
        {
            if (dead) return;
            Health -= Mathf.Max(0f, amount);
            if (body != null && !body.isKinematic)
                body.AddForceAtPosition(impulse, hitPoint, ForceMode.Impulse);

            if (Health <= 0f)
            {
                dead = true;
                onDeath?.Invoke();
                Destroy(gameObject, 1.5f);
            }
        }
    }
}
