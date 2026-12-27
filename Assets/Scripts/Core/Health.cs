using UnityEngine;
using System;

public class Health : MonoBehaviour
{
    public float maxHealth = 100f;
    public float Current { get; private set; }
    public event Action<float, float> Changed;
    public event Action Died;

    void Awake() { Current = maxHealth; }
    public void Damage(float amount)
    {
        if (Current <= 0) return;
        Current = Mathf.Max(0, Current - Mathf.Abs(amount));
        Changed?.Invoke(Current, maxHealth);
        if (Current <= 0) Died?.Invoke();
    }
    public void Heal(float amount)
    {
        if (Current <= 0) return;
        Current = Mathf.Min(maxHealth, Current + Mathf.Abs(amount));
        Changed?.Invoke(Current, maxHealth);
    }
}
