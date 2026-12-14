using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject bootPanel;
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject settingsPanel;

    [Header("UI Text")]
    [SerializeField] private TMP_Text loadingPercentText;
    [SerializeField] private TMP_Text statsText;

    [Header("Settings")]
    [SerializeField] private float bootDuration = 10f;

    private static bool hasBooted = false;

    private void Start()
    {
        RefreshStatsUI();

        if (!hasBooted)
        {
            hasBooted = true;
            StartCoroutine(BootLoadingRoutine());
        }
        else
        {
            ShowMainMenu();
        }
    }

    private IEnumerator BootLoadingRoutine()
    {
        bootPanel.SetActive(true);
        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(false);

        float elapsed = 0f;
        while (elapsed < bootDuration)
        {
            elapsed += Time.deltaTime;
            int percent = Mathf.Clamp(Mathf.FloorToInt((elapsed / bootDuration) * 100f), 0, 100);
            if (loadingPercentText != null)
            {
                loadingPercentText.text = $"{percent}%";
            }
            yield return null;
        }

        if (loadingPercentText != null) loadingPercentText.text = "100%";
        ShowMainMenu();
    }

    public void ShowMainMenu()
    {
        bootPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
        settingsPanel.SetActive(false);
        RefreshStatsUI();
    }

    public void OnSettingsClicked()
    {
        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void OnBackClicked()
    {
        ShowMainMenu();
    }

    public void OnResetStatsClicked()
    {
        StatsManager.ResetStats();
        RefreshStatsUI();
    }

    private void RefreshStatsUI()
    {
        if (statsText != null)
        {
            statsText.text = $"NPCs Clicked: {StatsManager.NpcClicks}\nTimes Spotted: {StatsManager.PlayerSpotted}";
        }
    }
}