using UnityEngine;

public class DIBossBar : MonoBehaviour
{
    private DIEnemy currentBoss;
    private DIPlayer player;
    private float nextScan;

    void Start()
    {
        player=FindObjectOfType<DIPlayer>();
    }

    void Update()
    {
        if (Time.time < nextScan) return;

        nextScan = Time.time + 0.5f;
        currentBoss = null;
        if (!player) player=FindObjectOfType<DIPlayer>();
        if (!player) return;

        float nearestDistance=float.MaxValue;
        var enemies = DIEnemy.ActiveEnemies;
        for(int i=0;i<enemies.Count;i++)
        {
            var enemy=enemies[i];
        {
            if (enemy == null || !enemy.boss || enemy.health <= 0) continue;
            float distance=Vector3.Distance(player.transform.position,enemy.transform.position);
            if (distance < nearestDistance)
            {
                nearestDistance=distance;
                currentBoss=enemy;
            }
        }
    }

    void OnGUI()
    {
        if (currentBoss == null || !player) return;
        if (Vector3.Distance(currentBoss.transform.position,player.transform.position)>currentBoss.activationRadius+8f) return;

        float maxHP = Mathf.Max(1f, currentBoss.maxHealth);
        float hp = Mathf.Clamp01(currentBoss.health / maxHP);

        float width = Mathf.Min(420, Screen.width * 0.62f);
        float x = (Screen.width - width) / 2f;

        float y=Screen.width<600?225f:Mathf.Max(140f,Screen.height*.18f);
        GUI.Box(
            new Rect(x, y, width, 25),
            DILocalization.BossName(currentBoss.name) + "  " + Mathf.CeilToInt(currentBoss.health) + " HP"
        );
        GUI.Box(new Rect(x, y+26, width, 8), "");
        GUI.Box(new Rect(x, y+26, width * hp, 8), "");
    }
}
