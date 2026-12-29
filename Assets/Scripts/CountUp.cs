using UnityEngine;

public class CountUp : MonoBehaviour
{
    public float count = 0;
    public float cookiesPerSecond = 0;
    private float timer = 0;
    public int clickPower = 1;

    private bool upgrade1 = false;
    private bool upgrade2 = false;
    private bool upgrade3 = false;
    private bool upgrade4 = false;
    private bool upgrade5 = false;
    private bool upgrade6 = false;
    private bool upgrade7 = false;

    public TMPro.TMP_Text coinText;
    public TMPro.TMP_Text cpsText;

    private void Start()
    {
        Load();
        UpdateTexts();
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= 1)
        {
            count += cookiesPerSecond;
            timer = 0;
            UpdateTexts();
            Save();
        }
    }

    public void ClickCookie()
    {
        count += clickPower;

        if (GetComponent<AudioSource>() != null)
            GetComponent<AudioSource>().Play();

        UpdateTexts();
        Save();
    }

    public bool BuyBuilding(int cost)
    {
        if (count < cost)
            return false;

        count -= cost;

        UpdateTexts();
        Save();

        return true;
    }

    public void AddCPS(float amount)
    {
        cookiesPerSecond += amount;
        UpdateTexts();
        Save();
    }

    public void UpdateAtariCPS(float oldReward, float newReward)
    {
        cookiesPerSecond -= oldReward;
        cookiesPerSecond += newReward;

        UpdateTexts();
        Save();
    }

    public float GetAtariMultiplier(int atariCount)
    {
        float multiplier = 1;

        if (upgrade7 == true)
        {
            multiplier = 1 + Mathf.Pow(
                atariCount / 10f, 0.5f) * 0.1f;
        }

        return multiplier;
    }

    public void BuyUpgrade1()
    {
        if (count >= 25 && upgrade1 == false)
        {
            count -= 25;
            clickPower *= 2;
            upgrade1 = true;
            UpdateTexts();
            Save();
        }
    }

    public void BuyUpgrade2()
    {
        if (count >= 50 && upgrade2 == false)
        {
            count -= 50;
            clickPower *= 2;
            upgrade2 = true;
            UpdateTexts();
            Save();
        }
    }

    public void BuyUpgrade3()
    {
        if (count >= 125 && upgrade3 == false)
        {
            count -= 125;
            clickPower *= 2;
            upgrade3 = true;
            UpdateTexts();
            Save();
        }
    }

    public void BuyUpgrade4()
    {
        if (count >= 300 && upgrade4 == false)
        {
            count -= 300;
            clickPower *= 2;
            upgrade4 = true;
            UpdateTexts();
            Save();
        }
    }

    public void BuyUpgrade5()
    {
        if (count >= 750 && upgrade5 == false)
        {
            count -= 750;
            clickPower *= 2;
            upgrade5 = true;
            UpdateTexts();
            Save();
        }
    }

    public void BuyUpgrade6()
    {
        if (count >= 2000 && upgrade6 == false)
        {
            count -= 2000;
            clickPower *= 2;
            upgrade6 = true;
            UpdateTexts();
            Save();
        }
    }

    public void BuyUpgrade7()
    {
        if (count >= 15000 && upgrade7 == false)
        {
            count -= 15000;
            upgrade7 = true;
            UpdateTexts();
            Save();
        }
    }

    public void UpdateTexts()
    {
        coinText.text = Mathf.FloorToInt(count).ToString();
        cpsText.text = cookiesPerSecond.ToString("F1")
            + " coins/seconds";
    }

    private void Save()
    {
        if (upgrade1 == true)
            PlayerPrefs.SetInt("Upgrade1", 1);
        else
            PlayerPrefs.SetInt("Upgrade1", 0);

        if (upgrade2 == true)
            PlayerPrefs.SetInt("Upgrade2", 1);
        else
            PlayerPrefs.SetInt("Upgrade2", 0);

        if (upgrade3 == true)
            PlayerPrefs.SetInt("Upgrade3", 1);
        else
            PlayerPrefs.SetInt("Upgrade3", 0);

        if (upgrade4 == true)
            PlayerPrefs.SetInt("Upgrade4", 1);
        else
            PlayerPrefs.SetInt("Upgrade4", 0);

        if (upgrade5 == true)
            PlayerPrefs.SetInt("Upgrade5", 1);
        else
            PlayerPrefs.SetInt("Upgrade5", 0);

        if (upgrade6 == true)
            PlayerPrefs.SetInt("Upgrade6", 1);
        else
            PlayerPrefs.SetInt("Upgrade6", 0);

        if (upgrade7 == true)
            PlayerPrefs.SetInt("Upgrade7", 1);
        else
            PlayerPrefs.SetInt("Upgrade7", 0);
    }

    private void Load()
    {
        count = PlayerPrefs.GetFloat("Count", 0);
        cookiesPerSecond = PlayerPrefs.GetFloat("CPS", 0);
        clickPower = PlayerPrefs.GetInt("ClickPower", 1);

        upgrade1 = PlayerPrefs.GetInt("Upgrade1", 0) == 1;
        upgrade2 = PlayerPrefs.GetInt("Upgrade2", 0) == 1;
        upgrade3 = PlayerPrefs.GetInt("Upgrade3", 0) == 1;
        upgrade4 = PlayerPrefs.GetInt("Upgrade4", 0) == 1;
        upgrade5 = PlayerPrefs.GetInt("Upgrade5", 0) == 1;
        upgrade6 = PlayerPrefs.GetInt("Upgrade6", 0) == 1;
        upgrade7 = PlayerPrefs.GetInt("Upgrade7", 0) == 1;
    }
}