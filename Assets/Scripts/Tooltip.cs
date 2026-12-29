using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class Tooltip : MonoBehaviour, IPointerEnterHandler,
    IPointerExitHandler
{
    public TMP_Text tooltipText;
    public string description;
    public Manage_Building building;

    private void Update()
    {
        if (tooltipText.gameObject.activeSelf)
        {
            tooltipText.transform.position =
                Input.mousePosition + new Vector3(-150, -90, 0);
        }
    }

    private void UpdateTooltip()
    {
        if (building != null)
        {
            tooltipText.text = "Prix : " + building.cost
                + " coins\nProduction : " + building.reward
                + " coins/s";
        }
        else
        {
            tooltipText.text = description;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        UpdateTooltip();
        tooltipText.gameObject.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        tooltipText.gameObject.SetActive(false);
    }
}