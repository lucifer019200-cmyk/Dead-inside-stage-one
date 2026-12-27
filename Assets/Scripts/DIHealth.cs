using UnityEngine;
public class DIHealth : MonoBehaviour {
    public float maxHealth=100f, health=100f;
    public bool IsDown => health<=0;
    public System.Action OnDeath;
    public void Damage(float amount){ if(health<=0)return; health=Mathf.Max(0,health-amount); if(health<=0) OnDeath?.Invoke(); }
    public void Heal(float amount){ health=Mathf.Min(maxHealth,health+amount); }
}
