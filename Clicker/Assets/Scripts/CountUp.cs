using UnityEngine;
using UnityEngine.EventSystems;

public class CountUp : MonoBehaviour
{
    private int count;
    public TMPro.TMP_Text coinText;

    private void Start()
    {
        count = PlayerPrefs.GetInt("Count", 0);
        coinText.text = count.ToString();
    }
    private void CountClick()
    {
        if (Input.GetMouseButtonDown(0) && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            count += 1;
            PlayerPrefs.SetInt("Count", count);
            coinText.text = count.ToString();
            Debug.Log(count);
        }
    }
    void Update()
    {
        CountClick();
    }
}
