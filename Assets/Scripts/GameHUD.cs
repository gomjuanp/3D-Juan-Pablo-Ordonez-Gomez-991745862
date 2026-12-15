using TMPro;
using UnityEngine;

public class GameHUD : MonoBehaviour
{
    public static GameHUD Instance { get; private set; }

    [SerializeField] private TMP_Text npcClicksText;
    [SerializeField] private TMP_Text spottedCountText;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        Refresh();
    }

    public void Refresh()
    {
        if (npcClicksText != null)
            npcClicksText.text = $"NPCs Clicked: {StatsManager.NpcClicks}";

        if (spottedCountText != null)
            spottedCountText.text = $"Times Spotted: {StatsManager.PlayerSpotted}";
    }
}