using UnityEngine;
using UnityEngine.Events;

namespace DeadInside
{
    public class PlayerVitals : MonoBehaviour
    {
        [Min(1f)] public float maxHealth = 150f;
        [Min(0f)] public float maxEnergy = 100f;
        [Min(0f)] public float energyRegenPerSecond = 8f;

        public UnityEvent<float, float> onHealthChanged;
        public UnityEvent<float, float> onEnergyChanged;

        public float Health { get; private set; }
        public float Energy { get; private set; }

        private void Awake()
        {
            Health = maxHealth;
            Energy = maxEnergy;
            Publish();
        }

        private void Update()
        {
            if (Energy < maxEnergy)
            {
                Energy = Mathf.Min(maxEnergy, Energy + energyRegenPerSecond * Time.deltaTime);
                onEnergyChanged?.Invoke(Energy, maxEnergy);
            }
        }

        public bool SpendEnergy(float amount)
        {
            if (Energy < amount) return false;
            Energy -= amount;
            onEnergyChanged?.Invoke(Energy, maxEnergy);
            return true;
        }

        public void RestoreHealth(float amount)
        {
            Health = Mathf.Clamp(Health + Mathf.Max(0f, amount), 0f, maxHealth);
            onHealthChanged?.Invoke(Health, maxHealth);
        }

        public void TakeDamage(float amount)
        {
            Health = Mathf.Clamp(Health - Mathf.Max(0f, amount), 0f, maxHealth);
            onHealthChanged?.Invoke(Health, maxHealth);
        }

        private void Publish()
        {
            onHealthChanged?.Invoke(Health, maxHealth);
            onEnergyChanged?.Invoke(Energy, maxEnergy);
        }
    }
}
