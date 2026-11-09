using UnityEngine;
using UnityEngine.EventSystems;

public class CountUp : MonoBehaviour
{
    private int count;

    private void CountClick()
    {
        if (Input.GetMouseButtonDown(0) && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            count += 10;
            Debug.Log(count);
        }
    }
    void Update()
    {
        CountClick();
    }
}
