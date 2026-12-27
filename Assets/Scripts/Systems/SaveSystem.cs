using UnityEngine;
public static class SaveSystem
{
    const string CoinsKey = "DI_COINS";
    public static void SaveCoins(int value) { PlayerPrefs.SetInt(CoinsKey, value); PlayerPrefs.Save(); }
    public static int LoadCoins(int fallback = 100) { return PlayerPrefs.GetInt(CoinsKey, fallback); }
    public static void SaveCheckpoint(string id) { PlayerPrefs.SetString("DI_CHECKPOINT", id); PlayerPrefs.Save(); }
    public static string LoadCheckpoint() { return PlayerPrefs.GetString("DI_CHECKPOINT", "StageOneStart"); }
}
