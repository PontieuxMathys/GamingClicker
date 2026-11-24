using UnityEngine;

public class CountUp : MonoBehaviour
{
    private float count = 0;
    private float cookiesPerSecond = 0;
    private float timer = 0;
    private int clickPower = 1;

    private int atariPrice = 15;
    private int megaPrice = 100;
    private int playstationPrice = 500;
    private int wiiPrice = 2000;
    private int xboxPrice = 10000;

    private int atariCount = 0;
    private int megaCount = 0;
    private int playstationCount = 0;
    private int wiiCount = 0;
    private int xboxCount = 0;

    private bool upgrade1 = false;
    private bool upgrade2 = false;
    private bool upgrade3 = false;
    private bool upgrade4 = false;
    private bool upgrade5 = false;
    private bool upgrade6 = false;

    public TMPro.TMP_Text coinText;
    public TMPro.TMP_Text cpsText;

    public TMPro.TMP_Text atariText;
    public TMPro.TMP_Text megaText;
    public TMPro.TMP_Text playstationText;
    public TMPro.TMP_Text wiiText;
    public TMPro.TMP_Text xboxText;

    public GameObject atariPrefab;
    public GameObject megaDrivePrefab;
    public GameObject ps1Prefab;
    public GameObject wiiPrefab;
    public GameObject xboxPrefab;

    public RectTransform atariZone;
    public RectTransform megaZone;
    public RectTransform ps1Zone;
    public RectTransform wiiZone;
    public RectTransform xboxZone;

    private void Start()
    {
        Load();
        LoadConsoles();
        UpdateTexts();
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= 1)
        {
            count += cookiesPerSecond;
            timer -= 1;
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

    public void BuyAtari()
    {
        if (count >= atariPrice)
        {
            count -= atariPrice;
            atariCount++;
            SpawnConsole(atariPrefab, atariZone);
            cookiesPerSecond += 0.1f;
            atariPrice = Mathf.CeilToInt(atariPrice * 1.15f);
            UpdateTexts();
            Save();
        }
    }

    public void BuyMega()
    {
        if (count >= megaPrice)
        {
            count -= megaPrice;
            megaCount++;
            SpawnConsole(megaDrivePrefab, megaZone);
            cookiesPerSecond += 1;
            megaPrice = Mathf.CeilToInt(megaPrice * 1.15f);
            UpdateTexts();
            Save();
        }
    }

    public void BuyPlaystation()
    {
        if (count >= playstationPrice)
        {
            count -= playstationPrice;
            playstationCount++;
            SpawnConsole(ps1Prefab, ps1Zone);
            cookiesPerSecond += 5;
            playstationPrice = Mathf.CeilToInt(playstationPrice * 1.15f);
            UpdateTexts();
            Save();
        }
    }

    public void BuyWii()
    {
        if (count >= wiiPrice)
        {
            count -= wiiPrice;
            wiiCount++;
            SpawnConsole(wiiPrefab, wiiZone);
            cookiesPerSecond += 20;
            wiiPrice = Mathf.CeilToInt(wiiPrice * 1.15f);
            UpdateTexts();
            Save();
        }
    }

    public void BuyXbox()
    {
        if (count >= xboxPrice)
        {
            count -= xboxPrice;
            xboxCount++;
            SpawnConsole(xboxPrefab, xboxZone);
            cookiesPerSecond += 100;
            xboxPrice = Mathf.CeilToInt(xboxPrice * 1.15f);
            UpdateTexts();
            Save();
        }
    }

    private void SpawnConsole(GameObject prefab, RectTransform zone)
    {
        GameObject console = Instantiate(prefab, zone);

        float x = Random.Range(-100, 100);
        float y = Random.Range(-100, 100);

        console.GetComponent<RectTransform>().anchoredPosition =
            new Vector2(x, y);
    }

    private void LoadConsoles()
    {
        for (int i = 0; i < atariCount; i++)
            SpawnConsole(atariPrefab, atariZone);

        for (int i = 0; i < megaCount; i++)
            SpawnConsole(megaDrivePrefab, megaZone);

        for (int i = 0; i < playstationCount; i++)
            SpawnConsole(ps1Prefab, ps1Zone);

        for (int i = 0; i < wiiCount; i++)
            SpawnConsole(wiiPrefab, wiiZone);

        for (int i = 0; i < xboxCount; i++)
            SpawnConsole(xboxPrefab, xboxZone);
    }

    private void UpdateTexts()
    {
        coinText.text = Mathf.FloorToInt(count).ToString();
        cpsText.text = cookiesPerSecond.ToString("F1") + " coins/seconds";

        atariText.text = atariCount.ToString();
        megaText.text = megaCount.ToString();
        playstationText.text = playstationCount.ToString();
        wiiText.text = wiiCount.ToString();
        xboxText.text = xboxCount.ToString();
    }

    private void Save()
    {
        PlayerPrefs.SetFloat("Count", count);
        PlayerPrefs.SetFloat("CPS", cookiesPerSecond);
        PlayerPrefs.SetInt("ClickPower", clickPower);

        PlayerPrefs.SetInt("AtariCount", atariCount);
        PlayerPrefs.SetInt("MegaCount", megaCount);
        PlayerPrefs.SetInt("PlaystationCount", playstationCount);
        PlayerPrefs.SetInt("WiiCount", wiiCount);
        PlayerPrefs.SetInt("XboxCount", xboxCount);

        PlayerPrefs.SetInt("AtariPrice", atariPrice);
        PlayerPrefs.SetInt("MegaPrice", megaPrice);
        PlayerPrefs.SetInt("PlaystationPrice", playstationPrice);
        PlayerPrefs.SetInt("WiiPrice", wiiPrice);
        PlayerPrefs.SetInt("XboxPrice", xboxPrice);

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

        PlayerPrefs.Save();
    }

    private void Load()
    {
        count = PlayerPrefs.GetFloat("Count", 0);
        cookiesPerSecond = PlayerPrefs.GetFloat("CPS", 0);
        clickPower = PlayerPrefs.GetInt("ClickPower", 1);

        atariCount = PlayerPrefs.GetInt("AtariCount", 0);
        megaCount = PlayerPrefs.GetInt("MegaCount", 0);
        playstationCount = PlayerPrefs.GetInt("PlaystationCount", 0);
        wiiCount = PlayerPrefs.GetInt("WiiCount", 0);
        xboxCount = PlayerPrefs.GetInt("XboxCount", 0);

        atariPrice = PlayerPrefs.GetInt("AtariPrice", 15);
        megaPrice = PlayerPrefs.GetInt("MegaPrice", 100);
        playstationPrice = PlayerPrefs.GetInt("PlaystationPrice", 500);
        wiiPrice = PlayerPrefs.GetInt("WiiPrice", 2000);
        xboxPrice = PlayerPrefs.GetInt("XboxPrice", 10000);

        upgrade1 = PlayerPrefs.GetInt("Upgrade1", 0) == 1;
        upgrade2 = PlayerPrefs.GetInt("Upgrade2", 0) == 1;
        upgrade3 = PlayerPrefs.GetInt("Upgrade3", 0) == 1;
        upgrade4 = PlayerPrefs.GetInt("Upgrade4", 0) == 1;
        upgrade5 = PlayerPrefs.GetInt("Upgrade5", 0) == 1;
        upgrade6 = PlayerPrefs.GetInt("Upgrade6", 0) == 1;
    }
}