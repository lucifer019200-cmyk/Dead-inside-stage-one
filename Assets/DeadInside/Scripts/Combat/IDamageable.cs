using UnityEngine;

namespace DeadInside
{
    public interface IDamageable
    {
        void TakeDamage(float amount, Vector3 hitPoint, Vector3 impulse);
    }
}
