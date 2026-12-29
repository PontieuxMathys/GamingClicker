using UnityEngine;
using TMPro;

public class StatsManager : MonoBehaviour
{
    public GameObject statsPanel;
    public TMP_Text statsText;

    public CountUp game;

    public void ToggleStats()
    {
        statsPanel.SetActive(!statsPanel.activeSelf);

        if (statsPanel.activeSelf)
            UpdateStats();
    }

    private void UpdateStats()
    {
        statsText.text =
            "Coins : " + Mathf.FloorToInt(game.count)
            + "\nCoins par seconde : " + game.cookiesPerSecond
            + "\nPuissance du clic : " + game.clickPower;
    }
}