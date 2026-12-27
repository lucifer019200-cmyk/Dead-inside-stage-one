using UnityEngine;
public class ShopSystem : MonoBehaviour
{
    public int coins = 100;
    public int healthPotionPrice = 25;
    public int damageUpgradePrice = 75;
    public bool BuyHealthPotion()
    {
        if (coins < healthPotionPrice) return false;
        var inventory = GetComponent<PotionInventory>();
        if (!inventory) return false;
        coins -= healthPotionPrice;
        inventory.healthPotions++;
        SaveSystem.SaveCoins(coins);
        return true;
    }
    public bool BuyDamageUpgrade()
    {
        if (coins < damageUpgradePrice) return false;
        var combat = GetComponent<PlayerCombat>();
        if (!combat) return false;
        coins -= damageUpgradePrice;
        combat.damage += 5;
        SaveSystem.SaveCoins(coins);
        return true;
    }
    public void AddCoins(int amount) { coins += Mathf.Max(0, amount); SaveSystem.SaveCoins(coins); }
}
