using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class CountUp : MonoBehaviour
{
    private int count;
    private int clickPower;
    private int price2;
    private bool bought1;
    private Vector3 originalScale;
    private bool isAnimating;

    public TMPro.TMP_Text coinText;
    public TMPro.TMP_Text cpsText;
    public Button button1;

    private void Start()
    {
        count = PlayerPrefs.GetInt("Count", 0);
        clickPower = 1;
        price2 = 5;
        bought1 = false;
        coinText.text = count.ToString();
        originalScale = transform.localScale;

        if (button1 != null)
            button1.interactable = true;

        UpdateCPS();
    }

    private void CountClick()
    {
        if (Input.GetMouseButtonDown(0)
            && RectTransformUtility.RectangleContainsScreenPoint(
                GetComponent<RectTransform>(), Input.mousePosition))
        {
            count += clickPower;
            GetComponent<AudioSource>().Play();
            SaveAndRefresh();
            Debug.Log(count);

            if (!isAnimating)
            {
                isAnimating = true;
                StartCoroutine(ClickAnimation());
            }
        }
    }

    public void Buy1()
    {
        if (count >= 20 && !bought1)
        {
            count -= 20;
            bought1 = true;
            SaveAndRefresh();
            UpdateCPS();
            StartCoroutine(AutoClick());

            if (button1 != null)
                button1.interactable = false;
        }
    }

    public void Buy2()
    {
        if (count >= price2)
        {
            count -= price2;
            price2 += 5;
            clickPower += 1;
            SaveAndRefresh();
            UpdateCPS();
        }
    }

    private IEnumerator AutoClick()
    {
        while (true)
        {
            yield return new WaitForSeconds(1f);
            count += clickPower;
            SaveAndRefresh();
        }
    }
private void UpdateCPS()
    {
        int cps = bought1 ? clickPower : 0;
        cpsText.text = cps + " cookies / seconde";
        cpsText.alignment = TMPro.TextAlignmentOptions.Center;
    }
    private void SaveAndRefresh()
    {
        PlayerPrefs.SetInt("Count", count);
        coinText.text = count.ToString();
    }

    private IEnumerator ClickAnimation()
    {
        transform.localScale = originalScale * 1.05f;
        yield return new WaitForSeconds(0.08f);

        transform.localScale = originalScale;
        isAnimating = false;
    }

    private void Update()
    {
        CountClick();
    }
}