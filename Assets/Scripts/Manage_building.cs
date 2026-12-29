using UnityEngine;

public class Manage_Building : MonoBehaviour
{
    public int cost;
    public float reward;

    public string buildingName;

    public GameObject prefab;
    public RectTransform zone;

    public TMPro.TMP_Text countText;

    public CountUp game;

    private int buildingCount = 0;

    private void Start()
    {
        Load();
        UpdateText();

        for (int i = 0; i < buildingCount; i++)
        {
            SpawnBuilding();
        }
    }

    public void BuyBuilding()
    {
        if (game.BuyBuilding(cost) == false)
            return;

        if (buildingName == "Atari")
            BuyAtari();
        else
            game.AddCPS(reward);

        SpawnBuilding();

        cost = Mathf.CeilToInt(cost * 1.15f);

        UpdateText();
        Save();
    }

    private void BuyAtari()
    {
        float oldReward = buildingCount * reward
            * game.GetAtariMultiplier(buildingCount);

        buildingCount++;

        float newReward = buildingCount * reward
            * game.GetAtariMultiplier(buildingCount);

        game.UpdateAtariCPS(oldReward, newReward);
    }

    private void SpawnBuilding()
    {
        GameObject building = Instantiate(prefab, zone);

        float x = Random.Range(-100, 100);
        float y = Random.Range(-100, 100);

        building.GetComponent<RectTransform>().anchoredPosition =
            new Vector2(x, y);
    }

    private void UpdateText()
    {
        countText.text = buildingCount.ToString();
    }

    private void Save()
    {
        PlayerPrefs.SetInt(buildingName + "Count", buildingCount);
        PlayerPrefs.SetInt(buildingName + "Price", cost);

        PlayerPrefs.Save();
    }

    private void Load()
    {
        buildingCount = PlayerPrefs.GetInt(
            buildingName + "Count", 0);

        cost = PlayerPrefs.GetInt(
            buildingName + "Price", cost);
    }
}