using UnityEngine;

public class DIShield : MonoBehaviour
{
    public bool IsBlocking { get; private set; }
    public bool MobileToggle;
    public float damageReduction = .72f;
    public float energyDrain = 13f;

    DIPlayer player;

    void Awake()
    {
        player = GetComponent<DIPlayer>();
    }

    void Update()
    {
        bool wants =
            Input.GetKey(KeyCode.C) ||
            MobileToggle ||
            DIMobileInput.ShieldHeld;

        IsBlocking = wants && player &&
                player.health && !player.health.IsDown &&
                     player.energy > 0 &&
                     !player.IsDodging;

        if (IsBlocking)
        {
            player.energy = Mathf.Max(
                0,
                player.energy - energyDrain * Time.deltaTime
            );
        }
    }

    public float ReduceDamage(float damage)
    {
        return IsBlocking
            ? damage * (1f - damageReduction)
            : damage;
    }
}
