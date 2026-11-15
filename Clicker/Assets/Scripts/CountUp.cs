using UnityEngine;
using System.Collections;

public class CountUp : MonoBehaviour
{
    private int count;
    private Vector3 originalScale;
    private bool isAnimating;

    public TMPro.TMP_Text coinText;
    public GameObject settingsPanel;

    private void Start()
    {
        count = PlayerPrefs.GetInt("Count", 0);
        coinText.text = count.ToString();
        originalScale = transform.localScale;
    }

    private void CountClick()
    {
        if (Input.GetMouseButtonDown(0)
            && settingsPanel.activeSelf == false
            && RectTransformUtility.RectangleContainsScreenPoint(
                GetComponent<RectTransform>(), Input.mousePosition))
        {
            count += 1;
            GetComponent<AudioSource>().Play();
            PlayerPrefs.SetInt("Count", count);
            coinText.text = count.ToString();
            Debug.Log(count);

            if (!isAnimating)
            {
                isAnimating = true;
                StartCoroutine(ClickAnimation());
            }
        }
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