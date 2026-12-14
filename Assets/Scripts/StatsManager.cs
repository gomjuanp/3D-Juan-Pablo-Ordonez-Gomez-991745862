using UnityEngine;

public static class StatsManager
{
    private const string NpcClicksKey = "Stat_NpcClicks";
    private const string PlayerSpottedKey = "Stat_PlayerSpotted";

    public static int NpcClicks
    {
        get => PlayerPrefs.HasKey(NpcClicksKey) ? PlayerPrefs.GetInt(NpcClicksKey) : 0;
        private set
        {
            PlayerPrefs.SetInt(NpcClicksKey, value);
            PlayerPrefs.Save();
        }
    }

    public static int PlayerSpotted
    {
        get => PlayerPrefs.HasKey(PlayerSpottedKey) ? PlayerPrefs.GetInt(PlayerSpottedKey) : 0;
        private set
        {
            PlayerPrefs.SetInt(PlayerSpottedKey, value);
            PlayerPrefs.Save();
        }
    }

    public static void IncrementNpcClicks() => NpcClicks++;
    public static void IncrementPlayerSpotted() => PlayerSpotted++;

    public static void ResetStats()
    {
        PlayerPrefs.SetInt(NpcClicksKey, 0);
        PlayerPrefs.SetInt(PlayerSpottedKey, 0);
        PlayerPrefs.Save();
    }
}