using UnityEngine;

public class DIShield : MonoBehaviour
{
    public bool IsBlocking { get; private set; }
    public bool MobileToggle;
    public float damageReduction = .72f;
    public float energyDrain = 13f;
    [Header("Timed Parry")]
    public float parryWindow = .22f;
    float parryTimer;
    bool wasRequested;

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

        bool canBlock = wants && player &&
                player.health && !player.health.IsDown &&
                player.energy > 0 && !player.IsDodging;

        if (wants && !wasRequested) parryTimer = parryWindow;
        else if (parryTimer > 0) parryTimer -= Time.deltaTime;
        wasRequested = wants;
        IsBlocking = canBlock;

        if (IsBlocking)
        {
            player.energy = Mathf.Max(
                0,
                player.energy - energyDrain * Time.deltaTime
            );
        }
    }

    public bool TryParry()
    {
        if (!IsBlocking || parryTimer <= 0f) return false;
        parryTimer = 0f;
        return true;
    }

    public float ReduceDamage(float damage)
    {
        return IsBlocking
            ? damage * (1f - damageReduction)
            : damage;
    }
}
