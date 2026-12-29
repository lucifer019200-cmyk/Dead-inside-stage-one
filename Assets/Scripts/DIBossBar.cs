using UnityEngine;

public class DIBossBar : MonoBehaviour
{
    private DIEnemy currentBoss;
    private float nextScan;

    void Update()
    {
        if (Time.time < nextScan) return;

        nextScan = Time.time + 0.5f;
        currentBoss = null;

        var enemies = FindObjectsOfType<DIEnemy>();

        foreach (var enemy in enemies)
        {
            if (enemy != null && enemy.boss && enemy.health > 0)
            {
                currentBoss = enemy;
                break;
            }
        }
    }

    void OnGUI()
    {
        if (currentBoss == null) return;

        float maxHP = Mathf.Max(1f, currentBoss.maxHealth);
        float hp = Mathf.Clamp01(currentBoss.health / maxHP);

        float width = Mathf.Min(420, Screen.width * 0.62f);
        float x = (Screen.width - width) / 2f;

        GUI.Box(
            new Rect(x, Screen.height - 45, width, 25),
            currentBoss.name + "  " + Mathf.CeilToInt(currentBoss.health) + " HP"
        );

        GUI.Box(
            new Rect(x, Screen.height - 20, width * hp, 8),
            ""
        );
    }
}
