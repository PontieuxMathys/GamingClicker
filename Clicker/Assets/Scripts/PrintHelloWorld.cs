using UnityEngine;
using UnityEngine.EventSystems;

public class PrintHelloWorld : MonoBehaviour
{
    void Start()
    {
        
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && EventSystem.current.IsPointerOverGameObject())
        {
            Debug.Log("Hello World");
        }
    }
}